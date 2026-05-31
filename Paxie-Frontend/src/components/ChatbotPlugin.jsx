import Chatbot from "./Chatbot";

export default function ChatbotPlugin({ notify }) {
  return (
    <div className="w-full h-[100vh]">
      <Chatbot mode="plugin" />
    </div>
  );
}
