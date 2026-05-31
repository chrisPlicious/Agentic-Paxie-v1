/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./src/components/Chatbot.jsx",
    "./src/components/BotIcon.jsx",
    "./src/components/Toast.jsx",
    "./src/components/FAQ.jsx",
    "./src/components/Feedback/FeedbackButtons.jsx",
    "./src/components/Feedback/FeedbackModal.jsx",
    "./src/widget-entry.jsx",
  ],
  important: "#paxie-widget-root",
  theme: {
    extend: {
      keyframes: {
        chatPopIn: {
          "0%": { transform: "translateY(20px) scale(0.95)", opacity: "0" },
          "100%": { transform: "translateY(0) scale(1)", opacity: "1" },
        },
      },
      animation: {
        chatPopIn: "chatPopIn 0.4s ease-out forwards",
      },
    },
  },
  plugins: [],
};
