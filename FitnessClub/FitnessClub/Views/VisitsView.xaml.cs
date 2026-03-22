using FitnessClub.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;

namespace FitnessClub.Views
{
    public partial class VisitsView : UserControl
    {
        public VisitsView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadVisits("all");
        }

        private void LoadVisits(string filter = "all", string search = "")
        {
            if (dgVisits == null) return;

            try
            {
                string sql = @"
            SELECT 
                p.person_id,
                last_visit.date_of_visit,
                p.last_name + ' ' + p.name as client_name,
                ISNULL(last_visit.visit_type, 'Нет посещений') as visit_type,
                ISNULL(last_visit.gym_name, '—') as gym_name,
                ISNULL(last_visit.coach_name, 'Никогда') as coach_name,
                ISNULL(active_sub.remaining_classes, 0) as remaining_after
            FROM Persons p
            LEFT JOIN (
                SELECT 
                    cv.client_id,
                    cv.date_of_visit,
                    tv.name_types_of_visits as visit_type,
                    g.name_of_gym as gym_name,  -- Вот здесь as gym_name
                    c.last_name + ' ' + c.name as coach_name
                FROM Client_Visits cv
                JOIN (
                    SELECT client_id, MAX(date_of_visit) as max_date
                    FROM Client_Visits
                    GROUP BY client_id
                ) latest ON cv.client_id = latest.client_id AND cv.date_of_visit = latest.max_date
                LEFT JOIN types_of_visits tv ON cv.id_types_of_visits = tv.id_types_of_visits
                LEFT JOIN Gym g ON cv.gym_id = g.gym_id
                LEFT JOIN Persons c ON cv.coach_id = c.person_id
            ) last_visit ON p.person_id = last_visit.client_id
            LEFT JOIN Subscription_Client active_sub ON p.person_id = active_sub.client_id 
                AND active_sub.id_subscription_status = 1
            WHERE p.client_data_id IS NOT NULL  
              AND p.employee_authorization_data_id IS NULL
              AND p.coach_data_id IS NULL";

                if (filter == "today")
                {
                    sql += " AND CAST(last_visit.date_of_visit AS DATE) = CAST(GETDATE() AS DATE)";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    sql += " AND p.last_name LIKE @search";
                }

                sql += " ORDER BY ISNULL(last_visit.date_of_visit, '1900-01-01') DESC, p.last_name";

                DataTable dt;
                if (!string.IsNullOrEmpty(search))
                {
                    var param = new SqlParameter("@search", "%" + search + "%");
                    dt = DatabaseHelper.ExecuteQuery(sql, param);
                }
                else
                {
                    dt = DatabaseHelper.ExecuteQuery(sql);
                }

                if (dt != null)
                {
                    dgVisits.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

       
        private void btnMarkVisit_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно выбора клиента и зала
            MarkVisitWindow window = new MarkVisitWindow();
            if (window.ShowDialog() == true)
            {
                LoadVisits("all");
            }
        }

        private void btnFilterToday_Click(object sender, RoutedEventArgs e)
        {
            LoadVisits("today");
        }

        private void btnFilterAll_Click(object sender, RoutedEventArgs e)
        {
            LoadVisits("all");
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadVisits("all", txtSearch.Text.Trim());
        }
    }
}