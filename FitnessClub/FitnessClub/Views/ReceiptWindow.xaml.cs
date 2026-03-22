using System;
using System.IO;
using System.Windows;

namespace FitnessClub.Views
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(string clientName, string subscriptionName,
                           string period, decimal amount, string paymentType)
        {
            InitializeComponent();

            txtReceiptNumber.Text = "№ чека: " + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999).ToString();
            txtDate.Text = "Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            txtClient.Text = clientName;
            txtSubscription.Text = subscriptionName;
            txtPeriod.Text = period;
            txtPaymentType.Text = paymentType;
            txtAmount.Text = amount.ToString("C");
            txtCashier.Text = "Кассир: " + (Services.AuthService.CurrentUser?.LastName ?? "Менеджер");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}