import { Handle, Position } from 'reactflow';

export default function ApiRequestNode({ data }: { data: { label: string } }) {
  return (
    <div className="bg-green-200 border border-green-400 rounded-md p-2">
      <Handle type="target" position={Position.Top} />
      <div className="flex items-center">
        <svg className="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M13 10V3L4 14h7v7l9-11h-7z" /></svg>
        <span className="text-sm text-gray-800">{data.label}</span>
      </div>
      <Handle type="source" position={Position.Bottom} />
    </div>
  );
}
