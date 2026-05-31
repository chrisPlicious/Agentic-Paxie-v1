import { useState } from 'react';
import { api } from '../../api/api';

export default function UserManagement({notify, fetchUsers}) {
    const [firstname, setFirstname] = useState("");
    const [lastname, setLastname] = useState("");
    const [username, setUsername] = useState("");
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [confirmPassword, setConfirmPassword] = useState("");
    const [saving, setSaving] = useState(false);

    const addUser = async (e) => {
        e.preventDefault();

        if (!firstname) { notify("Please enter a first name.", "error"); return; }
        if (!lastname) { notify("Please enter a last name.", "error"); return; }
        if (!username) { notify("Please enter a username.", "error"); return; }
        if (!email) { notify("Please enter an email address.", "error"); return; }
        if (!password) { notify("Please enter a password.", "error"); return; }
        if (password !== confirmPassword) { notify("Passwords do not match.", "error"); return; }

        setSaving(true);

        try {
            await api.addUser({
                UserName: username,
                Email: email,
                Password: password,
                FirstName: firstname,
                LastName: lastname,
            });

            setFirstname("");
            setLastname("");
            setUsername("");
            setEmail("");
            setPassword("");
            setConfirmPassword("");
            notify("User added successfully.", "success");
            fetchUsers();
        } catch (err) {
            const msg = err.response?.data?.[0]?.description || "Failed to add user. Try again later.";
            notify(msg, "error");
        } finally {
            setSaving(false);
        }
    };

    const cancel = () => {
        setFirstname("");
        setLastname("");
        setUsername("");
        setEmail("");
        setPassword("");
        setConfirmPassword("");
    };

    return (
        <div>
            <form className="space-y-2" onSubmit={saving ? undefined : addUser}>
                <label className="block">
                    <span className="text-white/90 text-sm">First Name</span>
                    <input
                        type="text"
                        required
                        value={firstname}
                        onChange={(e) => setFirstname(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Enter first name"
                    />
                </label>
                <label className="block">
                    <span className="text-white/90 text-sm">Last Name</span>
                    <input
                        type="text"
                        required
                        value={lastname}
                        onChange={(e) => setLastname(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Enter last name"
                    />
                </label>
                <label className="block">
                    <span className="text-white/90 text-sm">Username</span>
                    <input
                        type="text"
                        required
                        value={username}
                        onChange={(e) => setUsername(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Enter username"
                    />
                </label>
                <label className="block">
                    <span className="text-white/90 text-sm">Email</span>
                    <input
                        type="email"
                        required
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Enter email"
                    />
                </label>
                <label className="block">
                    <span className="text-white/90 text-sm">Password</span>
                    <input
                        type="password"
                        required
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Enter password"
                    />
                </label>
                <label className="block">
                    <span className="text-white/90 text-sm">Confirm Password</span>
                    <input
                        type="password"
                        required
                        value={confirmPassword}
                        onChange={(e) => setConfirmPassword(e.target.value)}
                        className="mt-2 block w-full rounded-lg bg-white/10 border border-white/20 px-4 py-2 text-white placeholder-white/60 focus:outline-none focus:ring-2 focus:ring-white/80"
                        placeholder="Confirm password"
                    />
                </label>

                <div className="pt-5">
                    <button
                        type="submit"
                        disabled={saving}
                        className="w-full bg-white text-[#183398] hover:bg-white/25 hover:text-white text-md font-bold py-1.5 rounded-full transition"
                    >
                        {saving ? "SAVING..." : "SAVE"}
                    </button>
                </div>
            </form>
            <button
                onClick={cancel}
                disabled={saving}
                className="w-full mt-2 bg-red-600 hover:bg-red-700 text-white text-md font-bold py-1.5 rounded-full transition"
            >
                CANCEL
            </button>
        </div>
    );
}
