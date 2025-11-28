# Storia API - Flow Designer Example

This directory contains a front-end example demonstrating how to build a modern, node-based flow designer application that could consume the Storia API's workflow endpoints.

This example is built with [React](https://reactjs.org/), [TypeScript](https://www.typescriptlang.org/), and [Vite](https://vitejs.dev/). The node-based UI is powered by [React Flow](https://reactflow.dev/), and styling is handled with [Tailwind CSS](https://tailwindcss.com/).

## Purpose

The goal of this example is to provide a real-world demonstration of a potential front-end for the Storia API. It showcases:
- A modern, intuitive UI for creating and managing workflows.
- Custom nodes that can represent different API functions (e.g., API Requests, LLM tests).
- A clean, component-based architecture.

This is **not** an official front-end for Storia, but a practical example for testing and demonstration.

## Getting Started

### Prerequisites

- [Node.js](https://nodejs.org/en/) (v20.x or higher recommended)
- [npm](https://www.npmjs.com/)

### Installation & Running

1.  **Navigate to the project directory:**
    ```bash
    cd examples/flow-designer
    ```

2.  **Install dependencies:**
    ```bash
    npm install
    ```

3.  **Run the development server:**
    ```bash
    npm run dev
    ```

The application will be available at `http://localhost:5173` (or the next available port).
