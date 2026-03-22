using FitnessClub.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace FitnessClub.Views
{
    public partial class SubscriptionEditWindow : Window
    {
        private int? _subscriptionId = null;
        private int _validityDays = 0;
        private decimal _cost = 0;

        public SubscriptionEditWindow(int? subscriptionId = null)
        {
            InitializeComponent();
            _subscriptionId = subscriptionId;

            LoadClients();
            LoadTypes();
            LoadCoaches();
            LoadStatuses();

            dpStart.SelectedDate = DateTime.Now;

            if (_subscriptionId.HasValue)
            {
                txtTitle.Text = "Редактирование абонемента";
                LoadSubscriptionData();
            }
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
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}");
            }
        }

        private void LoadTypes()
        {
            try
            {
                string sql = @"
                    SELECT id_type_subscription, subscription_name, number_of_classes, 
                           subscription_validity_period, subscription_cost
                    FROM Type_Subscription";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                cbType.DisplayMemberPath = "subscription_name";
                cbType.SelectedValuePath = "id_type_subscription";
                cbType.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}");
            }
        }

        private void LoadCoaches()
        {
            try
            {
              
                string sql = @"
            SELECT person_id, last_name + ' ' + name as full_name
            FROM Persons 
            WHERE id_role = 3
            ORDER BY last_name";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                
                DataRow emptyRow = dt.NewRow();
                emptyRow["person_id"] = DBNull.Value;
                emptyRow["full_name"] = "Без тренера";
                dt.Rows.InsertAt(emptyRow, 0);

                cbCoach.DisplayMemberPath = "full_name";
                cbCoach.SelectedValuePath = "person_id";
                cbCoach.ItemsSource = dt.DefaultView;
                cbCoach.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренеров: {ex.Message}");
            }
        }

        private void LoadStatuses()
        {
            try
            {
                string sql = "SELECT id_subscription_status, status_name FROM Subscription_status";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                cbStatus.DisplayMemberPath = "status_name";
                cbStatus.SelectedValuePath = "id_subscription_status";
                cbStatus.ItemsSource = dt.DefaultView;

            
                if (dt.Rows.Count > 0)
                    cbStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}");
            }
        }

        private void LoadSubscriptionData()
        {
            try
            {
                string sql = @"
                    SELECT id_type_subscription, id_subscription_status, coach_id, client_id,
                           start_date_subscription, end_date_subscription, remaining_classes
                    FROM Subscription_Client
                    WHERE id_subscription = @id";

                var param = new SqlParameter("@id", _subscriptionId.Value);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    cbType.SelectedValue = row["id_type_subscription"];
                    cbStatus.SelectedValue = row["id_subscription_status"];
                    cbClient.SelectedValue = row["client_id"];

                    if (row["coach_id"] != DBNull.Value)
                        cbCoach.SelectedValue = row["coach_id"];
                    else
                        cbCoach.SelectedIndex = 0;

                    dpStart.SelectedDate = Convert.ToDateTime(row["start_date_subscription"]);
                    dpEnd.SelectedDate = Convert.ToDateTime(row["end_date_subscription"]);
                    txtClasses.Text = row["remaining_classes"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void cbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbType.SelectedItem != null)
            {
                DataRowView row = (DataRowView)cbType.SelectedItem;
                int classes = Convert.ToInt32(row["number_of_classes"]);
                _validityDays = Convert.ToInt32(row["subscription_validity_period"]);
                _cost = Convert.ToDecimal(row["subscription_cost"]);

                txtClasses.Text = classes.ToString();
                txtCost.Text = $"Стоимость: {_cost:C}";

                UpdateEndDate();
            }
        }

        private void dpStart_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEndDate();
        }

        private void UpdateEndDate()
        {
            if (dpStart.SelectedDate.HasValue && _validityDays > 0)
            {
                dpEnd.SelectedDate = dpStart.SelectedDate.Value.AddDays(_validityDays);
            }
        }
        private void ShowReceipt(int clientId, decimal price)
        {
            this.Hide();

            string clientName = cbClient.Text;
            string subscriptionName = ((DataRowView)cbType.SelectedItem)["subscription_name"].ToString();
            string period = $"{_validityDays} дней";

            ReceiptWindow receipt = new ReceiptWindow(clientName, subscriptionName, period, price, "Наличные");
            receipt.ShowDialog();

            this.DialogResult = true;
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
          
            if (cbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }
            if (cbType.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип абонемента!");
                return;
            }
            if (cbStatus.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус!");
                return;
            }
            if (!dpStart.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату начала!");
                return;
            }

            try
            {
                int typeId = Convert.ToInt32(cbType.SelectedValue);
                int statusId = Convert.ToInt32(cbStatus.SelectedValue);
                int clientId = Convert.ToInt32(cbClient.SelectedValue);
                object coachId = cbCoach.SelectedValue;
                if (coachId == DBNull.Value) coachId = null;

                DateTime startDate = dpStart.SelectedDate.Value;
                DateTime endDate = dpEnd.SelectedDate ?? startDate.AddDays(_validityDays);
                int classes = Convert.ToInt32(txtClasses.Text);
                decimal finalPrice = _cost;

                if (_subscriptionId.HasValue)
                {
                    
                    string sql = @"
                UPDATE Subscription_Client SET
                    id_type_subscription = @typeId,
                    id_subscription_status = @statusId,
                    coach_id = @coachId,
                    start_date_subscription = @startDate,
                    end_date_subscription = @endDate,
                    remaining_classes = @classes
                WHERE id_subscription = @id";

                    var parameters = new[]
                    {
                new SqlParameter("@typeId", typeId),
                new SqlParameter("@statusId", statusId),
                new SqlParameter("@coachId", coachId ?? (object)DBNull.Value),
                new SqlParameter("@startDate", startDate),
                new SqlParameter("@endDate", endDate),
                new SqlParameter("@classes", classes),
                new SqlParameter("@id", _subscriptionId.Value)
            };

                    DatabaseHelper.ExecuteNonQuery(sql, parameters);

               
                    ShowReceipt(clientId, finalPrice);
                }
                else
                {
                
                    string sql = @"
                INSERT INTO Subscription_Client 
                (id_type_subscription, id_subscription_status, coach_id, client_id,
                 start_date_subscription, end_date_subscription, remaining_classes)
                VALUES 
                (@typeId, @statusId, @coachId, @clientId, @startDate, @endDate, @classes);
                SELECT SCOPE_IDENTITY();";

                    var parameters = new[]
                    {
                new SqlParameter("@typeId", typeId),
                new SqlParameter("@statusId", statusId),
                new SqlParameter("@coachId", coachId ?? (object)DBNull.Value),
                new SqlParameter("@clientId", clientId),
                new SqlParameter("@startDate", startDate),
                new SqlParameter("@endDate", endDate),
                new SqlParameter("@classes", classes)
            };

                    var result = DatabaseHelper.ExecuteScalar(sql, parameters);
                    if (result != null)
                    {
                        int newId = Convert.ToInt32(result);

                     
                        string sqlPurchase = @"
                    INSERT INTO Purchase_of_a_Subscription 
                    (id_subscription, id_payment_type, id_subscription_purchase_status, total_cost_of_the_subscription)
                    VALUES (@subId, 2, 1, @cost)";

                        DatabaseHelper.ExecuteNonQuery(sqlPurchase,
                            new SqlParameter("@subId", newId),
                            new SqlParameter("@cost", finalPrice));

                 
                        ShowReceipt(clientId, finalPrice);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

     
        

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}