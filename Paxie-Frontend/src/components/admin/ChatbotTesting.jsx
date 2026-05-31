import Chatbot from "../Chatbot";

export default function ChatbotTesting({ notify }) {
  return (
    <div className="w-full h-[100vh]">
      <Chatbot mode="fullpage" />
    </div>
  );
}