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
In this ER diagram, the Users entity is connected with the Roles entity to identify whether a user is an Admin, Doctor, or Patient. The Doctors entity is connected with Departments, while the Patients and Doctors entities are connected through Appointments. After an appointment, medical information is stored in the Reports entity, and detailed test results are stored in Report Details, which are connected with the Tests entity. The Tests entity is also connected with Test Categories to organize different pathology tests. Finally, the Payments entity is connected with reports to manage payment information for tests and services. This ER diagram helps to clearly show the relationship between all major parts of the PDMS database and supports proper data flow in the system.

Use Case Diagram: 
The Use Case Diagram describes the interaction between the users and the PDMS system. It shows the main actors of the system and the functions they can perform. In this system, there are three actors: Admin, Doctor, and Patient. Each actor has different access based on their role.
The Admin has the highest level of access in the system. Admin can log in, manage users, manage roles, manage departments, manage test categories and tests, view all appointments, monitor reports and results, approve or reject reports, manage payments. These use cases show that the Admin controls the main administrative and monitoring activities of the system.
The Doctor can log in and manage profile information, view assigned patients, manage appointments, add diagnosis and comments, create medical reports, add test results, view patient history, and track test reports. These use cases show the doctor’s responsibility in patient treatment, report preparation, and medical record management.
The Patient can register and log in, book appointments with doctors, view appointment status, view test reports and results, view diagnosis and comments, make payments for tests, update personal details, and track medical history. These use cases show how patients interact with the system to receive medical services and access their health information.
Overall, the Use Case Diagram clearly represents the role-based access of PDMS. It helps to understand which user is responsible for which function and how each user communicates with the system.

<img width="904" height="636" alt="WhatsApp Image 2026-05-20 at 10 46 19 PM" src="https://github.com/user-attachments/assets/6b8d076f-cf85-43f5-ad76-98b0bb70c426" />

Activity Diagram:
The Activity Diagram represents the step-by-step workflow of the PDMS system. It shows how activities move from one user to another and how the system responds to different actions. The diagram uses swimlanes for Patient, System, Doctor, and Admin, which makes the workflow easier to understand.
The process starts when a Patient registers or logs in to the system. After login, the patient can update personal details and book an appointment with a doctor. The System then validates the patient information and checks whether an appointment slot is available. If the slot is available, the system confirms the appointment and updates the appointment status. If the slot is not available, the patient needs to select another appointment time.
After the appointment is confirmed, the Doctor logs in, views assigned patients, manages appointments, and checks patient history. The doctor then adds diagnosis and comments, creates the medical report, and enters test results. After the report is created, the Admin monitors the report and decides whether to approve or reject it. If the report is approved, the system stores the report and notifies the patient. If the report is rejected, it goes back for correction.
After the report is approved, the Patient can view the test reports and results, view diagnosis and comments, and make payment for the tests. The System records the payment . The Admin can also manage payments. Finally, all user activities are merged into a single logout and end point. This Activity Diagram shows the complete flow of PDMS from patient registration to appointment, report creation, approval, payment, and final logout.

<img width="904" height="764" alt="WhatsApp Image 2026-05-20 at 10 51 07 PM" src="https://github.com/user-attachments/assets/fead2d6f-d2c0-4c4d-a4ae-2fe1347d303d" />


Actual README:

Pathology Department Management System (PDMS)
A Windows Forms + SQL Server Management project.
The project targets `.NET 8`Framework.
How to run
Open `PDMS.sln` in Visual Studio.
Use LocalDB/SQL Server with this connection: `Server=(localdb)\MSSQLLocalDB;Database=PDMS_DB;Trusted_Connection=True;TrustServerCertificate=True;`.
Start the app.
The app prepares the database automatically.
Login with a demo account, or register a new patient/doctor account.
If you want to create the database manually, run `PDMS.WinForms\Database\PDMS_DB.sql` in SQL Server Management Studio 22.

Server name: (localdb)\MSSQLLocalDB
Authentication: Windows Authentication

Demo accounts

Admin:   admin@pdms.local   / admin123
Doctor:  doctor@pdms.local  / doctor123
Patient: patient@pdms.local / patient123

Role rules
Admin: full access to users, tests, appointments, reports, payments and profile.
Doctor: only own appointments, own reports and own profile.
Patient: only own appointments, own reports, own payments and own profile.
Verification screen is compiled in the project, but it is not exposed in the main navigation.
Features covered
Public login screen: login plus one create-account section for patient or doctor.
Validation: required fields, email format, password length, phone format, positive money, duplicate appointment prevention.
Admin user management: search, add, update, deactivate and delete doctor/patient accounts.
Dashboard: every user can see profile details and role-specific summary.
Doctor dashboard: profile, patients checked, reports written and earning income.
Patient dashboard: profile, appointment accepted/rejected status, reports and payment summary.
Mean/summary display: dashboard includes average payment and average report-test statistics for the course outcome demonstration.
Simple demonstration flow
Admin login -> check dashboard -> add/see users -> add/see tests -> manage appointments
Patient login -> book appointment -> see report -> make payment
Doctor login -> see appointment -> create report -> add test result
Main files
PDMS.sln
PDMS.WinForms\LoginForm.cs
PDMS.WinForms\LoginForm.Designer.cs
PDMS.WinForms\DataAccess.cs
PDMS.WinForms\DataAccess.Features.cs
PDMS.WinForms\Database\PDMS_DB.sql

