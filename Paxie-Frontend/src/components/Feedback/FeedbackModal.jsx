import { useState } from 'react';
import { X } from 'lucide-react';

export default function FeedbackModal({ isPositive, onSubmit, onClose }) {
    const [comment, setComment] = useState('');

    const handleSubmit = () => {
        onSubmit(comment.trim() || null);
    };

    return (
        <div className="fixed inset-0 z-[9999] flex items-center justify-center bg-black/40">
            <div className="bg-white rounded-2xl shadow-xl w-[100%] max-w-[650px] p-6">
                <div className="flex items-center justify-between mb-4">
                    <h3 className="text-lg font-semibold text-gray-800">
                        {isPositive ? 'What was helpful?' : 'What could be improved?'}
                    </h3>
                    <button onClick={onClose} className="text-gray-400 hover:text-gray-600">
                        <X className="w-5 h-5" />
                    </button>
                </div>
                <textarea
                    value={comment}
                    onChange={(e) => setComment(e.target.value)}
                    onInput={(e) => { e.target.style.height = 'auto'; e.target.style.height = e.target.scrollHeight + 'px'; }}
                    placeholder="Optional: Share more details..."
                    className="w-full min-h-24 max-h-full p-3 border border-gray-200 rounded-lg text-sm text-gray-700 resize-none overflow-y-auto focus:outline-none focus:ring-2 focus:ring-blue-400"
                />
                <div className="flex flex-col gap-2 my-2">
                    <p className='text-sm text-gray-400 mt-2 italic'>
                        {isPositive
                            ?"Thank you for taking the time. Your feedback helps us understand what's working well and keeps Paxie improving for everyone."
                            :"Thank you for taking the time. Your feedback is valuable in helping us improve Paxie's accuracy and usefulness."
                        }
                    </p>
                    <div className='flex justify-end gap-2'>
                        <button
                            onClick={onClose}
                            className="px-4 py-2 text-sm text-gray-600 hover:bg-gray-100 rounded-lg"
                        >
                            Cancel
                        </button>
                        <button
                            onClick={handleSubmit}
                            className="px-4 py-2 text-sm text-white bg-blue-500 hover:bg-blue-600 rounded-lg"
                        >
                            Submit
                        </button>
                    </div>
                </div>
            </div>
        </div>
    );
}
