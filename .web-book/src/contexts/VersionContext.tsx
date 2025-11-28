import { createContext, useState, ReactNode } from "react";

interface VersionContextType {
  version: string;
  setVersion: (version: string) => void;
}

export const VersionContext = createContext<VersionContextType>({
  version: "HEAD",
  setVersion: () => {},
});

export function VersionProvider({ children }: { children: ReactNode }) {
  const [version, setVersion] = useState("HEAD");

  return (
    <VersionContext.Provider value={{ version, setVersion }}>
      {children}
    </VersionContext.Provider>
  );
}
