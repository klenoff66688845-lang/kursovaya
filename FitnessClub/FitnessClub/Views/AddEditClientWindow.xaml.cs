using FitnessClub.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FitnessClub.Views
{
    public partial class AddEditClientWindow : Window
    {
        private int? _clientId = null;
        private byte[] _photoData = null;

        public AddEditClientWindow(int? clientId = null)
        {
            InitializeComponent();
            _clientId = clientId;

            if (_clientId.HasValue)
            {
                txtTitle.Text = "Редактирование клиента";
                LoadClientData();
            }
        }

        private void btnLoadPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png",
                Title = "Выберите фото клиента"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _photoData = File.ReadAllBytes(openFileDialog.FileName);

                    using (MemoryStream ms = new MemoryStream(_photoData))
                    {
                        BitmapImage image = new BitmapImage();
                        image.BeginInit();
                        image.StreamSource = ms;
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.EndInit();
                        imgPhoto.Source = image;
                    }

                    MessageBox.Show("Фото загружено!", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото: {ex.Message}", "Ошибка");
                }
            }
        }

        private void LoadClientData()
        {
            try
            {
                string sql = @"
            SELECT p.*, g.name_gender 
            FROM Persons p 
            JOIN Gender g ON p.gender_id = g.gender_id 
            WHERE p.person_id = @id";

                var param = new SqlParameter("@id", _clientId.Value);
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtLastName.Text = row["last_name"].ToString();
                    txtFirstName.Text = row["name"].ToString();
                    txtPatronymic.Text = row["patronymic"].ToString();
                    txtPhone.Text = row["phone_number"].ToString();

                    
                    if (row["date_of_birth"] != DBNull.Value)
                        dpBirthDate.SelectedDate = Convert.ToDateTime(row["date_of_birth"]);

                    txtTelegram.Text = row["user_telegram"]?.ToString();

                    string gender = row["name_gender"].ToString();
                    cbGender.SelectedIndex = gender == "Мужской" ? 0 : 1;

                    
                    if (row["photo_of_the_person"] != DBNull.Value)
                    {
                        _photoData = (byte[])row["photo_of_the_person"];
                        using (MemoryStream ms = new MemoryStream(_photoData))
                        {
                            BitmapImage image = new BitmapImage();
                            image.BeginInit();
                            image.StreamSource = ms;
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.EndInit();
                            imgPhoto.Source = image;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных клиента: {ex.Message}", "Ошибка");
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                dpBirthDate.SelectedDate == null ||
                cbGender.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Телефон, Дата рождения, Пол)!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int genderId = cbGender.SelectedIndex == 0 ? 1 : 2;

                if (_clientId.HasValue)
                {
                    // ОБНОВЛЕНИЕ существующего клиента
                    string sql = @"
                UPDATE Persons SET 
                    last_name = @lastName,
                    name = @firstName,
                    patronymic = @patronymic,
                    phone_number = @phone,
                    date_of_birth = @birthDate,
                    gender_id = @genderId,
                    user_telegram = @telegram,
                    photo_of_the_person = @photo
                WHERE person_id = @id";

                    var parameters = new[]
                    {
                new SqlParameter("@lastName", txtLastName.Text.Trim()),
                new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                new SqlParameter("@patronymic", txtPatronymic.Text.Trim()),
                new SqlParameter("@phone", txtPhone.Text.Trim()),
                new SqlParameter("@birthDate", dpBirthDate.SelectedDate.Value),
                new SqlParameter("@genderId", genderId),
                new SqlParameter("@telegram", txtTelegram.Text.Trim()),
                new SqlParameter("@photo", _photoData ?? (object)DBNull.Value),
                new SqlParameter("@id", _clientId.Value)
            };

                    DatabaseHelper.ExecuteNonQuery(sql, parameters);
                    MessageBox.Show("Клиент успешно обновлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // СОЗДАНИЕ нового клиента
                    string sqlClientData = "INSERT INTO Client_data (client_registration_date) VALUES (GETDATE()); SELECT SCOPE_IDENTITY();";
                    object result = DatabaseHelper.ExecuteScalar(sqlClientData);

                    if (result == null)
                    {
                        MessageBox.Show("Ошибка создания данных клиента!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    int clientDataId = Convert.ToInt32(result);

                    string sqlPerson = @"
                INSERT INTO Persons (
                    client_data_id, gender_id, name, last_name, patronymic, 
                    phone_number, date_of_birth, user_telegram, photo_of_the_person
                ) VALUES (
                    @clientDataId, @genderId, @firstName, @lastName, @patronymic,
                    @phone, @birthDate, @telegram, @photo
                )";

                    var parameters = new[]
                    {
                new SqlParameter("@clientDataId", clientDataId),
                new SqlParameter("@genderId", genderId),
                new SqlParameter("@firstName", txtFirstName.Text.Trim()),
                new SqlParameter("@lastName", txtLastName.Text.Trim()),
                new SqlParameter("@patronymic", txtPatronymic.Text.Trim()),
                new SqlParameter("@phone", txtPhone.Text.Trim()),
                new SqlParameter("@birthDate", dpBirthDate.SelectedDate.Value),
                new SqlParameter("@telegram", txtTelegram.Text.Trim()),
                new SqlParameter("@photo", _photoData ?? (object)DBNull.Value)
            };

                    DatabaseHelper.ExecuteNonQuery(sqlPerson, parameters);
                    MessageBox.Show("Клиент успешно добавлен!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных:\n{sqlEx.Message}", "Ошибка SQL",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException fmtEx)
            {
                MessageBox.Show($"Ошибка формата данных:\nПроверьте правильность заполнения полей.\n{fmtEx.Message}",
                    "Ошибка формата", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}