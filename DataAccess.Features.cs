using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PDMS_GR1;

public partial class DataAccess
{
	public int AddUser(string roleName, string name, string email, string password, string phone, int departmentId, string specialization, string qualification, string gender, DateTime dob, string address, string bloodGroup)
	{
		RequireText(roleName, "Role");
		RequireText(name, "Name");
		RequireEmail(email);
		RequirePassword(password);
		if (!string.IsNullOrWhiteSpace(phone))
		{
			RequirePhone(phone);
		}
		using SqlConnection sqlConnection = CreateConnection();
		sqlConnection.Open();
		using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (EmailExists(sqlConnection, sqlTransaction, email))
			{
				throw new InvalidOperationException("This email is already registered.");
			}
			int roleId = GetRoleId(sqlConnection, sqlTransaction, roleName);
			int num = ExecuteScalarInt(sqlConnection, sqlTransaction, "INSERT INTO dbo.Users(RoleID, Name, Email, [Password], Phone)\nOUTPUT INSERTED.UserID\nVALUES (@RoleID, @Name, @Email, @Password, @Phone);", Param("@RoleID", roleId), Param("@Name", name.Trim()), Param("@Email", email.Trim()), Param("@Password", password.Trim()), Param("@Phone", EmptyToNull(phone)));
			if (roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
			{
				ExecuteInTransaction(sqlConnection, sqlTransaction, "INSERT INTO dbo.Admins(UserID, Name, Phone) VALUES (@UserID, @Name, @Phone);", Param("@UserID", num), Param("@Name", name.Trim()), Param("@Phone", EmptyToNull(phone)));
			}
			else if (roleName.Equals("Doctor", StringComparison.OrdinalIgnoreCase))
			{
				if (departmentId <= 0)
				{
					throw new InvalidOperationException("Department is required for doctor accounts.");
				}
				RequireText(specialization, "Specialization");
				ExecuteInTransaction(sqlConnection, sqlTransaction, "INSERT INTO dbo.Doctors(UserID, DepartmentID, Specialization, Qualification, Phone)\nVALUES (@UserID, @DepartmentID, @Specialization, @Qualification, @Phone);", Param("@UserID", num), Param("@DepartmentID", departmentId), Param("@Specialization", specialization.Trim()), Param("@Qualification", EmptyToNull(qualification)), Param("@Phone", EmptyToNull(phone)));
			}
			else if (roleName.Equals("Patient", StringComparison.OrdinalIgnoreCase))
			{
				int num2 = ExecuteScalarInt(sqlConnection, sqlTransaction, "INSERT INTO dbo.Patients(UserID, Gender, DOB, Address, BloodGroup)\nOUTPUT INSERTED.PatientID\nVALUES (@UserID, @Gender, @DOB, @Address, @BloodGroup);", Param("@UserID", num), Param("@Gender", EmptyToNull(gender)), Param("@DOB", dob.Date), Param("@Address", EmptyToNull(address)), Param("@BloodGroup", EmptyToNull(bloodGroup)));
				if (!string.IsNullOrWhiteSpace(phone))
				{
					ExecuteInTransaction(sqlConnection, sqlTransaction, "INSERT INTO dbo.PatientPhones(PatientID, PhoneNo) VALUES (@PatientID, @PhoneNo);", Param("@PatientID", num2), Param("@PhoneNo", phone.Trim()));
				}
			}
			sqlTransaction.Commit();
			return num;
		}
		catch
		{
			sqlTransaction.Rollback();
			throw;
		}
	}

	public void UpdateUserBasic(int userId, string name, string email, string phone, bool isActive)
	{
		RequireText(name, "Name");
		RequireEmail(email);
		if (!string.IsNullOrWhiteSpace(phone))
		{
			RequirePhone(phone);
		}
		Execute("UPDATE dbo.Users\nSET Name = @Name, Email = @Email, Phone = @Phone, IsActive = @IsActive\nWHERE UserID = @UserID;", Param("@UserID", userId), Param("@Name", name.Trim()), Param("@Email", email.Trim()), Param("@Phone", EmptyToNull(phone)), Param("@IsActive", isActive));
	}

