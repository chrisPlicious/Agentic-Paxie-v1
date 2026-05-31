import { useEffect, useState } from "react";
import { ThumbsUp, ThumbsDown, Download } from "lucide-react";
import { api } from "../../api/api";
import DatePicker from "react-datepicker";
import "react-datepicker/dist/react-datepicker.css";

export default function FeedbackPage() {
  const [feedbacks, setFeedbacks] = useState([]);
  const [pageNumber, setPageNumber] = useState(1);
  const pageSize = 10;
  const [totalPages, setTotalPages] = useState(0);
  const [filter, setFilter] = useState(""); // "" = all, "true" = positive, "false" = negative
  const [dateRange, setDateRange] = useState([null, null]);
  const [startDate, endDate] = dateRange;
  const [exporting, setExporting] = useState(false);

  const loadTotalPages = async () => {
    try {
      const isPositive = filter === "" ? undefined : filter === "true";
      const res = await api.getFeedbackPages(pageSize, isPositive);
      setTotalPages(Number(res?.data ?? 0));
    } catch (e) {
      console.error(e);
      setTotalPages(0);
    }
  };

  const loadFeedbacks = async () => {
    try {
      const isPositive = filter === "" ? undefined : filter === "true";
      const res = await api.getFeedback(pageNumber, pageSize, isPositive);
      setFeedbacks(Array.isArray(res?.data) ? res.data : []);
    } catch (e) {
      console.error(e);
      setFeedbacks([]);
    }
  };

  const formatDate = (d) => {
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, "0");
    const day = String(d.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
  };

  const handleExport = async () => {
    if (!startDate || !endDate) return alert("Please select both dates.");
    setExporting(true);
    try {
      const isPositive = filter === "" ? undefined : filter === "true";
      const start = formatDate(startDate);
      const end = formatDate(endDate);
      const res = await api.exportFeedbackCsv(start, end, isPositive);
      const blob = new Blob(["\uFEFF", res.data], { type: "text/csv;charset=utf-8;" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `User_Feedback_Report_From_${start}_To_${end}.csv`;
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (e) {
      console.error(e);
      alert("Export failed");
    } finally {
      setExporting(false);
    }
  };

  useEffect(() => {
    loadTotalPages();
  }, [filter]);

  useEffect(() => {
    loadFeedbacks();
  }, [pageNumber, filter]);

  useEffect(() => {
    setPageNumber(1);
  }, [filter]);

  function HoverCell({ children }) {
    return (
      <div className="relative group min-w-0">
        <div className="truncate cursor-pointer">{children}</div>
        <div
          className="
            hidden absolute z-[9999] group-hover:block
            top-full mb-2 left-0
            bg-[#0b1f3a] border border-white/20
            text-white text-xs
            p-3 rounded-xl shadow-xl w-max
            min-w-[220px] max-w-[500px]
            whitespace-pre-wrap break-words
        "
        >
          {children}
        </div>
      </div>
    );
  }

  return (
    <>
      <div className="flex items-center gap-3 mb-4 flex-wrap">
        <DatePicker
          selectsRange
          startDate={startDate}
          endDate={endDate}
          onChange={(update) => setDateRange(update)}
          isClearable
          placeholderText="Select date range"
          className="rounded-lg border border-white/15 bg-white/10 px-3 py-2 text-sm text-white/90 outline-none w-[220px]"
          dateFormat="MM/dd/yyyy"
        />
        <button
          onClick={handleExport}
          disabled={exporting}
          className="flex items-center gap-2 rounded-lg bg-blue-600 hover:bg-blue-500 px-4 py-2 text-sm text-white disabled:opacity-50 transition"
        >
          <Download className="w-4 h-4" />
          {exporting ? "Exporting..." : "Export CSV"}
        </button>
      </div>

      <div className="w-full overflow-x-auto rounded-2xl border border-blue-400/10 bg-[#0b1f3a] backdrop-blur-lg shadow-[0_0_40px_rgba(0,0,0,0.6)] mt-6">
        <div className="w-full overflow-x-auto">
          <table className="w-full min-w-[800px] table-auto border-collapse">
            <thead className="bg-[#27304d] border-b border-blue-400/10">
              <tr className="[&>th]:px-5 [&>th]:py-4 [&>th]:text-left [&>th]:text-sm [&>th]:font-semibold [&>th]:text-white/90">
                <th>Date</th>
                <th>User Query</th>
                <th>AI Response</th>
                <th>
                  <select
                    value={filter}
                    onChange={(e) => setFilter(e.target.value)}
                    className="rounded-lg border border-white/15 bg-white/10 px-3 py-2 text-sm text-white/90 outline-none"
                  >
                    <option value="" className="text-gray-800">
                      All Ratings
                    </option>
                    <option value="true" className="text-gray-800">
                      Positive
                    </option>
                    <option value="false" className="text-gray-800">
                      Negative
                    </option>
                  </select>
                </th>
                <th>Comment</th>
                <th>Model</th>
              </tr>
            </thead>

            <tbody className="divide-y divide-blue-400/5 bg-[#27304d]">
              {feedbacks.length > 0 ? (
                feedbacks.map((item) => (
                  <tr
                    key={item.id}
                    className="border-b border-blue-400/5 hover:bg-[#0056e5] transition-colors duration-200"
                  >
                    <td className="px-5 py-4 text-white/90 whitespace-nowrap">
                      {new Date(item.createdAt).toLocaleString()}
                    </td>
                    <td className="relative overflow-visible px-5 py-4 text-white/90 max-w-[200px]">
                      <HoverCell>{item.userQuery || "-"}</HoverCell>
                    </td>
                    <td className="relative overflow-visible px-5 py-4 text-white/90 max-w-[250px]">
                      <HoverCell>{item.aiResponse || "-"}</HoverCell>
                    </td>
                    <td className="px-5 py-4 text-center">
                      {item.isPositive ? (
                        <ThumbsUp
                          className="w-5 h-5 text-green-400 inline"
                          fill="currentColor"
                        />
                      ) : (
                        <ThumbsDown
                          className="w-5 h-5 text-red-400 inline"
                          fill="currentColor"
                        />
                      )}
                    </td>
                    <td className="relative overflow-visible px-5 py-4 text-white/90 max-w-[250px]">
                      <HoverCell>{item.comment || "-"}</HoverCell>
                    </td>
                    <td className="px-5 py-4 text-white/90">
                      {item.answeringModel || "-"}
                    </td>
                  </tr>
                ))
              ) : (
                <tr>
                  <td
                    colSpan={6}
                    className="px-5 py-16 text-center align-middle"
                  >
                    <p className="text-white/80 text-sm">No feedback yet.</p>
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>

        <div className="flex items-center bg-[#27304d] justify-between px-5 py-4 border-t border-white/10">
          <button
            className="rounded-lg border border-white/15 bg-white/10 px-3 py-1.5 text-sm text-white/90 disabled:opacity-40"
            disabled={pageNumber <= 1}
            onClick={() => setPageNumber((p) => Math.max(1, p - 1))}
          >
            Prev
          </button>
          <p className="text-sm text-white/70">
            Page {pageNumber} of {totalPages}
          </p>
          <button
            className="rounded-lg border border-white/15 bg-white/10 px-3 py-1.5 text-sm text-white/90 disabled:opacity-40"
            disabled={pageNumber >= totalPages}
            onClick={() => setPageNumber((p) => p + 1)}
          >
            Next
          </button>
        </div>
      </div>
    </>
  );
}
