import { useEffect, useState } from "react";
import { api } from "../../api/api";

export default function SystemPromptPreview({
  prompts,
  selectedAgent,
  setSelectedAgent,
}) {
  const currentPrompt =
    prompts.find((p) => p.agentType === Number(selectedAgent))?.systemPrompt ||
    "";

  return (
    <div className="md:w-1/8 lg:1/3 w-full p-8 bg-[#00092d] backdrop-blur-lg rounded-2xl border border-white/10 shadow-2xl overflow-y-auto">
      <div className="flex items-center justify-between pb-3 mb-4 border-b-2 border-b-white/50">
        <h2 className="text-xl font-bold text-white mb-4">Prompt Preview</h2>

        <select
          value={selectedAgent}
          onChange={(e) => setSelectedAgent(e.target.value)}
          className="text-gray-600 font-semibold p-1.5 border border-gray-300 rounded-lg hover:bg-white"
        >
          <option value={1}>Answering Model</option>
          <option value={0}>Identifier Model</option>
          <option value={2}>Reflection Model</option>
        </select>
      </div>

      <div className="bg-[#0B1E4A] rounded-lg p-4 h-[350px] overflow-auto">
        <p className="text-gray-200 text-sm font-mono whitespace-pre-wrap leading-relaxed">
          {currentPrompt}
        </p>
      </div>

      <div className="py-2 mt-auto text-right">
        <p className="text-sm text-gray-300 mb-4">
          This prompt defines how the AI behaves. Be careful when modifying it.
        </p>
      </div>
    </div>
  );
}
