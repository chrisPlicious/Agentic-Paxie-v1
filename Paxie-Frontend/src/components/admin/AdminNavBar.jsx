import { useNavigate } from "react-router-dom";
import nPaxImage from "../../assets/npax-white.png";
import nPaxIcon from "../../assets/npax-white-2.png";

import { api } from "../../api/api";
import {
	Files,
	Package,
	Briefcase,
	Brain,
	DollarSign,
	Terminal,
	BarChart3,
	MessageCircle,
	Settings,
	LogOut,
	ChevronLeft,
	ChevronRight,
	ThumbsUp,
	User,
} from "lucide-react";
import { useState } from "react";

const navItems = [
	{ key: "files", label: "Manage Files", icon: Files, feature: "Manage Files" },
	{ key: "producstandservices", label: "Products & Services", icon: Package, feature: "Products and Service" },
	{ key: "addJob", label: "Manage Jobs", icon: Briefcase, feature: "Manage Jobs" },
	{ key: "models", label: "AI Models", icon: Brain, feature: "AI Models" },
	{ key: "costing", label: "Model Costing", icon: DollarSign, feature: "Model Costing" },
	{ key: "systemPrompt", label: "System Prompt", icon: Terminal, feature: "System Prompt" },
	{ key: "report", label: "AI Reports", icon: BarChart3, feature: "AI Reports" },
	{ key: "chatbottesting", label: "Chatbot Testing", icon: MessageCircle, feature: "Chatbot Testing" },
	{ key: "feedback", label: "Feedback", icon: ThumbsUp, feature: "User Feedback" },
	{ key: "usermanagement", label: "User Management", icon: User, feature: "User Management" },
	{ key: "settings", label: "Settings", icon: Settings, feature: null },
];

export default function AdminNavBar({ setMode, mode, features }) {
	const navigate = useNavigate();
	const [collapsed, setCollapsed] = useState(false);

	const handleLogout = async () => {
		try {
			await api.logout();
			localStorage.removeItem("authToken");
			navigate("/admin/login");
		} catch (e) {
			if (e.response?.data?.isLogout) {
				localStorage.removeItem("authToken");
				navigate("/admin/login");
			}
		}
	};

	const isEnabled = (name) =>
		features?.find((f) => f.name === name)?.isEnabled ?? false;

	return (
		<aside
			className={`flex flex-col h-screen sticky top-0 bg-[#00092d] border-r border-white/10 transition-all duration-300 overflow-hidden ${
				collapsed ? "w-[72px]" : "w-60"
			}`}
		>
			{/* Logo */}
			<div className="relative flex items-center px-4 py-5 border-b border-white/10 h-[68px]">
				<img
					src={nPaxIcon}
					alt="nPax Logo"
					className="h-8 absolute left-4 transition-opacity duration-300"
				/>
				<img
					src={nPaxImage}
					alt="nPax Logo"
					className={`h-8 w-auto transition-opacity duration-300 ${collapsed ? "opacity-0" : "opacity-100"}`}
				/>
				<span
					className={`text-white font-semibold text-lg whitespace-nowrap ml-2 transition-opacity duration-300 ${collapsed ? "opacity-0" : "opacity-100"}`}
				>
					Admin
				</span>
			</div>

			{/* Navigation */}
			<nav className="flex-1 overflow-y-auto py-3 px-2 space-y-1">
				{navItems.map(({ key, label, icon: Icon, feature }) => {
					if (feature && !isEnabled(feature)) return null;

					const isActive = mode === key;

					return (
						<button
							key={key}
							onClick={() => setMode(key)}
							title={collapsed ? label : undefined}
							className={`flex items-center gap-3 w-full px-3 py-2.5 rounded-lg text-sm font-medium transition-all duration-200 group
								${isActive
									? "bg-white/15 text-white shadow-md"
									: "text-white/70 hover:bg-white/10 hover:text-white"
								}`}
						>
							<Icon
								size={20}
								className={`flex-shrink-0 transition-colors ${
									isActive ? "text-blue-400" : "text-white/50 group-hover:text-white/80"
								}`}
							/>
							{!collapsed && (
								<span className="whitespace-nowrap overflow-hidden text-ellipsis">
									{label}
								</span>
							)}
						</button>
					);
				})}
			</nav>

			{/* Bottom section */}
			<div className="border-t border-white/10 px-2 py-3 space-y-1">
				{/* Collapse toggle */}
				<button
					onClick={() => setCollapsed((c) => !c)}
					className="flex items-center gap-3 w-full px-3 py-2.5 rounded-lg text-sm font-medium text-white/70 hover:bg-white/10 hover:text-white transition-all duration-200"
				>
					{collapsed ? <ChevronRight size={20} className="flex-shrink-0" /> : <ChevronLeft size={20} className="flex-shrink-0" />}
					{!collapsed && <span>Collapse</span>}
				</button>

				{/* Logout */}
				<button
					onClick={handleLogout}
					className="flex items-center gap-3 w-full px-3 py-2.5 rounded-lg text-sm font-medium text-red-400/80 hover:bg-red-500/10 hover:text-red-400 transition-all duration-200"
					title={collapsed ? "Logout" : undefined}
				>
					<LogOut size={20} className="flex-shrink-0" />
					{!collapsed && <span>Logout</span>}
				</button>
			</div>
		</aside>
	);
}
