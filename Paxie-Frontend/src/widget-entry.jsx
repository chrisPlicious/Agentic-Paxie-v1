import "./index.css";
import "./i18n";
import React from "react";
import { createRoot } from "react-dom/client";
import Chatbot from "./components/Chatbot";

const container = document.createElement("div");
container.id = "paxie-widget-root";
document.body.appendChild(container);

createRoot(container).render(
  <React.StrictMode>
    <Chatbot mode="floating" />
  </React.StrictMode>
);
