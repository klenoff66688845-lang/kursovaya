using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using FitnessClub.Data;

namespace FitnessClub.Views
{
    public partial class SubscriptionsView : UserControl
    {
        public SubscriptionsView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadSubscriptions();
        }

        private void LoadSubscriptions(string statusFilter = "Все статусы")
        {
            if (dgSubscriptions == null) return;

            try
            {
                string sql = @"
                    SELECT 
                        sc.id_subscription,
                        p.last_name + ' ' + p.name as client_name,
                        ts.subscription_name,
                        ss.status_name,
                        sc.start_date_subscription,
                        sc.end_date_subscription,
                        sc.remaining_classes,
                        ISNULL(c.last_name + ' ' + c.name, 'Нет') as coach_name
                    FROM Subscription_Client sc
                    JOIN Persons p ON sc.client_id = p.person_id
                    JOIN Type_Subscription ts ON sc.id_type_subscription = ts.id_type_subscription
                    JOIN Subscription_status ss ON sc.id_subscription_status = ss.id_subscription_status
                    LEFT JOIN Persons c ON sc.coach_id = c.person_id";

                if (statusFilter != "Все статусы")
                {
                    sql += " WHERE ss.status_name = @status";
                }

                sql += " ORDER BY sc.end_date_subscription";

                DataTable dt;
                if (statusFilter != "Все статусы")
                {
                    SqlParameter param = new SqlParameter("@status", statusFilter);
                    dt = DatabaseHelper.ExecuteQuery(sql, param);
                }
                else
                {
                    dt = DatabaseHelper.ExecuteQuery(sql);
                }

                if (dt != null)
                {
                    dgSubscriptions.ItemsSource = dt.DefaultView;
                    UpdateStats(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
            }
        }

        private void UpdateStats(DataTable dt)
        {
            int active = 0, frozen = 0, expired = 0;
            foreach (DataRow row in dt.Rows)
            {
                string st = row["status_name"].ToString();
                if (st == "Активен") active++;
                else if (st == "Заморожен") frozen++;
                else if (st == "Истек") expired++;
            }
            txtStats.Text = "Всего: " + dt.Rows.Count + " | Активных: " + active +
                         " | Замороженных: " + frozen + " | Истекших: " + expired;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            SubscriptionEditWindow window = new SubscriptionEditWindow();
            if (window.ShowDialog() == true)
            {
                LoadSubscriptions();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgSubscriptions.SelectedItem == null)
            {
                MessageBox.Show("Выберите абонемент", "Внимание");
                return;
            }

            DataRowView row = (DataRowView)dgSubscriptions.SelectedItem;
            int subId = Convert.ToInt32(row["id_subscription"]);

            SubscriptionEditWindow window = new SubscriptionEditWindow(subId);
            if (window.ShowDialog() == true)
            {
                LoadSubscriptions();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSubscriptions.SelectedItem == null)
            {
                MessageBox.Show("Выберите абонемент", "Внимание");
                return;
            }

            DataRowView row = (DataRowView)dgSubscriptions.SelectedItem;
            int subId = Convert.ToInt32(row["id_subscription"]);
            string clientName = row["client_name"].ToString();

            if (MessageBox.Show("Удалить абонемент " + clientName + "?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    string sql = @"
                        DELETE FROM subscription_freeze WHERE id_subscription = @id;
                        DELETE FROM Client_Visits WHERE id_subscription = @id;
                        DELETE FROM Purchase_of_a_Subscription WHERE id_subscription = @id;
                        DELETE FROM Subscription_Client WHERE id_subscription = @id;";

                    DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@id", subId));
                    MessageBox.Show("Удалено", "Успех");
                    LoadSubscriptions();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void btnFreeze_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus("Заморожен", "Абонемент заморожен");
        }

        private void btnUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            ChangeStatus("Активен", "Абонемент разморожен");
        }

        private void ChangeStatus(string newStatus, string msg)
        {
            if (dgSubscriptions.SelectedItem == null)
            {
                MessageBox.Show("Выберите абонемент");
                return;
            }

            DataRowView row = (DataRowView)dgSubscriptions.SelectedItem;
            if (row["status_name"].ToString() == newStatus)
            {
                MessageBox.Show("Уже " + newStatus.ToLower());
                return;
            }

            try
            {
                object statusId = DatabaseHelper.ExecuteScalar(
                    "SELECT id_subscription_status FROM Subscription_status WHERE status_name = @s",
                    new SqlParameter("@s", newStatus));

                if (statusId != null)
                {
                    int subId = Convert.ToInt32(row["id_subscription"]);
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Subscription_Client SET id_subscription_status = @st WHERE id_subscription = @id",
                        new SqlParameter("@st", statusId),
                        new SqlParameter("@id", subId));

                    MessageBox.Show(msg, "Готово");
                    LoadSubscriptions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void cbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbFilterStatus?.SelectedItem is ComboBoxItem item)
            {
                LoadSubscriptions(item.Content.ToString());
            }
        }
    }
}