File management
`LoginForm` handles sign in and account creation.
`DashboardControl` shows profile details and role-based summary cards.
`AppointmentsControl`, `ReportsControl`, `PaymentsControl` and `ProfileControl` hold the main working screens.
`UsersControl` stay admin-only.
`PDMS_DB.sql` is the database script for SSMS 22.
Editing the UI in Visual Studio
Right-click these files in Solution Explorer and choose View Designer:
LoginForm.cs
PatientRegistrationForm.cs
DoctorRegistrationForm.cs
RegistrationForm.cs
DashboardControl.cs
UsersControl.cs
AppointmentsControl.cs
ReportsControl.cs
PaymentsControl.cs
PatientHistoryControl.cs
ProfileControl.cs
VerificationControl.cs


UI Details:

<img width="337" height="802" alt="Screenshot 2026-05-20 225718" src="https://github.com/user-attachments/assets/72dd3e7f-6252-4775-aa25-fa531e1f4ee1" />
<img width="1919" height="1015" alt="Screenshot 2026-05-20 225700" src="https://github.com/user-attachments/assets/3ffdcbc0-12cd-4845-adba-aee3e90adae4" />
<img width="1919" height="1009" alt="Screenshot 2026-05-20 225649" src="https://github.com/user-attachments/assets/d7e022b5-6aae-47ed-bf29-c9c531b53505" />
<img width="1916" height="1005" alt="Screenshot 2026-05-20 225641" src="https://github.com/user-attachments/assets/c147b4ea-db4e-47b1-aa86-e04da390c9e7" />
<img width="1917" height="1013" alt="Screenshot 2026-05-20 225633" src="https://github.com/user-attachments/assets/d8960c80-cc4a-4c0b-be67-8fec6dbbb199" />
<img width="1919" height="1006" alt="Screenshot 2026-05-20 225625" src="https://github.com/user-attachments/assets/263387b8-c3d9-4833-8d8a-971997673728" />
<img width="1918" height="1005" alt="Screenshot 2026-05-20 225559" src="https://github.com/user-attachments/assets/f14c59aa-b257-4b14-ae32-7f2c8aa0ec3f" />
<img width="1919" height="1006" alt="Screenshot 2026-05-20 225549" src="https://github.com/user-attachments/assets/2e6c188e-3e7b-4d80-abef-750063738685" />
<img width="1919" height="1008" alt="Screenshot 2026-05-20 225540" src="https://github.com/user-attachments/assets/ee3bc726-2737-412e-bc33-749c3253c170" />
<img width="1917" height="1008" alt="Screenshot 2026-05-20 225533" src="https://github.com/user-attachments/assets/9ae2b7e7-b34a-4fbf-8e0a-53a8cd29740a" />
<img width="1919" height="1007" alt="Screenshot 2026-05-20 225511" src="https://github.com/user-attachments/assets/5efabe91-73c1-44d4-ab94-598a5baeef16" />
<img width="1917" height="1009" alt="Screenshot 2026-05-20 225503" src="https://github.com/user-attachments/assets/a3b2240e-d702-4425-94a3-a30a542e0f72" />
<img width="1919" height="1008" alt="Screenshot 2026-05-20 225455" src="https://github.com/user-attachments/assets/e8c9807b-6cb2-49b8-afbd-509c2317e304" />
<img width="1919" height="1007" alt="Screenshot 2026-05-20 225446" src="https://github.com/user-attachments/assets/8d247a6d-2272-492f-8252-35efd2744a68" />
<img width="1919" height="1009" alt="Screenshot 2026-05-20 225437" src="https://github.com/user-attachments/assets/c3b3e07e-15b6-4182-a758-1fecf3eb79d5" />
<img width="1913" height="1006" alt="Screenshot 2026-05-20 225422" src="https://github.com/user-attachments/assets/c34d5fb7-668b-434c-bdf6-0a24c81b5c5b" />
<img width="1919" height="1002" alt="Screenshot 2026-05-20 225328" src="https://github.com/user-attachments/assets/1773b0dc-011d-4598-9895-235bea6c7bed" />
<img width="528" height="601" alt="Screenshot 2026-05-20 225303" src="https://github.com/user-attachments/assets/7fc33239-a72e-4554-88d8-6c0cdcb6dee1" />
