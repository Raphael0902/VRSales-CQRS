export default function Header() {
  return (
    <header className="bg-gray-800 p-4 border-b border-gray-700 flex items-center justify-between">
      <div className="flex items-center">
        <h1 className="text-xl font-bold">Belligerent Potato</h1>
      </div>
      <div className="flex items-center space-x-4">
        <button className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded">
          Save
        </button>
      </div>
    </header>
  );
}
