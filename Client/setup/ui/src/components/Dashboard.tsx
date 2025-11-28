import React from 'react';
import Sidebar from './Sidebar';
import Header from './Header';
import Content from './Content';
import '../App.css';
import { Screen } from '../App';

interface DashboardProps {
    onNavigate: (screen: Screen) => void;
}

const Dashboard: React.FC<DashboardProps> = ({ onNavigate }) => {
    return (
        <div className="dashboard">
            <Sidebar />
            <div className="main-content">
                <Header />
                <Content onNavigate={onNavigate} />
            </div>
        </div>
    );
};

export default Dashboard;
