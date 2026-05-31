import { useState } from "react";
import { api } from "../../api/api";

export default function SystemPrompt({notify, prompts, selectedAgent, refreshPrompts,}) {
const [editing, setEditing] = useState(false)
const [systemPrompt, setSystemPrompt] = useState("")

const currentPromptData =
    prompts.find((p) => p.agentType === Number(selectedAgent)) || null;

const handleEdit = () => {
    if (!currentPromptData) {
      notify("No prompt found for the selected agent.", "warning");
      return;
    }

    setSystemPrompt(currentPromptData.systemPrompt || "");
    setEditing(true);
  };


const handleSave = async () => {
    const confirmed = window.confirm(
      "Are you sure you want to update the system prompt? This will affect how the AI behaves."
    );

    if (!confirmed) return;

    if (!currentPromptData) {
      notify("No prompt found for the selected agent.", "warning");
      return;
    }

    try {
      await api.editAgentSystemPrompts({
        id: currentPromptData.id,
        systemPrompt,
        agentType: currentPromptData.agentType,
      });
      
      // reload db
      await api.reloadPrompts();

      notify("Prompt Successfully Edited", "success");
      setEditing(false);
      refreshPrompts();
      setSystemPrompt("");
    } catch (e) {
      console.error(e);
      notify("Failed to update system prompt.", "error");
    }
  };


 const cancel = () => {
    setSystemPrompt("");
    setEditing(false);

  };

    return (
        <div className="flex-row justify-between gap-6 ">
            {/* Upload Input */}

            <div className="flex justify-between items-center mb-2">
                <label className="text-sm text-gray-300 mt-2">
                    Edit Prompt
                </label>

                <span className="text-xs text-gray-400 mt-2 text-right">
                    {(editing ? systemPrompt.length : 0)} / 4000 characters
                </span>
            </div>

            <textarea
             value={systemPrompt}
             disabled={!editing}
			  minLength={10}
			  maxLength={4000}
              onChange={(e) => setSystemPrompt(e.target.value)}
              className="w-full h-[350px] bg-[#0B1E4A] text-white font-mono text-sm
                p-4 rounded-lg border border-blue-900 focus:outline-none focus:ring-2
                focus:ring-blue-500 resize-none"
                placeholder="Enter AI system instructions..."
            />

            {/* Upload Button */}
            <div className="flex w-full"> 
            {! editing ? (
                <button 
                onClick={handleEdit}
                className={`w-full mt-6 bg-white text-[#183398] hover:bg-white/25  hover:text-white text-md font-bold py-2 px-4 rounded-full transition`}>
                    Edit Prompt
                </button>
                ):(
                    <>
                    
              <button
                onClick={handleSave}
                disabled={systemPrompt.trim().length < 10}
                className="w-full mt-2 bg-white text-[#183398] hover:bg-white/25  hover:text-white text-md font-bold py-1.5 rounded-full transition"
              >
                Save
              </button>

              <button
                onClick={cancel}
                className="w-full mt-2 bg-red-600 hover:bg-red-700 text-white text-md font-bold py-2 px-4 rounded-full transition"
              >
                Cancel
              </button>
                    </>
                )
            }
    
            </div> 
        </div>
    )
}