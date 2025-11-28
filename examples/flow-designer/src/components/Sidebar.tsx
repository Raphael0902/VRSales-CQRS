export default function Sidebar() {
  return (
    <aside className="w-64 bg-gray-800 p-4 border-r border-gray-700">
      <nav>
        <ul>
          <li className="mb-4">
            <a href="#" className="text-white font-bold">Flows</a>
          </li>
          <li className="mb-4">
            <a href="#" className="text-gray-400 hover:text-white">Agents</a>
          </li>
          <li className="mb-4">
            <a href="#" className="text-gray-400 hover:text-white">Prompts</a>
          </li>
          <li className="mb-4">
            <a href="#" className="text-gray-400 hover:text-white">Tools</a>
          </li>
        </ul>
      </nav>
    </aside>
  );
}
