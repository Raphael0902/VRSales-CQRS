import { Outlet, Link } from "react-router-dom";
import { useGitInfo } from "@/hooks/useGitInfo";
import { useContext } from "react";
import { VersionContext } from "@/contexts/VersionContext";

export function RootLayout() {
  const { gitInfo, loading, error } = useGitInfo();
  const { setVersion } = useContext(VersionContext);

  const handleVersionChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    setVersion(e.target.value);
  };

  return (
    <div className="flex flex-col min-h-screen">
      <header className="bg-gray-800 text-white p-4 flex justify-between items-center">
        <div className="flex items-center space-x-4">
          <Link to="/" className="text-xl font-bold">Storia-LITE Documentation</Link>
          <Link to="/search" className="text-sm">Code Search</Link>
        </div>
        <div className="flex items-center space-x-4">
          {loading && <div>Loading versions...</div>}
          {error && <div className="text-red-500">{error}</div>}
          {gitInfo && (
            <>
              <select className="bg-gray-700 text-white p-2 rounded" onChange={handleVersionChange}>
                <option value="HEAD">Latest</option>
                {gitInfo.Tags.map((tag) => (
                  <option key={tag} value={tag}>
                    {tag}
                  </option>
                ))}
              </select>
              <select className="bg-gray-700 text-white p-2 rounded" onChange={handleVersionChange}>
                <option value="HEAD">Latest</option>
                {gitInfo.Commits.map((commit) => (
                  <option key={commit.Sha} value={commit.Sha}>
                    {commit.Sha.substring(0, 7)} - {commit.Message}
                  </option>
                ))}
              </select>
            </>
          )}
        </div>
      </header>
      <main className="flex-1 p-4">
        <Outlet />
      </main>
    </div>
  );
}
