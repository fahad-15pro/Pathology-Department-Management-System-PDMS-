INTRODUCTION: 
In our Pathology Department Management System (PDMS) we have a C# Windows Forms desktop application which we developed using the.NET Windows platform that also has SQL Server database integration. We designed this system to turn the traditional manual processes of a pathology department into a faster, more organized, and more reliable digital workflow. In many pathology departments tasks such as patient registration, doctor appointment management, medical report preparation, test results entry, payment tracking, and report approval are done manually or through separate records. This may lead to issues like data duplication, delayed report delivery, wrong payment records, difficulty in tracking patient history, and poor communication between patients, doctors, and staff. PDMS which is a structured database connected system, fixes these issues by storing and managing all important info.
The project we have developed is a proper WinForms based graphical user interface (GUI) which is initiated from Program.cs and which in turn opens the LoginForm. Upon a successful login the system determines the user’s role and in turn presents the Admin, Doctor or Patient dashboard. The Admin has the ability to manage users, roles, departments, test groups, appointments, reports and payments. The Doctor is able to see his set of patients, manage appointments, add diagnosis and notes, create medical reports, input test results and to also look at patient history. The Patient is able to sign up, in and out, update personal info, book an appointment, view reports, make payments, and look at health history. Also we made use of a Centralized DataAccess class and DataAccess.Fetures.cs for the database interaction, input validation and also separate WinForms controls such as AppointmentsControl, ReportsControl, PaymentsControl, ProfileControl, UsersControl which we put in to make the system easy to use and manage. As a whole PDMS is a real world health care management system we have put together using Object Oriented Programming (OOP), WinForms GUI, SQL Server and a database driven role based access. 
NB: Here we use .NET Framework 8.0 with WinForms  and The database application used as SQL Server Management 22.

Feature's List:

User 1: Admin
• Login to system
• Manage users (Doctors, Patients)
• Manage roles
• Manage departments
• Manage test categories and tests
• View all appointments
• Monitor reports and results
• Approve or reject reports
• Manage payments
• Generate system-wide reports

User 2: Doctor
• Login and profile management
• View assigned patients
• Manage appointments
• Add diagnosis and comments
• Create medical reports
• Add test results (Report Details)
• View patient history
• Track test reports

User 3: Patient
• Register and login
• Book appointments with doctors
• View appointment status
• View test reports and results
• View diagnosis and comments
• Make payments for tests
• Update personal details
• Track medical history

ER Diagram Details: 
In this ER diagram, the Users entity is connected with the Roles entity to identify whether a user is an Admin, Doctor, or Patient. The Doctors entity is connected with Departments, while the Patients and Doctors entities are connected through Appointments. After an appointment, medical information is stored in the Reports entity, and detailed test results are stored in Report Details, which are connected with the Tests entity. The Tests entity is also connected with Test Categories to organize different pathology tests. Finally, the Payments entity is connected with reports to manage payment information for tests and services. This ER diagram helps to clearly show the relationship between all major parts of the PDMS database and supports proper data flow in the system.<img width="904" height="636" alt="WhatsApp Image 2026-05-20 at 10 46 19 PM" src="https://github.com/user-attachments/assets/b747561c-177a-41f7-90ef-924ad96d3e3b" />
