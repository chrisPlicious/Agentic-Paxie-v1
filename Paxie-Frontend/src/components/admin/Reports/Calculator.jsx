import { useState, useEffect, useMemo } from "react";
import { api } from "../../../api/api";
import { LoaderCircle,FileText } from "lucide-react";
import pdfToText from "react-pdftotext";
import TokenVisualizer from "./TokenVisualizer";

// Hard-coded default pricing for models deployed on Azure AI Foundry.
// Used as fallback when no matching row exists in the PricingMaster DB table.
// Prices are USD per 1,000,000 tokens. Snapshot: 2026-04-08.
const DEFAULT_PRICING = {
  "gpt-5-mini": {
    inputPricePerMillionToken: 0.25,
    cachedInputPricePerMillionToken: 0.03,
    outputPricePerMillionToken: 2.0,
  },
  "mistral-large-3": {
    inputPricePerMillionToken: 0.5,
    cachedInputPricePerMillionToken: 0, // no prompt caching on Foundry for Mistral
    outputPricePerMillionToken: 1.5,
  },
};

// Normalize model name for fallback lookup: lowercase, trim, strip _FG1/_FG2 suffixes.
const normalizeModelName = (name) =>
  String(name || "")
    .trim()
    .toLowerCase()
    .replace(/_fg\d+$/i, "");

// Returns the DB pricing row if present, otherwise synthesizes one from DEFAULT_PRICING.
// Synthesized objects carry isFallback: true so the UI can surface that default pricing is in use.
const resolvePricing = (modelName, dbRow) => {
  if (dbRow) return { ...dbRow, isFallback: false };
  const fallback = DEFAULT_PRICING[normalizeModelName(modelName)];
  if (!fallback) return null;
  return {
    modelName,
    serviceProviderId: null,
    inputPricePerMillionToken: fallback.inputPricePerMillionToken,
    cachedInputPricePerMillionToken: fallback.cachedInputPricePerMillionToken,
    outputPricePerMillionToken: fallback.outputPricePerMillionToken,
    isFallback: true,
  };
};

