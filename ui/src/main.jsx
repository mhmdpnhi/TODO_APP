import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Calendar from './components/MainTaskCalender.jsx';
import CreateTask from './Components/CreateTask.jsx';
import '@fullcalendar/daygrid/index.cjs';
import '@fullcalendar/timegrid/index.cjs';


createRoot(document.getElementById('root')).render(
    <StrictMode>
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<Calendar />} />
                <Route path="/create-task" element={<CreateTask />} />
            </Routes>
        </BrowserRouter>
    </StrictMode>,
)
