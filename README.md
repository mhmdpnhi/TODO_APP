# 📝 TODO App (برنامه ساده مدیریت تسک‌ها)

[![Live Demo](https://img.shields.io/badge/Live_Demo-Railway-0B0D0E?style=flat-square&logo=railway)](https://todoapp-production-0916.up.railway.app/)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)
![React](https://img.shields.io/badge/React-19.0-61DAFB?style=flat-square&logo=react)
![SQLite](https://img.shields.io/badge/SQLite-3.0-003B57?style=flat-square&logo=sqlite)

یک پروژه ساده و مینیمال برای مدیریت کارهای روزانه که با هدف تمرین و نمونه‌کار با استفاده از **.NET 9** و **React 19** پیاده‌سازی شده است.

🌐 **لینک مشاهده نسخه آنلاین:**  
👉 **[https://todoapp-production-0916.up.railway.app/](https://todoapp-production-0916.up.railway.app/)**

---

> ⚠️ **توضیح:** این یک پروژه ساده در دست توسعه است و قرار است به مرور امکانات بیشتری به آن اضافه شود.

---

## 📌 امکانات فعلی

- 📅 مشاهده تسک‌ها روی تقویم (`FullCalendar`)
- ➕ ایجاد تسک جدید با عنوان، توضیحات، تاریخ و مدت زمان
- ✏️ ثبت وضعیت انجام شده / در انتظار / فراموش شده
- 🗑 امکان ویرایش و حذف تسک‌ها

---

## 🛠 تکنولوژی‌های استفاده‌شده

- **بک‌اند:** ASP.NET Core 9.0 (معماری پیاز / Onion Architecture)
- **دیتابیس:** SQLite
- **فرانت‌اند:** React 19 + Vite
- **دپلی:** Docker (اجرای تک‌کانتینری) روی Railway

---

## 🔮 برنامه‌های آینده

- [ ] افزودن سیستم ثبت‌نام و ورود کاربران (Login/Register)
- [ ] دسته‌بندی و برچسب‌گذاری کارهای روزانه
- [ ] بهبود رابط کاربری (UI/UX)

---

## 🚀 اجرای محلی

```bash
# اجرای بک‌اند
dotnet run --project EndPoint_API

# اجرای فرانت‌اند
cd ui
npm install
npm run dev
```