export default function Calculator() {
  const [file, setFile] = useState(null);

  const [providers, setProviders] = useState([]);
  const [provider, setProvider] = useState(""); 

  const [allModels, setAllModels] = useState([]);
  const [models, setModels] = useState([]);
  const [model, setModel] = useState("");

  const [inputText, setInputText] = useState("");
  const [isTyping, setIsTyping] = useState(false);
  const [counts, setCounts] = useState({
    words: 0,
    chars: 0,
    charsNoSpaces: 0,
  });
  const [extractedFileText, setExtractedFileText] = useState("");
  const [isExtractingFile, setIsExtractingFile] = useState(false);

  const [pricingMaster, setPricingMaster] = useState([]);
  const [answeringPricing, setAnsweringPricing] = useState(null);
  const [reflectionProvider, setReflectionProvider] = useState("");
  const [reflectionModels, setReflectionModels] = useState([]);
  const [reflectionModel, setReflectionModel] = useState("");
  const [reflectionPricing, setReflectionPricing] = useState(null);
  const [expectedOutputTokens, setExpectedOutputTokens] = useState("");
  const [useCachedPricing, setUseCachedPricing] = useState(false);
  const [tokenData, setTokenData] = useState([]);
  const [result, setResult] = useState(null);

   const selectedProvider = useMemo(() => {
    return providers.find((p) => String(p.id) === String(provider));
  }, [providers, provider]);

useEffect(() => {
  const loadData = async () => {
    try {
      const [providersRes, modelsRes, pricingRes] = await Promise.all([
        api.getAllProviders(),
        api.getModelCredentials(),
        api.getPricingMaster()
      ]);

      setProviders(providersRes.data || []);
      setAllModels(modelsRes.data || []);
      setPricingMaster(pricingRes.data || []);
    } catch (e) {
      console.error(e);
      setProviders([]);
      setAllModels([]);
    }
  };

  loadData();
}, []);

useEffect(() => {
  if (!selectedProvider) {
    setModels([]);
    setModel("");
    return;
  }

  const providerName = String(selectedProvider.name || "").trim().toLowerCase();

 const filtered = allModels
      .filter((m) => {
        const sp = String(m?.serviceProvider || "").trim().toLowerCase();
        return sp === providerName;
      });

  // Dedupe by modelName — the credentials endpoint can return the same model
  // multiple times (one row per credential), which would cause duplicate React keys.
  const deduped = Array.from(
    new Map(filtered.map((m) => [m.modelName, m])).values()
  );

  setModels(deduped);
  setModel(""); // reset selected model
}, [selectedProvider, allModels]);

const selectedReflectionProvider = useMemo(() => {
  return providers.find((p) => String(p.id) === String(reflectionProvider));
}, [providers, reflectionProvider]);

useEffect(() => {
  if (!selectedReflectionProvider) {
    setReflectionModels([]);
    setReflectionModel("");
    return;
  }
  const providerName = String(selectedReflectionProvider.name || "").trim().toLowerCase();
  const filtered = allModels.filter((m) => {
    const sp = String(m?.serviceProvider || "").trim().toLowerCase();
    return sp === providerName;
  });
  const deduped = Array.from(
    new Map(filtered.map((m) => [m.modelName, m])).values()
  );
  setReflectionModels(deduped);
  setReflectionModel("");
}, [selectedReflectionProvider, allModels]);

useEffect(() => {
  if (!model || !provider) { setAnsweringPricing(null); return; }
  const matched = pricingMaster.find(
    (p) => p.modelName === model && String(p.serviceProviderId) === String(provider)
  );
  setAnsweringPricing(resolvePricing(model, matched));
}, [model, provider, pricingMaster]);

useEffect(() => {
  if (!reflectionModel || !reflectionProvider) { setReflectionPricing(null); return; }
  const matched = pricingMaster.find(
    (p) => p.modelName === reflectionModel && String(p.serviceProviderId) === String(reflectionProvider)
  );
  setReflectionPricing(resolvePricing(reflectionModel, matched));
}, [reflectionModel, reflectionProvider, pricingMaster]);

useEffect(() => {
  if (!inputText || file) {
    if (!file) {
      setCounts({ words: 0, chars: 0, charsNoSpaces: 0, tokens: 0 });
      setTokenData([]);
    }
    return;
  }

  setIsTyping(true);
  const controller = new AbortController();

  const t = setTimeout(async () => {
    const totalChars = inputText.length;
    const charsNoSpaces = inputText.replace(/\s/g, "").length;
    const words = inputText.trim() ? inputText.trim().split(/\s+/).length : 0;

    // Default to chars/4 in case the API call fails
    let tokens = Math.ceil(inputText.length / 4);
    let tokenArray = [];
    try {
      const res = await api.tokenize(inputText, model || "gpt-5-mini");
      if (!controller.signal.aborted) {
        tokenArray = res.data.tokens;
        tokens = tokenArray.length;
      }
    } catch {
      // keep the chars/4 fallback silently
    }

    if (!controller.signal.aborted) {
      setCounts({ words, chars: charsNoSpaces, charsNoSpaces: totalChars, tokens });
      setTokenData(tokenArray);
      setIsTyping(false);
    }
  }, 300);

  return () => {
    clearTimeout(t);
    controller.abort();
  };
}, [inputText, model, file]);

useEffect(() => {
  if (!file) {
    setExtractedFileText("");
    return;
  }

  let cancelled = false;
  setIsExtractingFile(true);

  (async () => {
    try {
      const text = await pdfToText(file);
      if (cancelled) return;
      setExtractedFileText(text);

      const totalChars = text.length;
      const charsNoSpaces = text.replace(/\s/g, "").length;
      const words = text.trim() ? text.trim().split(/\s+/).length : 0;

      let tokens = Math.ceil(text.length / 4);
      try {
        const res = await api.countTokens(text, model || "gpt-5-mini");
        if (!cancelled) tokens = res.data.tokens;
      } catch {
        // keep chars/4 fallback
      }

      if (!cancelled) {
        setCounts({ words, chars: charsNoSpaces, charsNoSpaces: totalChars, tokens });
      }
    } catch {
      if (!cancelled) setExtractedFileText("");
    } finally {
      if (!cancelled) setIsExtractingFile(false);
    }
  })();

  return () => { cancelled = true; };
}, [file, model]);

const handleCalculate = () => {
  if (!answeringPricing) return;
  // For text input use the tiktoken-accurate count already in state.
  // For file-only input fall back to size/4 (no tokenizer call is made for files).
  const estimatedInputTokens = counts.tokens || Math.ceil((extractedFileText || inputText).length / 4);
  const outputTokens = expectedOutputTokens
    ? parseInt(expectedOutputTokens, 10)
    : estimatedInputTokens * 2;
  const inputRate = useCachedPricing && answeringPricing.cachedInputPricePerMillionToken > 0
    ? answeringPricing.cachedInputPricePerMillionToken
    : answeringPricing.inputPricePerMillionToken;
  const answeringInputCost = (estimatedInputTokens / 1_000_000) * inputRate;
  const answeringOutputCost = (outputTokens / 1_000_000) * answeringPricing.outputPricePerMillionToken;
  let reflectionInputCost = 0;
  let reflectionOutputCost = 0;
  if (reflectionPricing) {
    const refInputRate = useCachedPricing && reflectionPricing.cachedInputPricePerMillionToken > 0
      ? reflectionPricing.cachedInputPricePerMillionToken
      : reflectionPricing.inputPricePerMillionToken;
    reflectionInputCost = (estimatedInputTokens / 1_000_000) * refInputRate;
    reflectionOutputCost = (outputTokens / 1_000_000) * reflectionPricing.outputPricePerMillionToken;
  }
  setResult({
    estimatedInputTokens, outputTokens,
    answeringInputCost, answeringOutputCost,
    reflectionInputCost, reflectionOutputCost,
    totalInputCost: answeringInputCost + reflectionInputCost,
    totalOutputCost: answeringOutputCost + reflectionOutputCost,
    grandTotal: answeringInputCost + answeringOutputCost + reflectionInputCost + reflectionOutputCost,
  });
};
const cancelCalculate = () => {
  setFile(null); setInputText(""); setExtractedFileText(""); setIsExtractingFile(false); setExpectedOutputTokens(""); setUseCachedPricing(false); setResult(null); setTokenData([]);
};


  return (
    <>
      {/* Top 2 panels */}
      <div className="mt-10 grid grid-cols-1 gap-6 lg:grid-cols-2">
        {/* Input & Configuration */}
        <div className="w-full p-2 px-2 pb-16 bg-white/10 backdrop-blur-lg rounded-2xl border border-white/10 shadow-2xl">
          <div className="border-b border-slate-100 px-6 py-5">
            <div>
              <h2 className="text-lg text-white font-semibold">Input &amp; Configuration</h2>
              <p className="mt-1 text-sm text-white ">
                Select a model and enter your text to calculate tokens
              </p>
            </div>

            <div className="mt-4 grid grid-cols-1 sm:grid-cols-2 gap-3">
              <select
                value={provider}
                onChange={(e) => setProvider(e.target.value)}
                className="h-10 w-full min-w-0 rounded-xl border border-slate-200 bg-white px-3 text-sm text-slate-700 shadow-sm outline-none focus:ring-2 focus:ring-slate-200"
              >
                <option value="">Select Provider</option>
                {providers.map((p) => (
                  <option key={p.id} value={p.id} className="text-gray-900">
                    {p.name}
                  </option>
                ))}
              </select>

              <select
                value={model}
                onChange={(e) => setModel(e.target.value)}
                disabled={!selectedProvider}
                className="h-10 w-full min-w-0 rounded-xl border border-slate-200 bg-white px-3 text-sm text-slate-700 shadow-sm outline-none focus:ring-2 focus:ring-slate-200"
              >
                <option value="">
                  {!selectedProvider ? "Select Provider First" : "Select Model"}
                </option>
                {models.length > 0 ? (
                  models.map((m) => (
                    <option key={m.modelName} value={m.modelName}>
                      {m.modelName}
                    </option>
                  ))
                ) : selectedProvider ? (
                  <option disabled>No models available</option>
                ) : null}
              </select>

              <select
                value={reflectionProvider}
                onChange={(e) => setReflectionProvider(e.target.value)}
                className="h-10 w-full min-w-0 rounded-xl border border-slate-200 bg-white px-3 text-sm text-slate-700 shadow-sm outline-none focus:ring-2 focus:ring-slate-200"
              >
                <option value="">Reflection Provider</option>
                {providers.map((p) => (
                  <option key={p.id} value={p.id} className="text-gray-900">{p.name}</option>
                ))}
              </select>

              <select
                value={reflectionModel}
                onChange={(e) => setReflectionModel(e.target.value)}
                disabled={!selectedReflectionProvider}
                className="h-10 w-full min-w-0 rounded-xl border border-slate-200 bg-white px-3 text-sm text-slate-700 shadow-sm outline-none focus:ring-2 focus:ring-slate-200"
              >
                <option value="">{!selectedReflectionProvider ? "Select Provider First" : "Reflection Model"}</option>
                {reflectionModels.length > 0
                  ? reflectionModels.map((m) => (
                      <option key={m.modelName} value={m.modelName}>{m.modelName}</option>
                    ))
                  : selectedReflectionProvider ? <option disabled>No models available</option> : null}
              </select>
            </div>
          </div>

          <div className="px-6 py-4">
            <div className="text-sm font-medium text-white">Upload Document</div>
          <div className={`mt-3 h-56 flex w-full relative flex-col items-center justify-center border-2 border-dashed border-white/30 rounded-lg ${!model ? "opacity-50 cursor-not-allowed" : "hover:bg-white/10 cursor-pointer"}`}>
            <input
              type="file"
              accept=".pdf"
              disabled={!model}
              onChange={(e) => {
                const f = e.target.files?.[0] || null;
                setFile(f);
                e.target.value = ""; // allows re-uploading the same file
              }}
              className={`border border-white/20 text-white w-full h-full absolute opacity-0 ${!model ? "cursor-not-allowed" : "cursor-pointer"}`}
            />
                {file != null ? (
                  <div className="w-full justify-center flex p-2 hover:bg-white/20 cursor-pointer">
                      <FileText size={30} className="mr-2 text-white/90" />
                      <p className="text-white/90 text-2xl">{file.name}</p>
                  </div>
                ) : (
                  <div className="text-white/90 mt-4">
                    {!model ? "Select a model first" : "Click to upload or drag and drop"}
                  </div>
                )}
            </div>
          </div>

          <div className="px-6">
            <div className="text-sm font-medium text-white">Input Text</div>
            <textarea
              value={inputText}
              onChange={(e) => setInputText(e.target.value)}
              disabled={!model}
              placeholder={!model ? "Select a model first" : "Enter your text here to calculate tokens..."}
              className="mt-3 h-56 w-full resize-none rounded-lg bg-white/10 border border-white/20  px-4 py-1.5 text-sm text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80 disabled:opacity-50 disabled:cursor-not-allowed"
            />
          </div>

          <div className="px-6 mt-4 flex gap-4 items-end">
            <div className="flex-1">
              <div className="text-sm font-medium text-white">Expected Output Tokens</div>
              <input type="number" value={expectedOutputTokens} onChange={(e) => setExpectedOutputTokens(e.target.value)}
                placeholder={counts.tokens ? `Default: ${counts.tokens * 2} (2x input)` : "Auto: 2x input tokens"}
                className="mt-2 w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-sm text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80" />
            </div>
            <label className="flex items-center gap-2 pb-2 cursor-pointer">
              <input type="checkbox" checked={useCachedPricing} onChange={(e) => setUseCachedPricing(e.target.checked)} className="w-4 h-4 rounded" />
              <span className="text-sm text-white">Use cached input pricing</span>
            </label>
          </div>

          <div className="flex w-full">
            <button
              onClick={handleCalculate}
              disabled={!model || !answeringPricing || (!inputText && !file)}
              className="w-full mt-6 bg-white/90 hover:bg-white/50 text-gray-800 font-semibold py-2 px-4 rounded-full shadow-lg disabled:opacity-50 disabled:cursor-not-allowed disabled:hover:bg-white/90">
              <span>Calculate Tokens</span>
            </button>
            {/* Cancel Button */}
            <button 
              onClick={cancelCalculate}
              className="w-full mt-6 ml-4 bg-red-600 hover:bg-red-500 text-white font-semibold py-2 px-4 rounded-full shadow-lg">
              Cancel
            </button>
          </div>
        </div>

        {/* Analysis Results */}
        <div className="w-full p-2 px-2 pb-16 bg-white/10 backdrop-blur-lg rounded-2xl border border-white/10 shadow-2xl">
          <div className="border-b border-slate-100 px-6 py-5">
            <h2 className="text-lg text-white font-semibold">Analysis Results</h2>
            <p className="mt-1 text-sm text-white ">
                Based on the selected model and provider, the estimated cost for processing this input is displayed below. Please note that actual costs may vary based on the provider's pricing and the specific model's tokenization.
              </p>
          </div>

          <div className="px-6 py-5">
            {/* 2x2 stat grid */}
            <div className="grid grid-cols-2 gap-4">
              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <div className="text-3xl text-white font-bold tracking-tight">{isTyping || isExtractingFile ? <LoaderCircle className="animate-spin mx-auto" size={24} /> : counts.tokens || "0"}</div>
                <div className="mt-1 text-sm text-white/60">Tokens (estimated)</div>
              </div>

              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <div className="text-3xl text-white font-bold tracking-tight">{isTyping || isExtractingFile ? <LoaderCircle className="animate-spin mx-auto" size={24} /> : counts.words}</div>
                <div className="mt-1 text-sm text-white/60">Words</div>
              </div>

              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <div className="text-3xl text-white font-bold tracking-tight">{isTyping || isExtractingFile ? <LoaderCircle className="animate-spin mx-auto" size={24} /> : counts.chars}</div>
                <div className="mt-1 text-sm text-white/60">Characters</div>
              </div>

              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <div className="text-3xl text-white font-bold tracking-tight">{isTyping || isExtractingFile ? <LoaderCircle className="animate-spin mx-auto" size={24} /> : counts.charsNoSpaces}</div>
                <div className="mt-1 text-sm text-white/60">Total Characters</div>
              </div>
            </div>

            <div className="mt-4 border-t border-slate-100 pt-4 text-sm"/>
               
            <div className="grid grid-cols-2 gap-4">
              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <h2 className="text-lg text-white font-semibold">Answering Model Cost</h2>
                <div className="flex items-center justify-between py-1">
                  <span className="text-white">Input Cost:</span>
                  <span className="font-semibold text-white">${result?.answeringInputCost?.toFixed(6) ?? "0"}</span>
                </div>
                <div className="flex items-center justify-between py-1">
                  <span className="text-white">Output Cost:</span>
                  <span className="font-semibold text-white">${result?.answeringOutputCost?.toFixed(6) ?? "0"}</span>
                </div>
                <div className="flex items-center justify-between py-1 mt-2 border-t border-white/20 pt-2">
                  <span className="font-bold text-white text-lg">Total:</span>
                  <span className="font-bold text-white text-lg">
                    ${result ? ((result.answeringInputCost ?? 0) + (result.answeringOutputCost ?? 0)).toFixed(6) : "0"}
                  </span>
                </div>
              </div>
           
              <div className="rounded-2xl border text-center border-white/20 bg-white/10 px-5 py-4">
                <h2 className="text-lg text-white font-semibold">Reflection Model Cost</h2>
                <div className="flex items-center justify-between py-1">
                  <span className="text-white">Input Cost:</span>
                  <span className="font-semibold text-white">${result?.reflectionInputCost?.toFixed(6) ?? "0"}</span>
                </div>
                <div className="flex items-center justify-between py-1">
                  <span className="text-white">Output Cost:</span>
                  <span className="font-semibold text-white">${result?.reflectionOutputCost?.toFixed(6) ?? "0"}</span>
                </div>
                <div className="flex items-center justify-between py-1 mt-2 border-t border-white/20 pt-2">
                  <span className="font-bold text-white text-lg">Total:</span>
                  <span className="font-bold text-white text-lg">
                    ${result ? ((result.reflectionInputCost ?? 0) + (result.reflectionOutputCost ?? 0)).toFixed(6) : "0"}
                  </span>
                </div>
              </div>
            </div>

            {/* Costs */}
            <div className="mt-6 border-t border-slate-100 pt-4 text-sm">
              <div className="flex items-center justify-between py-1">
                <span className="font-bold text-white text-lg">Total input Cost:</span>
                <span className="font-bold text-white text-lg">${result?.totalInputCost?.toFixed(6) ?? "0"}</span>
              </div>
              <div className="flex items-center justify-between py-1">
                <span className="font-bold text-white text-lg">Total output Cost:</span>
                <span className="font-bold text-white text-lg">${result?.totalOutputCost?.toFixed(6) ?? "0"}</span>
              </div>
              <div className="flex items-center justify-between py-1 mt-2 border-t border-white/20 pt-2">
                <span className="font-bold text-white text-xl">Grand Total:</span>
                <span className="font-bold text-white text-xl">${result?.grandTotal?.toFixed(6) ?? "0"}</span>
              </div>
            </div>

            {!file && (
              <TokenVisualizer
                tokens={tokenData}
                charCount={inputText.length}
                isLoading={isTyping}
              />
            )}
          </div>
        </div>
      </div>
    </>
  );
}

