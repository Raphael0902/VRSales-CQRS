import { Handle, Position } from 'reactflow';

export default function TestLlmNode({ data }: { data: { label: string } }) {
  return (
    <div className="bg-red-200 border border-red-400 rounded-md p-2">
      <Handle type="target" position={Position.Top} />
      <div className="flex items-center">
        <svg className="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 18.657A8 8 0 016.343 7.343m11.314 11.314a8 8 0 01-11.314-11.314m11.314 11.314L6.343 7.343" /></svg>
        <span className="text-sm text-gray-800">{data.label}</span>
      </div>
      <Handle type="source" position={Position.Bottom} />
    </div>
  );
}
