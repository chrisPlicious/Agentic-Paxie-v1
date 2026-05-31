import { useState } from "react";
import { LoaderCircle } from "lucide-react";

const TOKEN_COLORS = [
  "rgba(255, 179, 186, 0.7)",
  "rgba(255, 223, 186, 0.7)",
  "rgba(255, 255, 186, 0.7)",
  "rgba(186, 255, 201, 0.7)",
  "rgba(186, 225, 255, 0.7)",
  "rgba(218, 186, 255, 0.7)",
  "rgba(255, 186, 241, 0.7)",
  "rgba(186, 255, 255, 0.7)",
  "rgba(255, 211, 147, 0.7)",
  "rgba(200, 230, 180, 0.7)",
];

function renderTokenText(text) {
  // Preserve spaces as-is so inline flow looks natural
  return text.replace(/\n/g, "\u21b5\n").replace(/\t/g, "\u2192\t");
}

export default function TokenVisualizer({ tokens, charCount, isLoading }) {
  const [activeTab, setActiveTab] = useState("text");

  return (
    <div className="mt-6 border-t border-slate-100 pt-4">
      <div className="flex items-center justify-between">
        <h3 className="text-lg text-white font-semibold">Token Visualizer</h3>
        <div className="flex gap-4">
          <span className="text-sm text-white/60">
            Tokens: {tokens.length}
          </span>
          <span className="text-sm text-white/60">
            Characters: {charCount}
          </span>
        </div>
      </div>

      <div className="flex gap-2 mt-3">
        <button
          onClick={() => setActiveTab("text")}
          className={`px-4 py-1.5 rounded-t-lg text-sm font-medium transition-colors ${
            activeTab === "text"
              ? "bg-white/20 text-white border-b-2 border-white"
              : "bg-transparent text-white/50 hover:text-white/80"
          }`}
        >
          Text
        </button>
        <button
          onClick={() => setActiveTab("ids")}
          className={`px-4 py-1.5 rounded-t-lg text-sm font-medium transition-colors ${
            activeTab === "ids"
              ? "bg-white/20 text-white border-b-2 border-white"
              : "bg-transparent text-white/50 hover:text-white/80"
          }`}
        >
          Token IDs
        </button>
      </div>

      <div className="mt-1 max-h-96 overflow-y-auto rounded-lg bg-[#1a1a2e] border border-white/10 p-4">
        {isLoading ? (
          <div className="flex justify-center py-4">
            <LoaderCircle className="animate-spin text-white" size={24} />
          </div>
        ) : tokens.length === 0 ? (
          <p className="text-white/40 text-sm italic">
            Enter text to see token visualization
          </p>
        ) : activeTab === "text" ? (
          <p className="font-mono text-xl leading-relaxed whitespace-pre-wrap break-words">
            {tokens.map((token, i) => (
              <span
                key={i}
                style={{
                  backgroundColor: TOKEN_COLORS[i % TOKEN_COLORS.length],
                  borderBottom: `2px solid ${TOKEN_COLORS[i % TOKEN_COLORS.length].replace("0.7", "1")}`,
                }}
                className="text-gray-900 cursor-default py-0.5 transition-all hover:brightness-110"
                title={`ID: ${token.id}`}
              >
                {renderTokenText(token.text)}
              </span>
            ))}
          </p>
        ) : (
          <div className="flex flex-wrap gap-1">
            {tokens.map((token, i) => (
              <span
                key={i}
                style={{ backgroundColor: TOKEN_COLORS[i % TOKEN_COLORS.length] }}
                className="px-1.5 py-0.5 rounded text-lg text-gray-900 font-mono cursor-default hover:brightness-110 transition-all"
                title={`Text: ${token.text}`}
              >
                {token.id}
              </span>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