	public void UpdateUserActive(int userId, bool isActive)
	{
		Execute("UPDATE dbo.Users SET IsActive = @IsActive WHERE UserID = @UserID;", Param("@UserID", userId), Param("@IsActive", isActive));
	}

	public void DeleteUser(int userId)
	{
		using SqlConnection sqlConnection = CreateConnection();
		sqlConnection.Open();
		using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT r.RoleName, a.AdminID, d.DoctorID, p.PatientID\nFROM dbo.Users u\nINNER JOIN dbo.Roles r ON r.RoleID = u.RoleID\nLEFT JOIN dbo.Admins a ON a.UserID = u.UserID\nLEFT JOIN dbo.Doctors d ON d.UserID = u.UserID\nLEFT JOIN dbo.Patients p ON p.UserID = u.UserID\nWHERE u.UserID = @UserID;", sqlConnection, sqlTransaction);
			sqlCommand.Parameters.AddWithValue("@UserID", userId);
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException("User not found.");
			}
			int num = ToIntOrZero(sqlDataReader["AdminID"]);
			int num2 = ToIntOrZero(sqlDataReader["DoctorID"]);
			int num3 = ToIntOrZero(sqlDataReader["PatientID"]);
			sqlDataReader.Close();
			if (num3 > 0)
			{
				DeletePatientGraph(sqlConnection, sqlTransaction, num3);
				ExecuteInTransaction(sqlConnection, sqlTransaction, "DELETE FROM dbo.PatientPhones WHERE PatientID = @PatientID;", Param("@PatientID", num3));
				ExecuteInTransaction(sqlConnection, sqlTransaction, "DELETE FROM dbo.Patients WHERE PatientID = @PatientID;", Param("@PatientID", num3));
			}
			else if (num2 > 0)
			{
				DeleteDoctorGraph(sqlConnection, sqlTransaction, num2);
				ExecuteInTransaction(sqlConnection, sqlTransaction, "DELETE FROM dbo.Doctors WHERE DoctorID = @DoctorID;", Param("@DoctorID", num2));
			}
			else if (num > 0)
			{
				ExecuteInTransaction(sqlConnection, sqlTransaction, "DELETE FROM dbo.Admins WHERE AdminID = @AdminID;", Param("@AdminID", num));
			}
			ExecuteInTransaction(sqlConnection, sqlTransaction, "DELETE FROM dbo.Users WHERE UserID = @UserID;", Param("@UserID", userId));
			sqlTransaction.Commit();
		}
		catch
		{
			sqlTransaction.Rollback();
			throw;
		}
	}

	public DataTable GetUsers(string searchText = "")
	{
		if (string.IsNullOrWhiteSpace(searchText))
		{
			return Query("SELECT u.UserID,\n       r.RoleName,\n       u.Name,\n       u.Email,\n       u.Phone,\n       CAST(u.IsActive AS bit) AS IsActive,\n       u.CreatedAt,\n       CASE\n           WHEN r.RoleName = N'Doctor' THEN CONCAT(\n               N'Department: ', COALESCE(dep.DepartmentName, N'-'),\n               N' | Specialization: ', COALESCE(d.Specialization, N'-'),\n               N' | Qualification: ', COALESCE(d.Qualification, N'-'))\n           WHEN r.RoleName = N'Patient' THEN CONCAT(\n               N'Gender: ', COALESCE(p.Gender, N'-'),\n               N' | DOB: ', COALESCE(CONVERT(varchar(10), p.DOB, 23), N'-'),\n               N' | Blood: ', COALESCE(p.BloodGroup, N'-'),\n               N' | Address: ', COALESCE(p.Address, N'-'))\n           ELSE N'System control, users, tests and appointments'\n       END AS Details\nFROM dbo.Users u\nINNER JOIN dbo.Roles r ON r.RoleID = u.RoleID\nLEFT JOIN dbo.Doctors d ON d.UserID = u.UserID\nLEFT JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID\nLEFT JOIN dbo.Patients p ON p.UserID = u.UserID\nORDER BY u.UserID DESC;");
		}
		return Query("SELECT u.UserID,\n       r.RoleName,\n       u.Name,\n       u.Email,\n       u.Phone,\n       CAST(u.IsActive AS bit) AS IsActive,\n       u.CreatedAt,\n       CASE\n           WHEN r.RoleName = N'Doctor' THEN CONCAT(\n               N'Department: ', COALESCE(dep.DepartmentName, N'-'),\n               N' | Specialization: ', COALESCE(d.Specialization, N'-'),\n               N' | Qualification: ', COALESCE(d.Qualification, N'-'))\n           WHEN r.RoleName = N'Patient' THEN CONCAT(\n               N'Gender: ', COALESCE(p.Gender, N'-'),\n               N' | DOB: ', COALESCE(CONVERT(varchar(10), p.DOB, 23), N'-'),\n               N' | Blood: ', COALESCE(p.BloodGroup, N'-'),\n               N' | Address: ', COALESCE(p.Address, N'-'))\n           ELSE N'System control, users, tests and appointments'\n       END AS Details\nFROM dbo.Users u\nINNER JOIN dbo.Roles r ON r.RoleID = u.RoleID\nLEFT JOIN dbo.Doctors d ON d.UserID = u.UserID\nLEFT JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID\nLEFT JOIN dbo.Patients p ON p.UserID = u.UserID\nWHERE u.Name LIKE @Search\n   OR u.Email LIKE @Search\n   OR ISNULL(u.Phone, N'') LIKE @Search\n   OR r.RoleName LIKE @Search\n   OR ISNULL(dep.DepartmentName, N'') LIKE @Search\n   OR ISNULL(d.Specialization, N'') LIKE @Search\n   OR ISNULL(d.Qualification, N'') LIKE @Search\n   OR ISNULL(p.Gender, N'') LIKE @Search\n   OR ISNULL(CONVERT(varchar(10), p.DOB, 23), N'') LIKE @Search\n   OR ISNULL(p.BloodGroup, N'') LIKE @Search\n   OR ISNULL(p.Address, N'') LIKE @Search\nORDER BY u.UserID DESC;", Param("@Search", "%" + searchText.Trim() + "%"));
	}

	public DataTable GetDoctors()
	{
		return Query("SELECT d.DoctorID,\n       u.Name AS DoctorName,\n       dep.DepartmentName,\n       d.Specialization,\n       d.Qualification,\n       COALESCE(d.Phone, u.Phone) AS Phone\nFROM dbo.Doctors d\nINNER JOIN dbo.Users u ON u.UserID = d.UserID\nINNER JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID\nWHERE u.IsActive = 1\nORDER BY u.Name;");
	}

	public DataTable GetPatients()
	{
		return Query("SELECT p.PatientID, u.Name AS PatientName, u.Email, u.Phone,\n       p.Gender, p.DOB, p.BloodGroup, p.Address\nFROM dbo.Patients p\nINNER JOIN dbo.Users u ON u.UserID = p.UserID\nWHERE u.IsActive = 1\nORDER BY u.Name;");
	}

	public DataTable GetDepartments()
	{
		return Query("SELECT DepartmentID, DepartmentName, Description FROM dbo.Departments ORDER BY DepartmentName;");
	}

	public void SaveDepartment(int departmentId, string name, string description)
	{
		RequireText(name, "Department name");
		if (departmentId <= 0)
		{
			Execute("INSERT INTO dbo.Departments(DepartmentName, Description) VALUES (@Name, @Description);", Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)));
		}
		else
		{
			Execute("UPDATE dbo.Departments SET DepartmentName = @Name, Description = @Description WHERE DepartmentID = @DepartmentID;", Param("@DepartmentID", departmentId), Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)));
		}
	}

	public void DeleteDepartment(int departmentId)
	{
		int num = ScalarInt("SELECT COUNT(*) FROM dbo.Doctors WHERE DepartmentID = @DepartmentID;", Param("@DepartmentID", departmentId));
		if (num > 0)
		{
			throw new InvalidOperationException("This department is linked to doctor records. Reassign those doctors first.");
		}
		Execute("DELETE FROM dbo.Departments WHERE DepartmentID = @DepartmentID;", Param("@DepartmentID", departmentId));
	}

	public DataTable GetTestCategories()
	{
		return Query("SELECT CategoryID, CategoryName, Description FROM dbo.TestCategories ORDER BY CategoryName;");
	}

	public int SaveTestCategory(int categoryId, string name, string description)
	{
		RequireText(name, "Category name");
		if (categoryId <= 0)
		{
			return ScalarInt("INSERT INTO dbo.TestCategories(CategoryName, Description)\nOUTPUT INSERTED.CategoryID\nVALUES (@Name, @Description);", Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)));
		}
		Execute("UPDATE dbo.TestCategories SET CategoryName = @Name, Description = @Description WHERE CategoryID = @CategoryID;", Param("@CategoryID", categoryId), Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)));
		return categoryId;
	}

	public void DeleteTestCategory(int categoryId)
	{
		int num = ScalarInt("SELECT COUNT(*) FROM dbo.Tests WHERE CategoryID = @CategoryID;", Param("@CategoryID", categoryId));
		if (num > 0)
		{
			throw new InvalidOperationException("This category is used by tests. Remove or reassign those tests first.");
		}
		Execute("DELETE FROM dbo.TestCategories WHERE CategoryID = @CategoryID;", Param("@CategoryID", categoryId));
	}

	public DataTable GetTests()
	{
		return Query("SELECT t.TestID, t.CategoryID, c.CategoryName, t.TestName, t.Description, t.Price\nFROM dbo.Tests t\nINNER JOIN dbo.TestCategories c ON c.CategoryID = t.CategoryID\nORDER BY c.CategoryName, t.TestName;");
	}

	public void SaveTest(int testId, int categoryId, string name, string description, decimal price)
	{
		RequireText(name, "Test name");
		if (price < 0m)
		{
			throw new InvalidOperationException("Price cannot be negative.");
		}
		if (testId <= 0)
		{
			Execute("INSERT INTO dbo.Tests(CategoryID, TestName, Description, Price)\nVALUES (@CategoryID, @Name, @Description, @Price);", Param("@CategoryID", categoryId), Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)), Param("@Price", price));
		}
		else
		{
			Execute("UPDATE dbo.Tests\nSET CategoryID = @CategoryID, TestName = @Name, Description = @Description, Price = @Price\nWHERE TestID = @TestID;", Param("@TestID", testId), Param("@CategoryID", categoryId), Param("@Name", name.Trim()), Param("@Description", EmptyToNull(description)), Param("@Price", price));
		}
	}

	public void DeleteTest(int testId)
	{
		int num = ScalarInt("SELECT COUNT(*) FROM dbo.ReportDetails WHERE TestID = @TestID;", Param("@TestID", testId));
		if (num > 0)
		{
			throw new InvalidOperationException("This test is already used in reports. Remove the report result first.");
		}
		Execute("DELETE FROM dbo.Tests WHERE TestID = @TestID;", Param("@TestID", testId));
	}

	public DataTable GetAppointments(int userId, string roleName)
	{
		int doctorId = GetDoctorIdByUserId(userId);
		int patientId = GetPatientIdByUserId(userId);
		return Query("SELECT a.AppointmentID,\n       p.PatientID,\n       pu.Name AS PatientName,\n       d.DoctorID,\n       du.Name AS DoctorName,\n       dep.DepartmentName,\n       a.AppointmentDate,\n       a.AppointmentTime,\n       a.Status,\n       a.Notes\nFROM dbo.Appointments a\nINNER JOIN dbo.Patients p ON p.PatientID = a.PatientID\nINNER JOIN dbo.Users pu ON pu.UserID = p.UserID\nINNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID\nINNER JOIN dbo.Users du ON du.UserID = d.UserID\nINNER JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID\nWHERE @RoleName = N'Admin'\n   OR (@RoleName = N'Doctor' AND d.DoctorID = @DoctorID)\n   OR (@RoleName = N'Patient' AND p.PatientID = @PatientID)\nORDER BY a.AppointmentDate DESC, a.AppointmentTime DESC;", Param("@RoleName", roleName), Param("@DoctorID", doctorId), Param("@PatientID", patientId));
	}

	public DataTable GetAppointmentChoicesForReport(int doctorId)
	{
		return Query("SELECT a.AppointmentID,\n       CONCAT('#', a.AppointmentID, ' - ', pu.Name, ' - ', CONVERT(varchar(10), a.AppointmentDate, 120)) AS AppointmentTitle\nFROM dbo.Appointments a\nINNER JOIN dbo.Patients p ON p.PatientID = a.PatientID\nINNER JOIN dbo.Users pu ON pu.UserID = p.UserID\nWHERE a.DoctorID = @DoctorID AND a.Status IN (N'Approved', N'Completed')\nORDER BY a.AppointmentDate DESC;", Param("@DoctorID", doctorId));
	}

	public void BookAppointment(int patientId, int doctorId, DateTime date, TimeSpan time, string notes)
	{
		if (date.Date < DateTime.Today)
		{
			throw new InvalidOperationException("Appointment date cannot be in the past.");
		}
		int num = ScalarInt("SELECT COUNT(*)\nFROM dbo.Appointments\nWHERE DoctorID = @DoctorID\n  AND AppointmentDate = @AppointmentDate\n  AND AppointmentTime = @AppointmentTime\n  AND Status NOT IN (N'Cancelled', N'Rejected');", Param("@DoctorID", doctorId), Param("@AppointmentDate", date.Date), Param("@AppointmentTime", time));
		if (num > 0)
		{
			throw new InvalidOperationException("This doctor already has an appointment at the selected time.");
		}
		Execute("INSERT INTO dbo.Appointments(PatientID, DoctorID, AppointmentDate, AppointmentTime, Notes)\nVALUES (@PatientID, @DoctorID, @AppointmentDate, @AppointmentTime, @Notes);", Param("@PatientID", patientId), Param("@DoctorID", doctorId), Param("@AppointmentDate", date.Date), Param("@AppointmentTime", time), Param("@Notes", EmptyToNull(notes)));
	}

	public void UpdateAppointmentStatus(int appointmentId, string status)
	{
		Execute("UPDATE dbo.Appointments SET Status = @Status WHERE AppointmentID = @AppointmentID;", Param("@AppointmentID", appointmentId), Param("@Status", status));
	}

	public DataTable GetReports(int userId, string roleName)
	{
		int doctorId = GetDoctorIdByUserId(userId);
		int patientId = GetPatientIdByUserId(userId);
		return Query("SELECT r.ReportID,\n       r.AppointmentID,\n       pu.Name AS PatientName,\n       du.Name AS DoctorName,\n       r.ReportDate,\n       r.Diagnosis,\n       r.Comments,\n       r.ReportStatus,\n       COUNT(rd.ReportDetailID) AS TestCount\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nINNER JOIN dbo.Patients p ON p.PatientID = a.PatientID\nINNER JOIN dbo.Users pu ON pu.UserID = p.UserID\nINNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID\nINNER JOIN dbo.Users du ON du.UserID = d.UserID\nLEFT JOIN dbo.ReportDetails rd ON rd.ReportID = r.ReportID\nWHERE @RoleName = N'Admin'\n   OR (@RoleName = N'Doctor' AND d.DoctorID = @DoctorID)\n   OR (@RoleName = N'Patient' AND p.PatientID = @PatientID)\nGROUP BY r.ReportID, r.AppointmentID, pu.Name, du.Name, r.ReportDate, r.Diagnosis, r.Comments, r.ReportStatus\nORDER BY r.ReportDate DESC, r.ReportID DESC;", Param("@RoleName", roleName), Param("@DoctorID", doctorId), Param("@PatientID", patientId));
	}

	public int CreateOrUpdateReport(int appointmentId, string diagnosis, string comments, string status)
	{
		RequireText(diagnosis, "Diagnosis");
		object obj = Scalar("SELECT ReportID FROM dbo.Reports WHERE AppointmentID = @AppointmentID;", Param("@AppointmentID", appointmentId));
		if (obj != DBNull.Value)
		{
			Execute("UPDATE dbo.Reports\nSET Diagnosis = @Diagnosis, Comments = @Comments, ReportStatus = @Status, ReportDate = CONVERT(DATE, GETDATE())\nWHERE AppointmentID = @AppointmentID;", Param("@AppointmentID", appointmentId), Param("@Diagnosis", diagnosis.Trim()), Param("@Comments", EmptyToNull(comments)), Param("@Status", status));
			return Convert.ToInt32(obj);
		}
		return ScalarInt("INSERT INTO dbo.Reports(AppointmentID, Diagnosis, Comments, ReportStatus)\nOUTPUT INSERTED.ReportID\nVALUES (@AppointmentID, @Diagnosis, @Comments, @Status);", Param("@AppointmentID", appointmentId), Param("@Diagnosis", diagnosis.Trim()), Param("@Comments", EmptyToNull(comments)), Param("@Status", status));
	}

	public void AddReportDetail(int reportId, int testId, string resultValue, string normalRange, string unit)
	{
		RequireText(resultValue, "Result value");
		Execute("IF EXISTS (SELECT 1 FROM dbo.ReportDetails WHERE ReportID = @ReportID AND TestID = @TestID)\nBEGIN\n    UPDATE dbo.ReportDetails\n    SET ResultValue = @ResultValue, NormalRange = @NormalRange, Unit = @Unit\n    WHERE ReportID = @ReportID AND TestID = @TestID;\nEND\nELSE\nBEGIN\n    INSERT INTO dbo.ReportDetails(ReportID, TestID, ResultValue, NormalRange, Unit)\n    VALUES (@ReportID, @TestID, @ResultValue, @NormalRange, @Unit);\nEND", Param("@ReportID", reportId), Param("@TestID", testId), Param("@ResultValue", resultValue.Trim()), Param("@NormalRange", EmptyToNull(normalRange)), Param("@Unit", EmptyToNull(unit)));
	}

	public void UpdateReportStatus(int reportId, string status)
	{
		Execute("UPDATE dbo.Reports SET ReportStatus = @Status WHERE ReportID = @ReportID;", Param("@ReportID", reportId), Param("@Status", status));
	}

	public DataTable GetReportDetails(int reportId)
	{
		return Query("SELECT rd.ReportDetailID, t.TestName, rd.ResultValue, rd.NormalRange, rd.Unit, t.Price\nFROM dbo.ReportDetails rd\nINNER JOIN dbo.Tests t ON t.TestID = rd.TestID\nWHERE rd.ReportID = @ReportID\nORDER BY t.TestName;", Param("@ReportID", reportId));
	}

	public DataTable GetPayments(int userId, string roleName)
	{
		int doctorId = GetDoctorIdByUserId(userId);
		int patientId = GetPatientIdByUserId(userId);
		return Query("SELECT pay.PaymentID,\n       pu.Name AS PatientName,\n       pay.AppointmentID,\n       pay.Amount,\n       pay.PaymentMethod,\n       pay.PaymentStatus,\n       pay.PaymentDate\nFROM dbo.Payments pay\nINNER JOIN dbo.Patients p ON p.PatientID = pay.PatientID\nINNER JOIN dbo.Users pu ON pu.UserID = p.UserID\nINNER JOIN dbo.Appointments a ON a.AppointmentID = pay.AppointmentID\nINNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID\nWHERE @RoleName = N'Admin'\n   OR (@RoleName = N'Doctor' AND d.DoctorID = @DoctorID)\n   OR (@RoleName = N'Patient' AND p.PatientID = @PatientID)\nORDER BY pay.PaymentDate DESC, pay.PaymentID DESC;", Param("@RoleName", roleName), Param("@DoctorID", doctorId), Param("@PatientID", patientId));
	}

	public DataTable GetPatientPaymentChoices(int patientId)
	{
		return Query("SELECT a.AppointmentID,\n       CONCAT('#', a.AppointmentID, ' - ', du.Name, ' - ', CONVERT(varchar(10), a.AppointmentDate, 120)) AS AppointmentTitle,\n       COALESCE(SUM(t.Price), 0) AS SuggestedAmount\nFROM dbo.Appointments a\nINNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID\nINNER JOIN dbo.Users du ON du.UserID = d.UserID\nLEFT JOIN dbo.Reports r ON r.AppointmentID = a.AppointmentID\nLEFT JOIN dbo.ReportDetails rd ON rd.ReportID = r.ReportID\nLEFT JOIN dbo.Tests t ON t.TestID = rd.TestID\nWHERE a.PatientID = @PatientID AND a.Status IN (N'Approved', N'Completed')\nGROUP BY a.AppointmentID, du.Name, a.AppointmentDate\nORDER BY a.AppointmentDate DESC;", Param("@PatientID", patientId));
	}

	public void SavePayment(int patientId, int appointmentId, decimal amount, string method, string status)
	{
		RequireText(method, "Payment method");
		Execute("INSERT INTO dbo.Payments(PatientID, AppointmentID, Amount, PaymentMethod, PaymentStatus)\nVALUES (@PatientID, @AppointmentID, @Amount, @Method, @Status);", Param("@PatientID", patientId), Param("@AppointmentID", appointmentId), Param("@Amount", amount), Param("@Method", method.Trim()), Param("@Status", status));
	}

	public DataTable GetPatientHistory(int patientId)
	{
		return Query("SELECT a.AppointmentID,\n       a.AppointmentDate,\n       du.Name AS DoctorName,\n       a.Status AS AppointmentStatus,\n       r.ReportStatus,\n       r.Diagnosis,\n       r.Comments\nFROM dbo.Appointments a\nINNER JOIN dbo.Doctors d ON d.DoctorID = a.DoctorID\nINNER JOIN dbo.Users du ON du.UserID = d.UserID\nLEFT JOIN dbo.Reports r ON r.AppointmentID = a.AppointmentID\nWHERE a.PatientID = @PatientID\nORDER BY a.AppointmentDate DESC;", Param("@PatientID", patientId));
	}

	public DataTable GetProfile(int userId)
	{
		return Query("SELECT u.UserID, r.RoleName, u.Name, u.Email, u.Phone, u.CreatedAt,\n       p.PatientID, p.Gender, p.DOB, p.Address, p.BloodGroup,\n       d.DoctorID, d.Specialization, d.Qualification,\n       dep.DepartmentName\nFROM dbo.Users u\nINNER JOIN dbo.Roles r ON r.RoleID = u.RoleID\nLEFT JOIN dbo.Patients p ON p.UserID = u.UserID\nLEFT JOIN dbo.Doctors d ON d.UserID = u.UserID\nLEFT JOIN dbo.Departments dep ON dep.DepartmentID = d.DepartmentID\nWHERE u.UserID = @UserID;", Param("@UserID", userId));
	}

	public int GetDoctorIdByUserId(int userId)
	{
		object value = Scalar("SELECT DoctorID FROM dbo.Doctors WHERE UserID = @UserID;", Param("@UserID", userId));
		if (value == DBNull.Value)
		{
			return 0;
		}

		return Convert.ToInt32(value);
	}

	public int GetPatientIdByUserId(int userId)
	{
		object value = Scalar("SELECT PatientID FROM dbo.Patients WHERE UserID = @UserID;", Param("@UserID", userId));
		if (value == DBNull.Value)
		{
			return 0;
		}

		return Convert.ToInt32(value);
	}

	private bool EmailExists(SqlConnection connection, SqlTransaction transaction, string email)
	{
		return ExecuteScalarInt(connection, transaction, "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email;", Param("@Email", email.Trim())) > 0;
	}

	private int GetRoleId(SqlConnection connection, SqlTransaction transaction, string roleName)
	{
		return ExecuteScalarInt(connection, transaction, "SELECT RoleID FROM dbo.Roles WHERE RoleName = @RoleName;", Param("@RoleName", roleName.Trim()));
	}

	private int ExecuteScalarInt(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
	{
		using SqlCommand sqlCommand = new SqlCommand(sql, connection, transaction);
		sqlCommand.Parameters.AddRange(parameters);
		return Convert.ToInt32(sqlCommand.ExecuteScalar());
	}

	private void ExecuteInTransaction(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
	{
		using SqlCommand sqlCommand = new SqlCommand(sql, connection, transaction);
		sqlCommand.Parameters.AddRange(parameters);
		sqlCommand.ExecuteNonQuery();
	}

	private void DeletePatientGraph(SqlConnection connection, SqlTransaction transaction, int patientId)
	{
		ExecuteInTransaction(connection, transaction, "DELETE pay\nFROM dbo.Payments pay\nINNER JOIN dbo.Appointments a ON a.AppointmentID = pay.AppointmentID\nWHERE pay.PatientID = @PatientID OR a.PatientID = @PatientID;", Param("@PatientID", patientId));
		ExecuteInTransaction(connection, transaction, "DELETE rd\nFROM dbo.ReportDetails rd\nINNER JOIN dbo.Reports r ON r.ReportID = rd.ReportID\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.PatientID = @PatientID;", Param("@PatientID", patientId));
		ExecuteInTransaction(connection, transaction, "DELETE r\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.PatientID = @PatientID;", Param("@PatientID", patientId));
		ExecuteInTransaction(connection, transaction, "DELETE FROM dbo.Appointments WHERE PatientID = @PatientID;", Param("@PatientID", patientId));
	}

	private void DeleteDoctorGraph(SqlConnection connection, SqlTransaction transaction, int doctorId)
	{
		ExecuteInTransaction(connection, transaction, "DELETE pay\nFROM dbo.Payments pay\nINNER JOIN dbo.Appointments a ON a.AppointmentID = pay.AppointmentID\nWHERE a.DoctorID = @DoctorID;", Param("@DoctorID", doctorId));
		ExecuteInTransaction(connection, transaction, "DELETE rd\nFROM dbo.ReportDetails rd\nINNER JOIN dbo.Reports r ON r.ReportID = rd.ReportID\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.DoctorID = @DoctorID;", Param("@DoctorID", doctorId));
		ExecuteInTransaction(connection, transaction, "DELETE r\nFROM dbo.Reports r\nINNER JOIN dbo.Appointments a ON a.AppointmentID = r.AppointmentID\nWHERE a.DoctorID = @DoctorID;", Param("@DoctorID", doctorId));
		ExecuteInTransaction(connection, transaction, "DELETE FROM dbo.Appointments WHERE DoctorID = @DoctorID;", Param("@DoctorID", doctorId));
	}

	private int ToIntOrZero(object value)
	{
		if (value == null || value == DBNull.Value)
		{
			return 0;
		}

		return Convert.ToInt32(value);
	}

	private void RequireText(string value, string fieldName)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new InvalidOperationException(fieldName + " is required.");
		}
	}

	private void RequireEmail(string value)
	{
		RequireText(value, "Email");
		string text = value.Trim();
		int atIndex = text.IndexOf('@');
		if (text.Length < 5 || atIndex <= 0 || atIndex != text.LastIndexOf('@') || atIndex >= text.Length - 1 || !text.Contains(".") || text.Contains(" "))
		{
			throw new InvalidOperationException("Please enter a valid email address.");
		}
	}

	private void RequirePassword(string value)
	{
		RequireText(value, "Password");
		if (value.Trim().Length < 5)
		{
			throw new InvalidOperationException("Password must be at least 5 characters.");
		}
	}

	private void RequirePhone(string value, string fieldName = "Phone")
	{
		RequireText(value, fieldName);
		string text = value.Trim();
		if (text.Length < 7 || text.Length > 20)
		{
			throw new InvalidOperationException(fieldName + " should be between 7 and 20 characters.");
		}

		foreach (char ch in text)
		{
			if (!char.IsDigit(ch) && ch != '+' && ch != '-' && ch != ' ')
			{
				throw new InvalidOperationException(fieldName + " should contain only digits, spaces, + or -.");
			}
		}
	}
}


