import React from 'react';
import '../App.css';

interface CardProps {
    title: string;
    description: string;
    onClick: () => void;
}

const Card: React.FC<CardProps> = ({ title, description, onClick }) => {
    return (
        <div className="card" onClick={onClick}>
            <h3>{title}</h3>
            <p>{description}</p>
        </div>
    );
};

export default Card;
