import { useState, useContext } from "react";
import { useCodeIndex, MethodInfo } from "@/hooks/useCodeIndex";
import { VersionContext } from "@/contexts/VersionContext";

export function CodeSearchPage() {
  const { version } = useContext(VersionContext);
  const { codeIndex, loading, error } = useCodeIndex(version);
  const [searchTerm, setSearchTerm] = useState("");

  const filteredMethods = codeIndex.filter((method) =>
    method.Name.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div>
      <h1 className="text-3xl font-bold mb-4">Code Search</h1>
      <input
        type="text"
        placeholder="Search for methods..."
        className="w-full p-2 mb-4 bg-gray-700 text-white rounded"
        value={searchTerm}
        onChange={(e) => setSearchTerm(e.target.value)}
      />

      {loading && <div>Loading code index for version {version}...</div>}
      {error && <div className="text-red-500">{error}</div>}

      <div className="space-y-4">
        {filteredMethods.map((method, index) => (
          <div key={index} className="p-4 bg-gray-800 rounded">
            <h2 className="text-xl font-bold text-blue-400">{method.Name}</h2>
            <p className="mt-2">{method.Summary || "No summary available."}</p>
            <div className="mt-2 text-sm text-gray-400">
              {method.FilePath} - Line {method.LineNumber}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
