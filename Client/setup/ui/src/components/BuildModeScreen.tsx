import React, { useState } from 'react';
import '../App.css';
import { Screen } from '../App';
import { PackageDockerTar, PackageNativeExecutable } from '../../wailsjs/go/main/Application';

interface Props {
    onNavigate: (screen: Screen) => void;
}

function BuildModeScreen({ onNavigate }: Props) {
    const [isLoading, setIsLoading] = useState(false);

    const handleDockerTar = () => {
        setIsLoading(true);
        PackageDockerTar()
            .then(() => {
                alert('Docker image packaged successfully as storia-api.tar!');
            })
            .catch((err) => {
                alert('Error packaging Docker image: ' + err);
            })
            .finally(() => setIsLoading(false));
    };

    const handleNativeExecutable = () => {
        setIsLoading(true);
        PackageNativeExecutable()
            .then(() => {
                alert('Native executable packaged successfully in the build directory!');
            })
            .catch((err) => {
                alert('Error packaging native executable: ' + err);
            })
            .finally(() => setIsLoading(false));
    };

    return (
        <div id="App" className="build-mode-screen">
            <h1>Build & Package Options</h1>
            <p>Select how you want to build and deploy the StorIA platform:</p>

            <div className="button-container-vertical">
                <button
                    className="btn wide-btn"
                    onClick={handleDockerTar}
                    disabled={isLoading}
                >
                    <div className="btn-title">Package Docker Image (.tar)</div>
                    <div className="btn-desc">Builds the image and saves it as a tarball. Useful for offline transfer.</div>
                </button>

                <button
                    className="btn wide-btn"
                    onClick={() => onNavigate('dockerConfig')}
                    disabled={isLoading}
                >
                    <div className="btn-title">Generate Docker Containers</div>
                    <div className="btn-desc">Creates a docker-compose.yml to run services as containers.</div>
                </button>

                <button
                    className="btn wide-btn"
                    onClick={handleNativeExecutable}
                    disabled={isLoading}
                >
                    <div className="btn-title">Package as Executable</div>
                    <div className="btn-desc">Builds a self-contained binary for this OS. No Docker required.</div>
                </button>
            </div>

            <button className="btn back-btn" onClick={() => onNavigate('main')} disabled={isLoading}>
                Back
            </button>
        </div>
    );
}

export default BuildModeScreen;
