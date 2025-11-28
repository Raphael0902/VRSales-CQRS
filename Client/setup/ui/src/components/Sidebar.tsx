import React from 'react';
import '../App.css';

const Sidebar: React.FC = () => {
    return (
        <div className="sidebar">
            <div className="sidebar-header">
                <h2>Storia Setup</h2>
            </div>
            <ul className="sidebar-nav">
                <li className="active"><a href="#">Home</a></li>
            </ul>
        </div>
    );
};

export default Sidebar;
