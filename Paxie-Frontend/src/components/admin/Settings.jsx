import { useEffect, useState } from "react";
import { api } from "../../api/api";
import { ChevronDown, ChevronUp } from "lucide-react";

export default function Settings({ features, setFeatures, updateFeatureFlag }) {
  const [openAiReports, setOpenAiReports] = useState(true);

  const webSearchFeature = features.find(
    (feature) => feature.name === "WebSearch",
  );

  const autoGuestLoginFeature = features.find(
    (feature) => feature.name === "AutoGuestLogin",
  );

  const aiReportChildren = [
    "Cost Dashboard",
    "Query Logging",
    "Document Logging",
    "Graphs Report",
    "Cost Calculator",
  ];

  const sortedFeatures = [...features]
    .filter((feature) => feature.name !== "WebSearch" && feature.name !== "AutoGuestLogin")
    .sort((a, b) => {
      const order = [
        "Manage Files",
        "Products and Service",
        "Manage Jobs",
        "AI Models",
        "Model Costing",
        "System Prompt",
        "Chatbot Testing",
        "AI Reports",
      ];
      return order.indexOf(a.name) - order.indexOf(b.name);
    });

  const parentFeature = sortedFeatures.find(
    (feature) => feature.name === "AI Reports",
  );
  const childFeatures = aiReportChildren
    .map((name) => features.find((feature) => feature.name === name))
    .filter(Boolean);

  const otherFeatures = sortedFeatures.filter(
    (feature) =>
      feature.name !== "AI Reports" && !aiReportChildren.includes(feature.name),
  );

  const renderToggle = (item) => (
    <label className="relative inline-flex items-center cursor-pointer">
      <input
        type="checkbox"
        checked={item.isEnabled}
        onChange={() => updateFeatureFlag(item.name, !item.isEnabled)}
        className="sr-only peer"
      />
      <div
        className="w-14 h-8 bg-gray-600 rounded-full peer peer-checked:bg-blue-500
        after:content-[''] after:absolute after:top-1 after:left-1 after:bg-white
        after:rounded-full after:h-6 after:w-6 after:transition-all
        peer-checked:after:translate-x-6"
      ></div>
    </label>
  );

  return (
    <div className="w-full flex items-start gap-8 p-6">
      {/* Page Visibility Settings */}
      <div className="w-2/3 bg-[#0B1E4A] border border-white/10 rounded-3xl shadow-2xl p-8">
        <div className="mb-8">
          <h1 className="text-3xl font-bold text-white">
            Page Visibility Settings
          </h1>
          <p className="text-sm text-gray-300 mt-2">
            Choose which pages should be visible or hidden in the admin panel.
          </p>
        </div>

        <div className="space-y-4">
          {otherFeatures.map((item) => (
            <div
              key={item.id}
              className="flex items-center justify-between bg-white/5 hover:bg-white/10 transition rounded-2xl px-5 py-4 border border-white/10"
            >
              <div>
                <p className="text-white text-lg font-semibold">{item.name}</p>
                <p className="text-sm text-gray-400">
                  Hide or show this page in the system
                </p>
              </div>

              {renderToggle(item)}
            </div>
          ))}

          {parentFeature && (
            <div className="bg-white/5 rounded-2xl border border-white/10 overflow-hidden">
              {/* Parent */}
              <div className="flex items-center justify-between px-5 py-4 hover:bg-white/10 transition">
                <div>
                  <p className="text-white text-lg font-semibold">
                    {parentFeature.name}
                  </p>
                  <p className="text-sm text-gray-400">
                    Hide or show this page in the system
                  </p>
                </div>

                <div className="flex items-center gap-3">
                  <button
                    type="button"
                    onClick={() => setOpenAiReports((prev) => !prev)}
                    className="text-white p-1 rounded hover:bg-white/10"
                  >
                    {openAiReports ? (
                      <ChevronUp size={20} />
                    ) : (
                      <ChevronDown size={20} />
                    )}
                  </button>

                  {renderToggle(parentFeature)}
                </div>
              </div>

              {/* Children */}
              {openAiReports && (
                <div className="px-4 pb-4 space-y-3">
                  {childFeatures.map((item) => (
                    <div
                      key={item.id}
                      className="ml-6 flex items-center justify-between bg-white/5 hover:bg-white/10 transition rounded-2xl px-5 py-4 border border-white/10"
                    >
                      <div>
                        <p className="text-white text-base font-semibold">
                          {item.name}
                        </p>
                        <p className="text-sm text-gray-400">
                          Hide or show this page in the system
                        </p>
                      </div>

                      {renderToggle(item)}
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}
        </div>
      </div>

      {/* Right column: Web Search + Auto Guest Login */}
      <div className="w-1/3 flex flex-col gap-6">
        {/* Web Search */}
        <div className="bg-[#0B1E4A] border border-white/10 rounded-3xl shadow-2xl p-8">
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-white">Web Search</h1>
              <p className="text-sm text-gray-400 mt-2">
                Toggle to enable web search
              </p>
            </div>

            <label className="relative inline-flex items-center cursor-pointer">
              <input
                type="checkbox"
                checked={webSearchFeature?.isEnabled ?? false}
                onChange={() =>
                  updateFeatureFlag(
                    "WebSearch",
                    !(webSearchFeature?.isEnabled ?? false),
                  )
                }
                className="sr-only peer"
              />
              <div
                className="w-14 h-8 bg-gray-600 rounded-full peer peer-checked:bg-blue-500
                after:content-[''] after:absolute after:top-1 after:left-1 after:bg-white
                after:rounded-full after:h-6 after:w-6 after:transition-all
                peer-checked:after:translate-x-6"
              ></div>
            </label>
          </div>
        </div>

        {/* Auto Guest Login */}
        <div className="bg-[#0B1E4A] border border-white/10 rounded-3xl shadow-2xl p-8">
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-3xl font-bold text-white">Auto Guest Login</h1>
              <p className="text-sm text-gray-400 mt-2">
                Automatically sign in users as guest — no authentication required
              </p>
            </div>

            <label className="relative inline-flex items-center cursor-pointer">
              <input
                type="checkbox"
                checked={autoGuestLoginFeature?.isEnabled ?? false}
                onChange={() =>
                  updateFeatureFlag(
                    "AutoGuestLogin",
                    !(autoGuestLoginFeature?.isEnabled ?? false),
                  )
                }
                className="sr-only peer"
              />
              <div
                className="w-14 h-8 bg-gray-600 rounded-full peer peer-checked:bg-blue-500
                after:content-[''] after:absolute after:top-1 after:left-1 after:bg-white
                after:rounded-full after:h-6 after:w-6 after:transition-all
                peer-checked:after:translate-x-6"
              ></div>
            </label>
          </div>
        </div>
      </div>
    </div>
  );
}
