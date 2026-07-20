import React, { useState } from "react";
import axios from "axios";
import { useLocation, useNavigate } from "react-router-dom";

function getQueryParam(search, key) {
    return new URLSearchParams(search).get(key);
}

export default function CreateTask() {
    const location = useLocation();
    const navigate = useNavigate();
    const initialDate = getQueryParam(location.search, "date") || "";

    const [form, setForm] = useState({
        subject: "",
        description: "",
        dateTime: initialDate ? `${initialDate}T12:00` : "",
        duration: "",
        isDone: false,
    });

    const [loading, setLoading] = useState(false);

    const handleChange = (e) => {
        const { name, type, checked, value } = e.target;
        setForm({
            ...form,
            [name]: type === "checkbox" ? checked : value
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        try {
            const formattedDateTime = new Date(form.dateTime).toISOString();
            const payload = {
                subject: form.subject,
                description: form.description,
                dateTime: formattedDateTime,
                duration: form.duration ? parseInt(form.duration) : null,
                isDone: form.isDone,
            };
            const API_BASE_URL = import.meta.env.VITE_API_URL !== undefined ? import.meta.env.VITE_API_URL : "";
            const res = await axios.post(`${API_BASE_URL}/api/Task/Create`, payload);
            if (res.data && res.data.isSuccess) {
                navigate("/");
            } else {
                alert(res.data?.message || "خطا در ایجاد تسک");
            }
        } catch (err) {
            alert(err?.response?.data?.message || "خطا در ایجاد تسک");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div style={{
            maxWidth: 400,
            margin: "40px auto",
            padding: 24,
            background: "#fff",
            borderRadius: 8,
            boxShadow: "0 2px 8px rgba(0,0,0,0.08)"
        }}>
            <h2 style={{ textAlign: "center", marginBottom: 24 }}>ایجاد تسک جدید</h2>
            <form onSubmit={handleSubmit} style={{ display: "flex", flexDirection: "column", gap: 16 }}>
                <input
                    name="subject"
                    placeholder="عنوان"
                    value={form.subject}
                    onChange={handleChange}
                    required
                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                />
                <input
                    name="description"
                    placeholder="توضیحات"
                    value={form.description}
                    onChange={handleChange}
                    required
                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                />
                <input
                    name="dateTime"
                    type="datetime-local"
                    value={form.dateTime}
                    onChange={handleChange}
                    required
                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                />
                <input
                    name="duration"
                    type="number"
                    placeholder="مدت زمان (دقیقه)"
                    value={form.duration}
                    onChange={handleChange}
                    style={{ padding: 8, borderRadius: 4, border: "1px solid #ccc" }}
                />
                <label style={{ display: "flex", alignItems: "center", gap: 8 }}>
                    <input
                        name="isDone"
                        type="checkbox"
                        checked={form.isDone}
                        onChange={handleChange}
                    />
                    انجام شده؟
                </label>
                <button
                    type="submit"
                    disabled={loading}
                    style={{
                        padding: "10px 0",
                        borderRadius: 4,
                        border: "none",
                        background: "#1976d2",
                        color: "#fff",
                        fontWeight: "bold",
                        fontSize: 16,
                        cursor: loading ? "not-allowed" : "pointer"
                    }}
                >
                    {loading ? "در حال ارسال..." : "ایجاد تسک"}
                </button>
            </form>
        </div>
    );
}
