import React from 'react';
import Dashboard from './Dashboard';
import { Screen } from '../App';
import '../App.css';

interface Props {
    onNavigate: (screen: Screen) => void;
}

function MainSelectionScreen({ onNavigate }: Props) {
    return <Dashboard onNavigate={onNavigate} />;
}

export default MainSelectionScreen;