import React from 'react';
import Card from './Card';
import '../App.css';
import { Screen } from '../App';
import { InstallBinaries } from '../../wailsjs/go/main/Application';

interface ContentProps {
    onNavigate: (screen: Screen) => void;
}

const Content: React.FC<ContentProps> = ({ onNavigate }) => {
    const handleInstallBinaries = () => {
        InstallBinaries().then(result => {
            alert(result);
        });
    };

    return (
        <div className="content">
            <div className="card-container">
                <Card
                    title="Build / Generate"
                    description="Build the necessary binaries and generate project files."
                    onClick={() => onNavigate('buildMode')}
                />
                <Card
                    title="Install Binaries"
                    description="Install pre-compiled binaries for your system."
                    onClick={handleInstallBinaries}
                />
            </div>
        </div>
    );
};

export default Content;
