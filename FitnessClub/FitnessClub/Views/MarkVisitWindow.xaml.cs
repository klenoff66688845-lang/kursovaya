using FitnessClub.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace FitnessClub.Views
{
    public partial class MarkVisitWindow : Window
    {
        public MarkVisitWindow()
        {
            InitializeComponent();
            LoadClients();
            LoadGyms();
            LoadVisitTypes();
        }

        private void LoadClients()
        {
            try
            {
                string sql = @"
                    SELECT person_id, last_name + ' ' + name as full_name
                    FROM Persons 
                    WHERE employee_authorization_data_id IS NULL 
                      AND coach_data_id IS NULL
                    ORDER BY last_name";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                cbClient.DisplayMemberPath = "full_name";
                cbClient.SelectedValuePath = "person_id";
                cbClient.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadGyms()
        {
            try
            {
                string sql = "SELECT gym_id, name_of_gym FROM Gym ORDER BY name_of_gym";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                cbGym.DisplayMemberPath = "name_of_gym";
                cbGym.SelectedValuePath = "gym_id";
                cbGym.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadVisitTypes()
        {
            try
            {
                string sql = "SELECT id_types_of_visits, name_types_of_visits FROM types_of_visits ORDER BY name_types_of_visits";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                cbVisitType.DisplayMemberPath = "name_types_of_visits";
                cbVisitType.SelectedValuePath = "id_types_of_visits";
                cbVisitType.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void cbClient_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbClient.SelectedValue != null)
            {
                CheckSubscription(Convert.ToInt32(cbClient.SelectedValue));
            }
        }

        private void CheckSubscription(int clientId)
        {
            try
            {
                string sql = @"
                    SELECT sc.id_subscription, ts.subscription_name, sc.remaining_classes
                    FROM Subscription_Client sc
                    JOIN Type_Subscription ts ON sc.id_type_subscription = ts.id_type_subscription
                    JOIN Subscription_status ss ON sc.id_subscription_status = ss.id_subscription_status
                    WHERE sc.client_id = @clientId
                    AND ss.status_name = 'Активен'
                    AND sc.remaining_classes > 0
                    AND sc.end_date_subscription >= GETDATE()";

                SqlParameter param = new SqlParameter("@clientId", clientId);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtInfo.Text = "Абонемент: " + row["subscription_name"] + ", Осталось: " + row["remaining_classes"] + " занятий";
                    txtInfo.Foreground = System.Windows.Media.Brushes.Green;
                    borderInfo.Visibility = Visibility.Visible;
                }
                else
                {
                    txtInfo.Text = "Нет активного абонемента! Разовое посещение.";
                    txtInfo.Foreground = System.Windows.Media.Brushes.Red;
                    borderInfo.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbClient.SelectedValue == null || cbGym.SelectedValue == null || cbVisitType.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка");
                return;
            }

            try
            {
                int clientId = Convert.ToInt32(cbClient.SelectedValue);
                int gymId = Convert.ToInt32(cbGym.SelectedValue);
                int visitTypeId = Convert.ToInt32(cbVisitType.SelectedValue);

                string sqlInsert = @"
                    INSERT INTO Client_Visits (gym_id, client_id, id_types_of_visits, date_of_visit)
                    VALUES (@gymId, @clientId, @visitTypeId, GETDATE())";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@gymId", gymId),
                    new SqlParameter("@clientId", clientId),
                    new SqlParameter("@visitTypeId", visitTypeId)
                };

                DatabaseHelper.ExecuteNonQuery(sqlInsert, parameters);

                MessageBox.Show("Посещение отмечено.", "Успех");
                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}