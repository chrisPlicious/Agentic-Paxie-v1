import { useState, useEffect, useRef, useMemo, useCallback } from "react";
import { useDebouncedCallback } from "use-debounce";
import {
  Send,
  MessageCircle,
  Minus,
  ChevronUp,
  Paperclip,
  Maximize2,
  User,
  XCircle,
  Clock,
  Trash2,
  PlusCircle,
} from "lucide-react";
import { useTranslation } from "react-i18next";
import i18n from "../i18n";
import BotIcon from "./BotIcon";
import { api } from "../api/api";
import pdfToText from "react-pdftotext";
import { toast } from "react-toastify";
import Toast from "./Toast";
import { v4 as uuidv4 } from "uuid";
import Markdown from "react-markdown";
import FAQ from "./FAQ";
import FeedbackButtons from "./Feedback/FeedbackButtons";
import FeedbackModal from "./Feedback/FeedbackModal";

export default function Chatbot({
  externalOpen,
  externalMaximized,
  onOpenChange,
  onMaximizedChange,
  autoPrompt,
  autoPromptId,
  context,
  onClearContext,
  mode = "floating",
}) {
  const { t } = useTranslation();
  const username = localStorage.getItem("npax-username") || "guest";
  const displayName = localStorage.getItem("npax-usertype") === "guest" ? "Guest" : username;
  const userId = localStorage.getItem("npax-userid");
  const storageKey = useCallback((key) => `${key}-${username}`, [username]);

  const [saveHistory, setSaveHistory] = useState(() => {
    const u = localStorage.getItem('npax-username') || '';
    const val = localStorage.getItem(`npax-save-history-${u}`);
    return val === null ? true : val === 'true';
  });

  const [consentDismissed, setConsentDismissed] = useState(false);

  const [isOpen, setIsOpen] = useState(false);
  const [isMaximized, setIsMaximized] = useState(false);
  const [messages, setMessages] = useState([]);
  const [inputMessage, setInputMessage] = useState("");
  const [isTyping, setIsTyping] = useState(false);
  const [helpText, setHelpText] = useState("");
  const [showHelp, setShowHelp] = useState(true);
  const [attachedFile, setAttachedFile] = useState(null);
  const [isDragOver, setIsDragOver] = useState(false);
  const [convoId, setConvoId] = useState(uuidv4());
  const [showHistory, setShowHistory] = useState(false);
  const [sessions, setSessions] = useState([]);
  const [historyLoading, setHistoryLoading] = useState(false);

  const messagesEndRef = useRef(null);
  const chatButtonRef = useRef(null);
  const fileInputRef = useRef(null);
  const lastAutoPromptIdRef = useRef(null);
  const inputRef = useRef(null);

  const [showFAQ, setShowFAQ] = useState(true);

  const [feedbackMap, setFeedbackMap] = useState(() => {
    const stored = localStorage.getItem(storageKey("npax-feedback"));
    return stored ? JSON.parse(stored) : {};
  });
  const [feedbackModal, setFeedbackModal] = useState(null); // { queryLogId, isPositive }

  const isFullPage = mode === "fullpage";
  const isPlugin = mode === "plugin";

  useEffect(() => {
    if (isFullPage || isPlugin) {
      setIsOpen(true);
      setIsMaximized(true);
    }
  }, [isFullPage, isPlugin]);

  const hasConversation = useMemo(() => {
    return messages?.some((m) => m.sender === "user");
  }, [messages]);

  useEffect(() => {
    if (!autoPrompt || !autoPromptId) return;
    if (!externalOpen) return;
    if (isTyping) return;
    if (lastAutoPromptIdRef.current === autoPromptId) return;

    lastAutoPromptIdRef.current = autoPromptId;

    setInputMessage((prev) => (prev?.trim() ? prev : autoPrompt));

    setTimeout(() => {
      inputRef.current?.focus();
    }, 0);
  }, [autoPrompt, autoPromptId, externalOpen, isTyping]);

  useEffect(() => {
    if (!isOpen) return;

    if (hasConversation) {
      setShowFAQ(false);
      localStorage.setItem(storageKey("npax-faq-hidden"), "1");
      return;
    }

    const faqHidden = localStorage.getItem(storageKey("npax-faq-hidden")) === "1";
    setShowFAQ(!faqHidden);
  }, [isOpen, hasConversation, storageKey]);

  useEffect(() => {
    if (typeof externalOpen === "boolean") setIsOpen(externalOpen);
  }, [externalOpen]);

  useEffect(() => {
    if (typeof externalMaximized === "boolean")
      setIsMaximized(externalMaximized);
  }, [externalMaximized]);

  useEffect(() => {
    const handleBeforeUnload = () => {
      localStorage.removeItem(storageKey("npax-ref"));
      localStorage.removeItem(storageKey("convoId"));
      deleteSession();
    };

    window.addEventListener("beforeunload", handleBeforeUnload);

    return () => {
      window.removeEventListener("beforeunload", handleBeforeUnload);
    };
  }, []);

  const deleteSession = async () => {
    await api.deleteSession(convoId);
  };

  useEffect(() => {
    const ref = localStorage.getItem(storageKey("npax-ref"));

    if (!ref) {
      localStorage.removeItem(storageKey("npax-faq-hidden"));

      const greeting = {
        id: 1,
        text: "Hello! I'm Paxie, your AI assistant. How can I help you today?",
        sender: "bot",
        convoId: convoId,
        references: [],
      };

      const initial = [greeting];

      localStorage.setItem(storageKey("npax-ref"), JSON.stringify(initial));
      localStorage.setItem(storageKey("convoId"), convoId);

      setMessages(initial);
    } else {
      const stored = JSON.parse(ref);
      setMessages(stored);
      const hasUser = stored?.some((m) => m.sender === "user");
      if (!hasUser) {
        localStorage.removeItem(storageKey("npax-faq-hidden"));
      }
    }
  }, []);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  useEffect(() => {
    if (!isOpen && showHelp) {
      const fullMessage = t("chatbotHelpMessage");
      let index = 0;

      setHelpText("");

      const interval = setInterval(() => {
        if (index < fullMessage.length) {
          setHelpText(fullMessage.slice(0, index + 1));
          index++;
        } else {
          clearInterval(interval);
          setTimeout(() => setShowHelp(false), 1000);
        }
      }, 100);

      return () => clearInterval(interval);
    } else if (!isOpen && !showHelp) {
      setHelpText(t("chatbotHelpMessage"));
    }
  }, [isOpen, showHelp, t]);

  useEffect(() => {
    const handleLanguageChange = () => {
      setMessages((prevMessages) =>
        prevMessages.map((message) => {
          if (message.sender === "bot" && message.translationKey) {
            return {
              ...message,
              text: t(message.translationKey),
            };
          }
          return message;
        }),
      );
    };

    i18n.on("languageChanged", handleLanguageChange);

    return () => {
      i18n.off("languageChanged", handleLanguageChange);
    };
  }, [t]);

  useEffect(() => {
    localStorage.setItem(storageKey('npax-save-history'), String(saveHistory));
  }, [saveHistory, storageKey]);

  // Reset consent banner for every new conversation; also reset save-history to ON
  useEffect(() => {
    const dismissed = localStorage.getItem(`npax-consent-shown-${username}-${convoId}`) === 'true';
    setConsentDismissed(dismissed);
    if (!dismissed) {
      setSaveHistory(true);
    }
  }, [convoId, username]);

  // --- History handlers ---

  const loadSessions = async () => {
    if (!userId) return;
    setHistoryLoading(true);
    try {
      const res = await api.getAllSessionsByUID(userId);
      setSessions(res.data);
    } catch (err) {
      console.error("Failed to load sessions:", err);
    } finally {
      setHistoryLoading(false);
    }
  };

  const handleToggleHistory = () => {
    if (!showHistory) loadSessions();
    setShowHistory((prev) => !prev);
  };

  const handleNewChat = () => {
    const newId = uuidv4();
    setConvoId(newId);
    const greeting = {
      id: 1,
      text: "Hello! I'm Paxie, your AI assistant. How can I help you today?",
      sender: "bot",
      convoId: newId,
      references: [],
    };
    setMessages([greeting]);
    localStorage.setItem(storageKey("npax-ref"), JSON.stringify([greeting]));
    localStorage.setItem(storageKey("convoId"), newId);
    localStorage.removeItem(storageKey("npax-faq-hidden"));
    setShowFAQ(true);
    setShowHistory(false);
  };

  const handleResumeSession = async (sessionId) => {
    if (!userId) return;
    try {
      const res = await api.getHistory(userId, sessionId);
      const history = res.data;
      if (!history || history.length === 0) return;

      const mapped = [];
      history.forEach((row, i) => {
        mapped.push({
          id: `h-u-${i}`,
          text: row.user_message,
          sender: "user",
          convoId: sessionId,
          references: [],
        });
        mapped.push({
          id: `h-b-${i}`,
          text: row.ai_response,
          sender: "bot",
          convoId: sessionId,
          references: [],
        });
      });

      setConvoId(sessionId);
      setMessages(mapped);
      localStorage.setItem(storageKey("npax-ref"), JSON.stringify(mapped));
      localStorage.setItem(storageKey("convoId"), sessionId);
      setShowFAQ(false);
      setShowHistory(false);
    } catch (err) {
      console.error("Failed to load history:", err);
    }
  };

  const handleDeleteSession = async (sessionId, e) => {
    e.stopPropagation();
    try {
      await api.removeHistory(userId, sessionId);
      setSessions((prev) => prev.filter((s) => s.session_id !== sessionId));
      if (convoId === sessionId) handleNewChat();
    } catch (err) {
      console.error("Failed to delete session:", err);
    }
  };

  // --- Chat handlers ---

  const handleSendMessage = useDebouncedCallback(async (forcedText) => {
    const messageToSend =
      typeof forcedText === "string" ? forcedText : inputMessage;
    console.log(`Current Chatbot Context: ${context}`);
    const finalQuery = messageToSend;

    if (!finalQuery.trim() && !attachedFile) return;

    const currentFile = attachedFile;
    const msgId = uuidv4();

    const userMessage = {
      id: msgId,
      text: messageToSend,
      context: context || null,
      sender: "user",
      attachedFile: currentFile
        ? {
            name: currentFile.name,
            size: currentFile.size,
            type: currentFile.type,
          }
        : null,
      convoId: convoId,
    };

    setMessages((prev) => {
      const updated = [...prev, userMessage];
      localStorage.setItem(storageKey("npax-ref"), JSON.stringify(updated));
      return updated;
    });

    setShowFAQ(false);
    localStorage.setItem(storageKey("npax-faq-hidden"), "1");
    setInputMessage("");
    setAttachedFile(null);
    setIsTyping(true);

    if (fileInputRef.current) fileInputRef.current.value = "";

    var text = "";
    if (currentFile) {
      await pdfToText(currentFile)
        .then((txt) => (text = txt))
        .catch(() => console.error("Failed to extract text from pdf"));
    }

    try {
      var res = "";
      if (currentFile) {
        const query = finalQuery + " || Uploaded File: " + text;
        res = await api.getAIResponse(query, convoId, context, userId || "guest", saveHistory);
      } else {
        res = await api.getAIResponse(finalQuery, convoId, context, userId || "guest", saveHistory);
      }

      const responseData = res.data;
      const botMessage = {
        id: uuidv4(),
        text: responseData.text || responseData,
        sender: "bot",
        convoId: convoId,
        references: responseData.references || [],
        queryLogId: responseData.queryLogId || null,
      };

      setMessages((prev) => {
        const updated = [...prev, botMessage];
        localStorage.setItem(storageKey("npax-ref"), JSON.stringify(updated));
        return updated;
      });
    } catch (error) {
      console.error("Chatbot error:", error);
      const errorMessage = {
        text: t("chatbotError"),
        sender: "bot",
        references: [],
      };
      setMessages((prev) => {
        const updated = [...prev, errorMessage];
        localStorage.setItem(storageKey("npax-ref"), JSON.stringify(updated));
        return updated;
      });

      setShowFAQ(false);
      localStorage.setItem(storageKey("npax-faq-hidden"), "1");
    } finally {
      setIsTyping(false);
    }
  }, 300);

  const handleKeyPress = (e) => {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      handleSendMessage();
    }
  };

  const handleAttachClick = () => {
    fileInputRef.current.click();
  };

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      if (file.type === "application/pdf") {
        setAttachedFile(file);
      } else {
        notify("Wrong file type.", "warning");
      }
    }
  };

  const notify = (msg, status) => {
    if (status === "success") {
      toast.success(msg);
    } else if (status === "error") {
      toast.error(msg);
    } else if (status === "warning") {
      toast.info(msg);
    }
  };

  const handleFileClick = (file) => {
    if (!file) return;
    const url = URL.createObjectURL(file);
    window.open(url, "_blank");
  };

  const handleDragOver = (e) => {
    e.preventDefault();
    setIsDragOver(true);
  };

  const handleDragLeave = (e) => {
    e.preventDefault();
    setIsDragOver(false);
  };

  const handleDrop = (e) => {
    e.preventDefault();
    setIsDragOver(false);
    const file = e.dataTransfer.files[0];
    if (file) {
      const ext = file.name.split(".").pop().toLowerCase();
      if (["pdf"].includes(ext)) {
        setAttachedFile(file);
      }
    }
  };

  const handleFeedbackClick = (queryLogId, isPositive) => {
    setFeedbackModal({ queryLogId, isPositive });
  };

  const handleFeedbackSubmit = async (comment) => {
    if (!feedbackModal) return;
    try {
      const res = await api.submitFeedback({
        queryLogId: feedbackModal.queryLogId,
        isPositive: feedbackModal.isPositive,
        comment: comment,
      });
      const newMap = {
        ...feedbackMap,
        [feedbackModal.queryLogId]: {
          isPositive: feedbackModal.isPositive,
          feedbackId: res.data.id,
        },
      };
      setFeedbackMap(newMap);
      localStorage.setItem(storageKey("npax-feedback"), JSON.stringify(newMap));
    } catch (error) {
      console.error("Error submitting feedback:", error);
    }
    setFeedbackModal(null);
  };

  useEffect(() => {
    if (inputRef.current) {
      inputRef.current.style.height = "auto";

      const newHeight = Math.min(inputRef.current.scrollHeight, 120);
      inputRef.current.style.height = `${newHeight}px`;
      inputRef.current.style.overflowY =
        inputRef.current.scrollHeight > 120 ? "auto" : "hidden";
    }
  }, [inputMessage]);

  // Group sessions into Today / Yesterday / date-label buckets (preserving server sort order)
  const groupSessionsByDate = (list) => {
    const now = new Date();
    const todayStart = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    const yesterdayStart = new Date(todayStart);
    yesterdayStart.setDate(todayStart.getDate() - 1);

    const buckets = {};
    const bucketOrder = [];

    list.forEach((s) => {
      const ts = s.last_activity ? new Date(s.last_activity) : null;
      let label;

      if (!ts) {
        label = "Older";
      } else {
        const dayStart = new Date(ts.getFullYear(), ts.getMonth(), ts.getDate());
        if (dayStart >= todayStart) {
          label = "Today";
        } else if (dayStart >= yesterdayStart) {
          label = "Yesterday";
        } else {
          label = ts.toLocaleDateString("en-US", { month: "long", day: "numeric", year: "numeric" });
        }
      }

      if (!buckets[label]) {
        buckets[label] = [];
        bucketOrder.push(label);
      }
      buckets[label].push(s);
    });

    return bucketOrder.map((label) => ({ label, sessions: buckets[label] }));
  };

  const formatSessionTime = (isoString) => {
    if (!isoString) return "";
    return new Date(isoString).toLocaleTimeString("en-US", {
      hour: "numeric",
      minute: "2-digit",
      hour12: true,
    });
  };

  // Shared session list JSX used in both sidebar and floating overlay
  const SessionList = () => {
    const groups = groupSessionsByDate(sessions);
    return (
      <>
        {/* Header */}
        <div className="p-3 border-b border-gray-200">
          <p className="text-xs font-semibold text-gray-400 uppercase tracking-wider mb-2 px-1">
            Chat History
          </p>
          <button
            onClick={handleNewChat}
            className="w-full flex items-center justify-center gap-2 px-3 py-2 bg-blue-500 text-white rounded-lg hover:bg-blue-600 text-sm font-medium transition-colors"
          >
            <PlusCircle className="w-4 h-4" />
            New Chat
          </button>
        </div>

        {/* Session list */}
        <div className="flex-1 overflow-y-auto">
          {historyLoading ? (
            <div className="p-4 text-center text-gray-400 text-sm">Loading...</div>
          ) : sessions.length === 0 ? (
            <div className="p-4 text-center text-gray-400 text-sm">No previous chats</div>
          ) : (
            groups.map(({ label, sessions: groupSessions }) => (
              <div key={label}>
                <p className="px-3 pt-3 pb-1 text-xs font-semibold text-gray-400 uppercase tracking-wider">
                  {label}
                </p>
                {groupSessions.map((s) => (
                  <div
                    key={s.session_id}
                    className={`flex items-start justify-between px-3 py-2.5 hover:bg-gray-100 cursor-pointer border-b border-gray-100 group ${
                      convoId === s.session_id ? "bg-blue-50" : ""
                    }`}
                    onClick={() => handleResumeSession(s.session_id)}
                  >
                    <div className="flex-1 min-w-0 pr-1">
                      <p className="text-sm font-medium text-gray-700 truncate">
                        {s.title || "Untitled"}
                      </p>
                      <p className="text-xs text-gray-400 mt-0.5">
                        {formatSessionTime(s.last_activity)}
                        {s.message_count ? ` · ${s.message_count} messages` : ""}
                      </p>
                    </div>
                    <button
                      onClick={(e) => handleDeleteSession(s.session_id, e)}
                      className="opacity-0 group-hover:opacity-100 p-0.5 text-gray-400 hover:text-red-500 transition-all shrink-0 mt-0.5"
                    >
                      <Trash2 className="w-3.5 h-3.5" />
                    </button>
                  </div>
                ))}
              </div>
            ))
          )}
        </div>

        {/* Username footer */}
        <div className="p-3 border-t border-gray-200 flex items-center gap-2 shrink-0">
          <div className="w-8 h-8 rounded-full bg-blue-500 flex items-center justify-center shrink-0">
            <span className="text-white text-xs font-bold">
              {displayName.charAt(0).toUpperCase()}
            </span>
          </div>
          <span className="text-sm text-gray-600 truncate">{displayName}</span>
        </div>
      </>
    );
  };

  const showInputArea = !showHistory || isMaximized || isFullPage;

  const handleMaximize = () => {
    if (isPlugin) {
      window.parent.postMessage({ type: "paxie-toggle-fullwindow" }, "*");
    } else {
      setIsMaximized(!isMaximized);
      if (isMaximized) setShowHistory(false);
    }
  };

  const handleMinimize = () => {
    if (isPlugin) {
      window.parent.postMessage({ type: "paxie-minimize" }, "*");
    } else {
      setIsOpen(false);
      setShowHistory(false);
    }
  };

  return (
    <>
      {/* Floating Help Message */}
      {!isFullPage && !isPlugin && !isOpen && showHelp && (
        <div className="fixed bottom-24 right-8 px-4 py-2 rounded-lg shadow-lg transition-all bg-blue-500 text-white z-40">
          <div className="flex items-center gap-2">
            <MessageCircle className="w-4 h-4" />
            <span className="text-sm font-medium">{helpText}</span>
          </div>
        </div>
      )}

      {/* Chatbot Button */}
      {!isFullPage && !isPlugin && (
        <button
          ref={chatButtonRef}
          onClick={() => {
            const newState = !isOpen;
            if (newState) onClearContext?.();
            setIsOpen(newState);
            onOpenChange?.(newState);
          }}
          className={`fixed bottom-8 right-8 p-1 bg-gray-700 rounded-full shadow-lg flex items-center justify-center hover:scale-110 transition-transform duration-300 border-2 border-blue-600 z-40 ${
            isOpen ? "scale-110" : ""
          }`}
        >
          <div
            className={`transition-all duration-500 ease-in-out transform ${
              isOpen
                ? "rotate-180 opacity-100 scale-100"
                : "rotate-0 opacity-90 scale-95"
            }`}
          >
            {!isOpen ? (
              <BotIcon w={45} h={45} />
            ) : (
              <ChevronUp className="text-white h-11 w-11" />
            )}
          </div>
        </button>
      )}

      {/* Chat Window */}
      {isOpen && (
        <div
          className={`bg-gray-100 shadow-2xl flex flex-col overflow-hidden transition-all duration-300 animate-chatPopIn ${
            isFullPage
              ? "w-full h-full"
              : isMaximized
                ? "fixed inset-0 z-50 rounded-none"
                : "fixed bottom-24 right-8 ml-8 w-[380px] h-[450px] rounded-3xl z-50"
          }`}
        >
          {/* Chat Header */}
          <div className="bg-gradient-to-r from-blue-400 to-blue-600 p-2 flex items-center justify-between shrink-0">
            <div className="flex items-center gap-3">
              <div className="w-10 h-10 bg-white ml-1.5 rounded-full flex items-center justify-center">
                <BotIcon w={30} h={30} />
              </div>
              <h3 className="font-semibold text-white text-lg">
                Chat With Paxie
              </h3>
            </div>
            <div className="flex items-center gap-1">
              {userId && (
                <button
                  onClick={handleToggleHistory}
                  className={`text-white hover:bg-blue-600 rounded-lg p-1 transition-colors ${
                    showHistory ? "bg-blue-700" : ""
                  }`}
                  title="Chat History"
                >
                  <Clock className="w-5 h-5" />
                </button>
              )}
              {(!isFullPage || isPlugin) && (
                <>
                  <button
                    onClick={() => {
                      if (isPlugin) {
                        handleMaximize();
                      } else {
                        const newState = !isMaximized;
                        setIsMaximized(newState);
                        onMaximizedChange?.(newState);
                        if (!newState) setShowHistory(false);
                      }
                    }}
                    className="text-white hover:bg-blue-600 rounded-lg p-1 transition-colors"
                    title={isMaximized ? "Restore" : "Maximize"}
                  >
                    <Maximize2 className="w-5 h-5" />
                  </button>
                  <button
                    onClick={() => {
                      if (isPlugin) {
                        handleMinimize();
                      } else {
                        setIsOpen(false);
                        onOpenChange?.(false);
                        setIsMaximized(false);
                        onMaximizedChange?.(false);
                        setShowHistory(false);
                      }
                    }}
                    className="text-white hover:bg-blue-600 rounded-lg p-1 transition-colors"
                    title="Minimize"
                  >
                    <Minus className="w-6 h-6" />
                  </button>
                </>
              )}
            </div>
          </div>

          {/* Body: sidebar + messages (or history overlay for floating) */}
          <div className="flex-1 flex overflow-hidden">
            {/* History sidebar — maximized / fullpage / plugin only */}
            {showHistory && (isMaximized || isFullPage || isPlugin) && (
              <div className="w-64 bg-gray-50 border-r border-gray-200 flex flex-col shrink-0">
                <SessionList />
              </div>
            )}

            {/* History overlay — floating mode */}
            {showHistory && !isMaximized && !isFullPage ? (
              <div className="flex-1 flex flex-col bg-gray-50 overflow-hidden w-full">
                <SessionList />
              </div>
            ) : (
              /* Messages area */
              <div className="flex-1 overflow-y-auto p-6 bg-gray-100">
                {messages.map((message) => (
                  <div
                    key={message.id}
                    className={`group flex mb-4 ${message.sender === "user" ? "justify-end" : "justify-start"}`}
                  >
                    {isMaximized && message.sender !== "user" && (
                      <div className="w-10 h-10 mt-auto mr-2 bg-white rounded-full flex items-center justify-center">
                        <BotIcon w={30} h={30} />
                      </div>
                    )}

                    <div
                      className={`max-w-[85%] p-4 rounded-2xl ${
                        message.sender === "user"
                          ? "bg-blue-500 text-white rounded-br-none"
                          : "bg-white text-gray-700 rounded-bl-none shadow-sm"
                      }`}
                    >
                      <div className="text-sm leading-relaxed">
                        <Markdown
                          components={{
                            p: ({ children, ...props }) => <p className="mb-1" {...props}>{children}</p>,
                            ul: ({ children, ...props }) => <ul className="list-disc list-outside pl-5 mb-2" {...props}>{children}</ul>,
                            ol: ({ children, ...props }) => <ol className="list-decimal list-outside pl-5 mb-2" {...props}>{children}</ol>,
                            li: ({ children, ...props }) => <li className="mb-1" {...props}>{children}</li>,
                            a: ({ href, children, ...props }) => (
                              <a
                                href={href}
                                className="text-blue-500 underline hover:text-blue-700"
                                target="_blank"
                                rel="noopener noreferrer"
                                {...props}
                              >
                                {children}
                              </a>
                            ),
                          }}
                        >
                          {String(message.text || "").trim()}
                        </Markdown>

                        {message.references && message.references.length > 0 && (
                          <div className="mt-3 pt-2 border-t border-gray-200">
                            <p className="text-xs text-gray-400 mb-1">
                              References:
                            </p>
                            <div className="flex flex-col gap-1">
                              {message.references.map((ref, index) =>
                                ref.is_sensitive ? (
                                  <span
                                    key={index}
                                    className="text-xs text-yellow-500 flex items-center gap-1"
                                  >
                                    <Paperclip className="w-3 h-3" />
                                    {ref.filename} — Sorry, this file contains sensitive information.
                                  </span>
                                ) : (
                                  <a
                                    key={index}
                                    href={ref.url}
                                    target="_blank"
                                    rel="noopener noreferrer"
                                    className="text-xs text-blue-500 hover:text-blue-700 underline flex items-center gap-1"
                                  >
                                    <Paperclip className="w-3 h-3" />
                                    {ref.filename}
                                  </a>
                                )
                              )}
                            </div>
                          </div>
                        )}

                        {showFAQ && (
                          <FAQ
                            disabled={isTyping}
                            onSelect={(question) => {
                              handleSendMessage(question);
                              setShowFAQ(false);
                              localStorage.setItem(storageKey("npax-faq-hidden"), "1");
                            }}
                          />
                        )}
                      </div>

                      {message.attachedFile && (
                        <div className="mt-2">
                          <button
                            onClick={() => handleFileClick(message.attachedFile)}
                            className={`text-xs ${message.sender === "user" ? "text-blue-100 hover:text-blue-200" : "text-gray-600 hover:text-gray-800"} flex items-center gap-1 cursor-pointer underline`}
                          >
                            <Paperclip className="w-3 h-3" />
                            {message.attachedFile.name}
                          </button>
                        </div>
                      )}

                      {message.sender === "bot" && message.queryLogId && (
                        <div className="flex gap-1 mt-2 pt-1.5 border-t border-gray-100">
                          <FeedbackButtons
                            queryLogId={message.queryLogId}
                            feedbackState={feedbackMap[message.queryLogId] || null}
                            onFeedbackClick={handleFeedbackClick}
                            isLatest={message === [...messages].reverse().find(m => m.sender === "bot")}
                          />
                        </div>
                      )}
                    </div>

                    {isMaximized && message.sender === "user" && (
                      <div className="w-10 h-10 mt-auto ml-2 text-gray-400 bg-white rounded-full flex items-center justify-center">
                        <User w={30} h={30} />
                      </div>
                    )}
                  </div>
                ))}

                {isTyping && (
                  <div className="flex justify-start mb-4">
                    {isMaximized && (
                      <div className="w-10 h-10 mt-auto mr-2 bg-white rounded-full flex items-center justify-center">
                        <BotIcon w={30} h={30} />
                      </div>
                    )}
                    <div className="min-w-16 h-10 mt-auto mr-2 bg-white rounded-full flex items-center justify-center">
                      <div className="flex space-x-1">
                        <div className="w-2 h-2 bg-gray-400 rounded-full animate-bounce"></div>
                        <div
                          className="w-2 h-2 bg-gray-400 rounded-full animate-bounce"
                          style={{ animationDelay: "0.1s" }}
                        ></div>
                        <div
                          className="w-2 h-2 bg-gray-400 rounded-full animate-bounce"
                          style={{ animationDelay: "0.2s" }}
                        ></div>
                      </div>
                    </div>
                  </div>
                )}

                <div ref={messagesEndRef} />
              </div>
            )}
          </div>

          {/* Attached File */}
          {showInputArea && attachedFile && (
            <div className="px-4 py-2 bg-gray-100 border-t border-gray-200 shrink-0">
              <div className="text-xs text-gray-500 mb-1">Attached file:</div>
              <div className="text-sm text-gray-700 flex items-center gap-1">
                <Paperclip className="w-3 h-3" />
                {attachedFile.name}
                <button
                  onClick={() => setAttachedFile(null)}
                  className="ml-2 transition-all ease-in-out hover:scale-110"
                >
                  <XCircle className="text-gray-400" />
                </button>
              </div>
            </div>
          )}

          {/* Consent Banner */}
          {!consentDismissed && (
            <div className={`mb-2 rounded-xl overflow-hidden shadow-sm border border-blue-100 ${isMaximized || isFullPage ? 'mx-auto w-full max-w-md' : 'mx-3'}`}>
              <div className="bg-gradient-to-r from-blue-600 to-blue-500 px-3 py-2 flex items-center justify-between">
                <p className="text-white text-xs font-semibold tracking-wide uppercase">
                  Privacy Preference
                </p>
                <button
                  onClick={() => {
                    setConsentDismissed(true);
                    localStorage.setItem(`npax-consent-shown-${username}-${convoId}`, 'true');
                  }}
                  className="text-white/70 hover:text-white text-base leading-none transition-colors"
                  aria-label="Dismiss"
                >
                  &times;
                </button>
              </div>
              <div className="bg-white px-3 py-2.5 flex items-center justify-between gap-3">
                <p className="text-xs text-gray-600 leading-snug flex-1">
                  We save your conversation history to improve your experience.
                </p>
                <div className="flex items-center gap-2 shrink-0">
                  <span className="text-xs font-medium text-gray-500">
                    {saveHistory ? 'On' : 'Off'}
                  </span>
                  <button
                    role="switch"
                    aria-checked={saveHistory}
                    onClick={() => setSaveHistory(!saveHistory)}
                    className={`relative inline-flex h-5 w-9 items-center rounded-full transition-colors duration-200 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500 focus-visible:ring-offset-1 ${
                      saveHistory ? 'bg-blue-500' : 'bg-gray-300'
                    }`}
                  >
                    <span
                      className={`inline-block h-4 w-4 transform rounded-full bg-white shadow transition-transform duration-200 ${
                        saveHistory ? 'translate-x-4' : 'translate-x-0.5'
                      }`}
                    />
                  </button>
                </div>
              </div>
            </div>
          )}

          {/* Input */}
          {showInputArea && (
            <div
              className={`p-4 bg-white border-t border-gray-200 shrink-0 ${isDragOver ? "bg-blue-50 border-blue-300" : ""}`}
              onDragOver={handleDragOver}
              onDragLeave={handleDragLeave}
              onDrop={handleDrop}
            >
              <div className="flex gap-2 items-center bg-gray-100 rounded-full px-4 py-2">
                <button
                  onClick={handleAttachClick}
                  className="p-1 hover:bg-gray-200 rounded-full transition-colors"
                  disabled={isTyping}
                >
                  <Paperclip className="w-4 h-4 text-gray-500" />
                </button>
                <textarea
                  ref={inputRef}
                  value={inputMessage}
                  onChange={(e) => setInputMessage(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === "Enter" && !e.shiftKey) {
                      e.preventDefault();
                      handleKeyPress(e);
                    }
                  }}
                  placeholder={t("chatbotPlaceholder")}
                  className="flex-1 bg-transparent text-sm text-gray-700 placeholder-gray-400 focus:outline-none resize-none max-h-[120px] overflow-y-auto leading-5 py-1"
                  disabled={isTyping}
                  rows={1}
                />
                <button
                  onClick={handleSendMessage}
                  disabled={(!inputMessage.trim() && !attachedFile) || isTyping}
                  className={`p-2 rounded-full transition-colors ${
                    (!inputMessage.trim() && !attachedFile) || isTyping
                      ? "bg-gray-300 cursor-not-allowed"
                      : "bg-blue-500 hover:bg-blue-600"
                  }`}
                >
                  <Send className="w-4 h-4 text-white" />
                </button>
              </div>
              <input
                type="file"
                ref={fileInputRef}
                onChange={handleFileChange}
                accept=".pdf"
                style={{ display: "none" }}
              />
            </div>
          )}

          <Toast />
        </div>
      )}

      {/* Feedback Modal */}
      {feedbackModal && (
        <FeedbackModal
          isPositive={feedbackModal.isPositive}
          onSubmit={handleFeedbackSubmit}
          onClose={() => setFeedbackModal(null)}
        />
      )}
    </>
  );
}
