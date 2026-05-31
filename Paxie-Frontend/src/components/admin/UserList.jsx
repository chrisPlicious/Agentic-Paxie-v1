import { useEffect, useState } from 'react';
import { Trash2 } from 'lucide-react';
import { api } from '../../api/api';

export default function UserList({notify}) {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [deletingId, setDeletingId] = useState(null);

    useEffect(() => {
        api.getUsers()
            .then(res => setUsers(res.data))
            .catch(err => console.error("Failed to fetch users:", err))
            .finally(() => setLoading(false));
    }, []);

    const handleDelete = async (id) => {
        if (!window.confirm("Are you sure you want to delete this user?")) return;
        setDeletingId(id);
        try {
            await api.deleteUser(id);
            setUsers(prev => prev.filter(u => u.id !== id));
            notify("User deleted successfully.", "success");
        } catch (err) {
            console.error("Failed to delete user:", err);
            notify("Failed to delete user. Try again later.", "error");
        } finally {
            setDeletingId(null);
        }
    };

    return (
        <div
            className="md:w-1/8 lg:1/3 w-full p-8 bg-[#00092d] backdrop-blur-lg rounded-2xl border border-white/10 shadow-2xl
            overflow-y-auto [&::-webkit-scrollbar]:w-2 [&::-webkit-scrollbar-track]:rounded-full
            [&::-webkit-scrollbar-thumb]:rounded-full [&::-webkit-scrollbar-thumb]:bg-white/50"
        >
            <div className="flex items-center justify-between pb-3 mb-4 border-b-2 border-b-white/50">
                <h1 className="text-2xl font-bold text-white pb-3">User List</h1>
            </div>

            <div className="w-full overflow-x-auto rounded-2xl border border-white/15 bg-white/10 backdrop-blur-lg shadow-2xl">
                <table className="w-full min-w-[720px] table-auto border-collapse">
                    <thead className="bg-white/10">
                        <tr className="[&>th]:px-5 [&>th]:py-4 [&>th]:text-sm [&>th]:font-semibold [&>th]:text-white/90">
                            <th>First Name</th>
                            <th>Last Name</th>
                            <th>Username</th>
                            <th>Email</th>
                            <th>Action</th>
                        </tr>
                    </thead>
                    <tbody className="divide-y divide-white/10">
                        {loading ? (
                            <tr>
                                <td colSpan={5} className="px-5 py-4 text-center text-white/60">Loading...</td>
                            </tr>
                        ) : users.length === 0 ? (
                            <tr>
                                <td colSpan={5} className="px-5 py-4 text-center text-white/60">No users found.</td>
                            </tr>
                        ) : (
                            users.map(user => (
                                <tr key={user.id} className="transition hover:bg-white/10">
                                    <td className="px-5 py-4 text-white font-semibold">{user.firstName}</td>
                                    <td className="px-5 py-4 text-white font-semibold">{user.lastName}</td>
                                    <td className="px-5 py-4 text-white/90">{user.userName}</td>
                                    <td className="px-5 py-4 text-white/90">{user.email}</td>
                                    <td className="px-5 py-4 text-center">
                                        <button
                                            onClick={() => handleDelete(user.id)}
                                            disabled={deletingId === user.id}
                                            className="text-red-400 hover:text-red-300 disabled:opacity-40 transition"
                                            title="Delete user"
                                        >
                                            <Trash2 size={18} />
                                        </button>
                                    </td>
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>
        </div>
    );
}
