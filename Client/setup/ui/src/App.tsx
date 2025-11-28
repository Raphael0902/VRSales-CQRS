import React, { useState, useEffect } from 'react';
import SplashScreen from './components/SplashScreen';
import MainSelectionScreen from './components/MainSelectionScreen';
import DockerConfigScreen from './components/DockerConfigScreen';
import BuildModeScreen from './components/BuildModeScreen';
import './App.css';

export type Screen = 'splash' | 'main' | 'dockerConfig' | 'buildMode';

function App() {
    const [currentScreen, setCurrentScreen] = useState<Screen>('splash');

    useEffect(() => {
        if (currentScreen === 'splash') {
            const timer = setTimeout(() => {
                setCurrentScreen('main');
            }, 3000); // Show splash for 3 seconds
            return () => clearTimeout(timer);
        }
    }, [currentScreen]);

    const navigateTo = (screen: Screen) => {
        setCurrentScreen(screen);
    };

    const renderScreen = () => {
        switch (currentScreen) {
            case 'splash':
                return <SplashScreen />;
            case 'main':
                return <MainSelectionScreen onNavigate={navigateTo} />;
            case 'buildMode':
                return <BuildModeScreen onNavigate={navigateTo} />;
            case 'dockerConfig':
                return <DockerConfigScreen onNavigate={navigateTo} />;
            default:
                return <MainSelectionScreen onNavigate={navigateTo} />;
        }
    };

    return (
        <div className="app-container">
            {renderScreen()}
        </div>
    );
}

export default App;
