import { useState, useEffect } from "react";
import axios from "axios";
import { decode } from "@msgpack/msgpack";

export interface CommitInfo {
  Sha: string;
  Message: string;
}

export interface GitInfo {
  Tags: string[];
  Commits: CommitInfo[];
}

export function useGitInfo() {
  const [gitInfo, setGitInfo] = useState<GitInfo | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchGitInfo() {
      try {
        const response = await axios.get<ArrayBuffer>("/git-versions.mpack", {
          responseType: "arraybuffer",
        });
        const decoded = decode(response.data) as GitInfo;
        setGitInfo(decoded);
      } catch (err) {
        setError("Failed to load Git information.");
      } finally {
        setLoading(false);
      }
    }

    fetchGitInfo();
  }, []);

  return { gitInfo, loading, error };
}
