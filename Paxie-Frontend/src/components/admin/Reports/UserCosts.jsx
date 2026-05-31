import { useState, useEffect } from "react";
import { api } from "../../../api/api";
import { LoaderCircle } from "lucide-react";

export default function UserCosts() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);

  const fetchData = async () => {
    try {
      const res = await api.getCostsByUser();
      setData(res.data || []);
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
    const interval = setInterval(fetchData, 10000);
    return () => clearInterval(interval);
  }, []);

  if (loading) {
    return (
      <div className="flex justify-center py-20">
        <LoaderCircle className="animate-spin text-white" size={32} />
      </div>
    );
  }

  return (
    <div className="mt-6 overflow-x-auto rounded-2xl border border-white/10 bg-[#27304d]">
      <table className="w-full text-sm text-left text-white">
        <thead className="text-xs uppercase bg-white/10">
          <tr>
            <th className="px-6 py-4">User</th>
            <th className="px-6 py-4 text-right">Total Queries</th>
            <th className="px-6 py-4 text-right">Total Tokens</th>
            <th className="px-6 py-4 text-right">Total Cost (USD)</th>
            <th className="px-6 py-4 text-right">Avg Cost/Query</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-blue-400/5">
          {data.length === 0 ? (
            <tr><td colSpan={5} className="px-6 py-8 text-center text-white/60">No query data available</td></tr>
          ) : (
            data.map((row) => (
              <tr key={row.userId} className="hover:bg-[#0056e5] transition-colors">
                <td className="px-6 py-3 font-medium">{row.userId}</td>
                <td className="px-6 py-3 text-right">{row.queryCount}</td>
                <td className="px-6 py-3 text-right">{row.totalTokenUsage.toLocaleString()}</td>
                <td className="px-6 py-3 text-right">${row.totalQueryCost.toFixed(4)}</td>
                <td className="px-6 py-3 text-right">${row.averageCostPerQuery.toFixed(4)}</td>
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  );
}
