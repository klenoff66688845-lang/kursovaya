using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FitnessClub.Data;

namespace FitnessClub.Views
{
    public partial class ClientsView : UserControl
    {
        public ClientsView()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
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
                        g.name_gender as gender
                    FROM Persons p
                    LEFT JOIN Gender g ON p.gender_id = g.gender_id
                    WHERE p.employee_authorization_data_id IS NULL 
                      AND p.coach_data_id IS NULL
                    ORDER BY p.last_name";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                if (dt != null)
                {
                    dgClients.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadClients();
                return;
            }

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
                        g.name_gender as gender
                    FROM Persons p
                    LEFT JOIN Gender g ON p.gender_id = g.gender_id
                    WHERE p.employee_authorization_data_id IS NULL 
                      AND p.coach_data_id IS NULL
                      AND (p.last_name LIKE @search OR p.phone_number LIKE @search)
                    ORDER BY p.last_name";

                SqlParameter param = new SqlParameter("@search", "%" + search + "%");
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt != null)
                {
                    dgClients.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка");
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditClientWindow window = new AddEditClientWindow();
            if (window.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Внимание");
                return;
            }

            DataRowView row = (DataRowView)dgClients.SelectedItem;
            int clientId = Convert.ToInt32(row["person_id"]);

            AddEditClientWindow window = new AddEditClientWindow(clientId);
            if (window.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Внимание");
                return;
            }

            DataRowView row = (DataRowView)dgClients.SelectedItem;
            int clientId = Convert.ToInt32(row["person_id"]);
            string name = row["last_name"] + " " + row["name"];

            if (MessageBox.Show("Удалить клиента " + name + "?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    string sql = @"
                        DELETE FROM Client_Visits WHERE client_id = @id;
                        DELETE FROM Purchase_of_a_Subscription WHERE id_subscription IN 
                            (SELECT id_subscription FROM Subscription_Client WHERE client_id = @id);
                        DELETE FROM subscription_freeze WHERE id_subscription IN 
                            (SELECT id_subscription FROM Subscription_Client WHERE client_id = @id);
                        DELETE FROM Subscription_Client WHERE client_id = @id;
                        DELETE FROM DiscountsClients WHERE person_id = @id;
                        DELETE FROM Persons WHERE person_id = @id;";

                    SqlParameter param = new SqlParameter("@id", clientId);
                    DatabaseHelper.ExecuteNonQuery(sql, param);

                    MessageBox.Show("Клиент удален", "Успех");
                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
                }
            }
        }

        private void DgClients_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgClients.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgClients.SelectedItem;
                int clientId = Convert.ToInt32(row["person_id"]);

                ClientCardWindow card = new ClientCardWindow(clientId);
                card.ShowDialog();
            }
        }
    }
}