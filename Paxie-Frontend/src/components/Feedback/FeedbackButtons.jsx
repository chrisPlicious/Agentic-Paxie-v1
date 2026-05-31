// import { useState } from 'react';
import { ThumbsUp, ThumbsDown } from 'lucide-react';

export default function FeedbackButtons({ queryLogId, feedbackState, onFeedbackClick, isLatest }) {
    const isSelected = feedbackState !== null && feedbackState !== undefined;
    const isPositive = feedbackState?.isPositive;

    return (
        <div className={`flex gap-1 mt-1 ${isLatest ? 'opacity-100' : 'opacity-0 group-hover:opacity-100'} transition-opacity duration-200`}>
            <button
                onClick={() => onFeedbackClick(queryLogId, true)}
                disabled={isSelected}
                className={`p-1 rounded-full transition-colors ${
                    isSelected && isPositive
                        ? 'text-green-500'
                        : 'text-gray-400 hover:text-green-500 hover:bg-gray-100'
                }`}
                title="Helpful"
            >
                <ThumbsUp className="w-5 h-5" fill={isSelected && isPositive ? 'currentColor' : 'none'} />
            </button>
            <button
                onClick={() => onFeedbackClick(queryLogId, false)}
                disabled={isSelected}
                className={`p-1 rounded-full transition-colors ${
                    isSelected && !isPositive
                        ? 'text-red-500'
                        : 'text-gray-400 hover:text-red-500 hover:bg-gray-100'
                }`}
                title="Not helpful"
            >
                <ThumbsDown className="w-5 h-5" fill={isSelected && !isPositive ? 'currentColor' : 'none'} />
            </button>

            <p className='ml-2'>
                Was this helpful?
            </p>
        </div>
    );
}
