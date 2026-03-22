using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Services;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FitnessClub.Views
{
    public partial class UserProfileWindow : Window
    {
        private byte[] photoData = null;
        private int personId;

        public UserProfileWindow()
        {
            InitializeComponent();
            personId = AuthService.CurrentUser.PersonId;
            LoadUserData();
            LoadStatistics();
        }

        private void LoadUserData()
        {
            try
            {
                string sql = @"
                    SELECT 
                        p.person_id,
                        p.last_name,
                        p.name,
                        p.phone_number,
                        p.user_telegram,
                        p.photo_of_the_person,
                        ea.login_employee,
                        r.role_name
                    FROM Persons p
                    JOIN Employee_authorization_data ea ON p.employee_authorization_data_id = ea.employee_authorization_data_id
                    JOIN Role r ON p.id_role = r.id_role
                    WHERE p.person_id = @id";

                SqlParameter param = new SqlParameter("@id", personId);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    txtLastName.Text = row["last_name"].ToString();
                    txtFirstName.Text = row["name"].ToString();
                    txtPhone.Text = row["phone_number"].ToString();
                    txtTelegram.Text = row["user_telegram"].ToString();
                    txtLogin.Text = row["login_employee"].ToString();
                    txtUserRole.Text = row["role_name"].ToString().ToUpper();
                    txtUserName.Text = row["last_name"] + " " + row["name"];

                    txtAvatarLetter.Text = row["name"].ToString().Substring(0, 1).ToUpper();

                    if (row["photo_of_the_person"] != DBNull.Value)
                    {
                        photoData = (byte[])row["photo_of_the_person"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                string sql = "SELECT COUNT(*) FROM Subscription_Client";
                object result = DatabaseHelper.ExecuteScalar(sql);
                txtClientsCount.Text = result != null ? result.ToString() : "0";

                sql = "SELECT COUNT(*) FROM Client_Visits WHERE CAST(date_of_visit AS DATE) = CAST(GETDATE() AS DATE)";
                result = DatabaseHelper.ExecuteScalar(sql);
                txtVisitsToday.Text = result != null ? result.ToString() : "0";
            }
            catch { }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            btnEdit.Visibility = Visibility.Collapsed;
            panelButtons.Visibility = Visibility.Visible;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            LoadUserData();
            btnEdit.Visibility = Visibility.Visible;
            panelButtons.Visibility = Visibility.Collapsed;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string sql = @"
                    UPDATE Persons SET 
                        last_name = @lastName,
                        name = @firstName,
                        phone_number = @phone,
                        user_telegram = @telegram
                    WHERE person_id = @id";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@lastName", txtLastName.Text.Trim()),
                    new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                    new SqlParameter("@phone", txtPhone.Text.Trim()),
                    new SqlParameter("@telegram", txtTelegram.Text.Trim()),
                    new SqlParameter("@id", personId)
                };

                DatabaseHelper.ExecuteNonQuery(sql, parameters);

                User current = AuthService.CurrentUser;
                current.LastName = txtLastName.Text.Trim();
                current.FirstName = txtFirstName.Text.Trim();

                MessageBox.Show("Профиль обновлен!", "Успех");
                btnEdit.Visibility = Visibility.Visible;
                panelButtons.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnChangePhoto_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}