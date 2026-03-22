using FitnessClub.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FitnessClub.Views
{
    public partial class ClientCardWindow : Window
    {
        private int _clientId;

        public ClientCardWindow(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
            LoadClientData();
            LoadSubscriptions();
        }

        private void LoadClientData()
        {
            try
            {
                string sql = @"
                    SELECT 
                        p.person_id,
                        p.last_name,
                        p.name,
                        p.patronymic,
                        p.phone_number,
                        p.date_of_birth,
                        p.user_telegram,
                        p.photo_of_the_person,
                        g.name_gender
                    FROM Persons p
                    LEFT JOIN Gender g ON p.gender_id = g.gender_id
                    WHERE p.person_id = @id";

                var param = new SqlParameter("@id", _clientId);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

           
                    txtClientId.Text = $"ID: {row["person_id"]}";

            
                    string lastName = row["last_name"].ToString();
                    string firstName = row["name"].ToString();
                    string patronymic = row["patronymic"].ToString();
                    txtFullName.Text = $"{lastName} {firstName} {patronymic}";

                    
                    txtPhone.Text = row["phone_number"].ToString();
                    txtTelegram.Text = string.IsNullOrEmpty(row["user_telegram"].ToString())
                        ? "—"
                        : row["user_telegram"].ToString();

                    
                    txtBirthDate.Text = Convert.ToDateTime(row["date_of_birth"]).ToString("dd.MM.yyyy");

                    
                    txtGender.Text = row["name_gender"].ToString();

                   
                    if (row["photo_of_the_person"] != DBNull.Value)
                    {
                        byte[] photoData = (byte[])row["photo_of_the_person"];
                        using (MemoryStream ms = new MemoryStream(photoData))
                        {
                            BitmapImage image = new BitmapImage();
                            image.BeginInit();
                            image.StreamSource = ms;
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.EndInit();
                            imgClientPhoto.Source = image;
                        }
                    }
                    else
                    {
                        
                        imgClientPhoto.Source = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
        }

        private void LoadSubscriptions()
        {
            try
            {
                string sql = @"
                    SELECT 
                        ts.subscription_name,
                        sc.remaining_classes,
                        sc.end_date_subscription
                    FROM Subscription_Client sc
                    JOIN Type_Subscription ts ON sc.id_type_subscription = ts.id_type_subscription
                    JOIN Subscription_status ss ON sc.id_subscription_status = ss.id_subscription_status
                    WHERE sc.client_id = @clientId
                    AND ss.status_name = 'Активен'
                    AND sc.end_date_subscription >= GETDATE()
                    ORDER BY sc.end_date_subscription";

                var param = new SqlParameter("@clientId", _clientId);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                dgSubscriptions.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки абонементов: {ex.Message}", "Ошибка");
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}