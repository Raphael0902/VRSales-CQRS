import Header from './components/Header';
import Sidebar from './components/Sidebar';
import Canvas from './components/Canvas';
import './App.css';

function App() {
  return (
    <div className="flex flex-col h-screen bg-gray-900 text-white">
      <Header />
      <div className="flex flex-1 overflow-hidden">
        <Sidebar />
        <Canvas />
      </div>
    </div>
  );
}

export default App;
