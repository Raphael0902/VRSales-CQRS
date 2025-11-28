import ReactFlow, { MiniMap, Controls, type Node, type Edge } from 'reactflow';
import 'reactflow/dist/style.css';

import ApiRequestNode from './nodes/ApiRequestNode';
import TestLlmNode from './nodes/TestLlmNode';

const nodeTypes = {
  apiRequest: ApiRequestNode,
  testLlm: TestLlmNode,
};

const initialNodes: Node[] = [
  {
    id: '1',
    type: 'apiRequest',
    position: { x: 250, y: 5 },
    data: { label: 'API Request' }
  },
  {
    id: '2',
    type: 'testLlm',
    position: { x: 250, y: 125 },
    data: { label: 'Test LLM' }
  },
];

const initialEdges: Edge[] = [{ id: 'e1-2', source: '1', target: '2' }];

export default function Canvas() {
  return (
    <main className="flex-1 w-full h-full bg-gray-900" style={{ backgroundImage: 'radial-gradient(#4a4a4a 1px, transparent 0)', backgroundSize: '20px 20px' }}>
      <ReactFlow
        nodes={initialNodes}
        edges={initialEdges}
        nodeTypes={nodeTypes}
      >
        <Controls />
        <MiniMap />
        {/* The default Background is not as customizable as the image, so I've used a simple radial gradient on the parent container. */}
      </ReactFlow>
    </main>
  );
}
