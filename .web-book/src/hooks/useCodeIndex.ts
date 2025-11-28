import { useState, useEffect } from "react";
import axios from "axios";
import { decode } from "@msgpack/msgpack";

export interface MethodInfo {
  Name: string;
  Summary: string;
  FilePath: string;
  LineNumber: number;
}

export function useCodeIndex(version: string = "HEAD") {
  const [codeIndex, setCodeIndex] = useState<MethodInfo[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchCodeIndex() {
      setLoading(true);
      setError(null);
      try {
        const url = version === "HEAD" ? "/code-index.mpack" : `/versions/${version}/code-index.mpack`;
        const response = await axios.get<ArrayBuffer>(url, {
          responseType: "arraybuffer",
        });
        const decoded = decode(response.data) as MethodInfo[];
        setCodeIndex(decoded);
      } catch (err) {
        setError(`Failed to load code index for version ${version}.`);
      } finally {
        setLoading(false);
      }
    }

    fetchCodeIndex();
  }, [version]);

  return { codeIndex, loading, error };
}
