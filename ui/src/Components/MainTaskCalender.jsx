import React, { useState, useEffect } from 'react';
import FullCalendar from '@fullcalendar/react';
import dayGridPlugin from '@fullcalendar/daygrid';
import timeGridPlugin from '@fullcalendar/timegrid';
import interactionPlugin from '@fullcalendar/interaction';
import { useNavigate } from 'react-router-dom';

const Calendar = () => {
    const [events, setEvents] = useState([]);
    const [selectedTask, setSelectedTask] = useState(null);
    const [showPopup, setShowPopup] = useState(false);
    const [editMode, setEditMode] = useState(false);
    const [editFields, setEditFields] = useState({});
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();
    const API_BASE_URL = import.meta.env.VITE_API_URL !== undefined ? import.meta.env.VITE_API_URL : "";

    useEffect(() => {
        const fetchTasks = async () => {
            try {
                const response = await fetch(`${API_BASE_URL}/api/Task/GetList`);
                const data = await response.json();
                if (data.isSuccess && Array.isArray(data.data)) {
                    const mappedEvents = data.data.map(task => {
                        const now = new Date();
                        const taskDate = new Date(task.dateTime);
                        let backgroundColor = '#1976d2'; // پیش‌فرض: آبی
                        if (task.isDone) {
                            backgroundColor = '#43a047'; // سبز
                        } else if (taskDate < now) {
                            backgroundColor = '#e53935'; // قرمز
                        }
                        return {
                            id: task.id,
                            title: task.subject,
                            date: task.dateTime.split('T')[0],
                            description: task.description,
                            isDone: task.isDone,
                            duration: task.duration,
                            fullTask: task,
                            backgroundColor,
                            textColor: '#fff'
                        };
                    });
                    setEvents(mappedEvents);
                }
            } catch (error) {
                console.error('Error fetching tasks:', error);
            }
        };
        fetchTasks();
    }, []);

    const handleDateClick = (info) => {
        navigate(`/create-task?date=${info.dateStr}`);
    };

    const handleEventClick = (info) => {
        setSelectedTask(info.event.extendedProps.fullTask);
        setEditFields({
            subject: info.event.extendedProps.fullTask.subject,
            description: info.event.extendedProps.fullTask.description,
            dateTime: info.event.extendedProps.fullTask.dateTime?.slice(0, 16), // yyyy-MM-ddTHH:mm
            duration: info.event.extendedProps.fullTask.duration ?? '',
            isDone: info.event.extendedProps.fullTask.isDone
        });
        setEditMode(false);
        setShowPopup(true);
    };

    const handleClosePopup = () => {
        setShowPopup(false);
        setSelectedTask(null);
        setEditMode(false);
    };

    const handleDelete = async () => {
        if (!selectedTask?.id) return;
        if (!window.confirm('آیا از حذف این تسک مطمئن هستید؟')) return;
        try {
            const res = await fetch(`${API_BASE_URL}/api/Task/Delete/${selectedTask.id}`, {
                method: 'DELETE'
            });
            if (res.ok) {
                setEvents(events.filter(e => e.id !== selectedTask.id));
                handleClosePopup();
            } else {
                alert('خطا در حذف تسک');
            }
        } catch {
            alert('خطا در حذف تسک');
        }
    };

    const handleEdit = () => {
        setEditMode(true);
    };

    const handleFieldChange = (e) => {
        const { name, type, value, checked } = e.target;
        setEditFields({
            ...editFields,
            [name]: type === "checkbox" ? checked : value
        });
    };

    const handleSaveEdit = async () => {
        if (!selectedTask?.id) return;
        setLoading(true);
        try {
            const payload = {
                id: selectedTask.id,
                subject: editFields.subject,
                description: editFields.description,
                dateTime: new Date(editFields.dateTime).toISOString(),
                duration: editFields.duration ? parseInt(editFields.duration) : null,
                isDone: editFields.isDone
            };
            const res = await fetch(`${API_BASE_URL}/api/Task/Update`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            const data = await res.json();
            if (res.ok && data.isSuccess) {
                setEvents(events.map(e =>
                    e.id === selectedTask.id
                        ? {
                            ...e,
                            title: payload.subject,
                            description: payload.description,
                            date: payload.dateTime.split('T')[0],
                            isDone: payload.isDone,
                            duration: payload.duration,
                            fullTask: {
                                ...e.fullTask,
                                ...payload,
                                dateTime: payload.dateTime
                            }
                        }
                        : e
                ));
                setSelectedTask({
                    ...selectedTask,
                    ...payload,
                    dateTime: payload.dateTime
                });
                setEditMode(false);
                alert('تسک با موفقیت ویرایش شد.');
            } else {
                alert(data?.message || 'خطا در ویرایش تسک');
            }
        } catch {
            alert('خطا در ویرایش تسک');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="p-4">
            <h1>تقویم برنامه‌ها</h1>
            <button
                style={{ marginBottom: '16px', padding: '8px 16px', fontSize: '16px' }}
                onClick={() => navigate('/create-task')}
            >
                ایجاد تسک جدید
            </button>
            <FullCalendar
                plugins={[dayGridPlugin, timeGridPlugin, interactionPlugin]}
                initialView="dayGridMonth"
                events={events}
                dateClick={handleDateClick}
                eventClick={handleEventClick}
                locale="fa"
                headerToolbar={{
                    start: 'today prev,next',
                    center: 'title',
                    end: 'dayGridMonth,timeGridWeek,timeGridDay'
                }}
                height="80vh"
            />
            {showPopup && selectedTask && (
                <div style={{
                    position: 'fixed',
                    top: 0, left: 0, right: 0, bottom: 0,
                    background: 'rgba(0,0,0,0.3)',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    zIndex: 1000
                }}>
                    <div style={{
                        background: '#fff',
                        padding: 24,
                        borderRadius: 8,
                        minWidth: 300,
                        maxWidth: 400
                    }}>
                        {editMode ? (
                            <form
                                onSubmit={e => { e.preventDefault(); handleSaveEdit(); }}
                                style={{ display: 'flex', flexDirection: 'column', gap: 12 }}
                            >
                                <input
                                    name="subject"
                                    value={editFields.subject}
                                    onChange={handleFieldChange}
                                    required
                                    placeholder="عنوان"
                                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                                />
                                <input
                                    name="description"
                                    value={editFields.description}
                                    onChange={handleFieldChange}
                                    required
                                    placeholder="توضیحات"
                                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                                />
                                <input
                                    name="dateTime"
                                    type="datetime-local"
                                    value={editFields.dateTime}
                                    onChange={handleFieldChange}
                                    required
                                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                                />
                                <input
                                    name="duration"
                                    type="number"
                                    value={editFields.duration}
                                    onChange={handleFieldChange}
                                    placeholder="مدت زمان (دقیقه)"
                                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                                />
                                <label style={{ display: "flex", alignItems: "center", gap: 8 }}>
                                    <input
                                        name="isDone"
                                        type="checkbox"
                                        checked={editFields.isDone}
                                        onChange={handleFieldChange}
                                    />
                                    انجام شده؟
                                </label>
                                <div style={{ display: 'flex', gap: 8, marginTop: 8 }}>
                                    <button type="submit" disabled={loading} style={{ background: "#1976d2", color: "#fff", border: "none", borderRadius: 4, padding: "8px 16px" }}>
                                        {loading ? "در حال ذخیره..." : "ذخیره ویرایش"}
                                    </button>
                                    <button type="button" onClick={() => setEditMode(false)} style={{ borderRadius: 4, padding: "8px 16px" }}>
                                        انصراف
                                    </button>
                                </div>
                            </form>
                        ) : (
                            <>
                                <h2>{selectedTask.subject}</h2>
                                <p><b>توضیحات:</b> {selectedTask.description}</p>
                                <p><b>تاریخ:</b> {selectedTask.dateTime}</p>
                                <p><b>مدت زمان:</b> {selectedTask.duration ?? '-'} دقیقه</p>
                                <p>
                                    <b>وضعیت:</b>
                                    {selectedTask.isDone
                                        ? 'انجام شده'
                                        : (new Date(selectedTask.dateTime) < new Date()
                                            ? 'فراموش شده'
                                            : 'در انتظار')}
                                </p>
                                <div style={{ marginTop: 16, display: 'flex', gap: 8 }}>
                                    <button onClick={handleEdit}>ویرایش</button>
                                    <button onClick={handleDelete} style={{ color: 'red' }}>حذف</button>
                                    <button onClick={handleClosePopup}>بستن</button>
                                </div>
                            </>
                        )}
                    </div>
                </div>
            )}
        </div>
    );
};

export default Calendar;
