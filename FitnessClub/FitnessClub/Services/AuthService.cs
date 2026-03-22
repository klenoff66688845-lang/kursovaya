using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using FitnessClub.Data;
using FitnessClub.Models;

namespace FitnessClub.Services
{
    public static class AuthService
    {
        public static User CurrentUser { get; private set; }

        public static bool Authenticate(string login, string password)

        {
            

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string passwordHash = SecurityHelper.HashPassword(password);
            System.IO.File.WriteAllText("debug.txt", $"Hash: {passwordHash}\nLength: {passwordHash.Length}");



            try
            {
                string sql = @"
                    SELECT 
                        p.person_id,
                        p.name,
                        p.last_name,
                        p.phone_number,
                        ea.login_employee,
                        r.id_role,
                        r.role_name
                    FROM Employee_authorization_data ea
                    JOIN Persons p ON ea.employee_authorization_data_id = p.employee_authorization_data_id
                    JOIN Role r ON p.id_role = r.id_role
                    WHERE ea.login_employee = @login 
                    AND ea.password_employee = @passwordHash";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@login", login),
                    new SqlParameter("@passwordHash", passwordHash)
                };

                DataTable result = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (result == null) return false;

                if (result.Rows.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    CurrentUser = new User
                    {
                        PersonId = Convert.ToInt32(row["person_id"]),
                        Login = row["login_employee"].ToString(),
                        FirstName = row["name"].ToString(),
                        LastName = row["last_name"].ToString(),
                        RoleId = Convert.ToInt32(row["id_role"]),
                        RoleName = row["role_name"].ToString().Trim(),
                        Phone = row["phone_number"].ToString()
                    };
                    return true;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}