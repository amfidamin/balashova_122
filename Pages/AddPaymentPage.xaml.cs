using Word = Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _122_Balashova.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPaymentPage.xaml
    /// </summary>
    public partial class AddPaymentPage : Page
    {
        private Payment _currentPayment;
        public AddPaymentPage(Payment selectedPayment)
        {
            InitializeComponent();

            CBCategory.ItemsSource = Balashova_DB_PaymentEntities1.GetContext().Category.ToList();
            CBCategory.DisplayMemberPath = "Name";
            CBUser.ItemsSource = Balashova_DB_PaymentEntities1.GetContext().User.ToList();
            CBUser.DisplayMemberPath = "FIo";

            _currentPayment = selectedPayment;
            if (_currentPayment != null)
            {
                DataContext = _currentPayment;
            }
        }
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(TBPaymentName.Text))
                errors.AppendLine("Укажите назывние!");
            if (string.IsNullOrWhiteSpace(TBDate.Text))
                errors.AppendLine("Укажите дату!");
            if (string.IsNullOrWhiteSpace(TBCount.Text))
                errors.AppendLine("Укажите количество!");
            if (string.IsNullOrWhiteSpace(TBAmount.Text))
                errors.AppendLine("Укажите цену");
            if (string.IsNullOrWhiteSpace(CBUser.Text))
                errors.AppendLine("Укажите клиента!");
            if (string.IsNullOrWhiteSpace(CBCategory.Text))
                errors.AppendLine("Укажите категорию!");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (_currentPayment == null)
            {
                _currentPayment = new Payment();
                _currentPayment.Name = TBPaymentName.Text;
                _currentPayment.Num = Convert.ToInt32(TBCount.Text);
                _currentPayment.Price = Convert.ToInt32(TBAmount.Text);
                _currentPayment.Date = Convert.ToDateTime(TBDate.Text);
                _currentPayment.UserID = (CBUser.SelectedItem as User).ID;
                _currentPayment.CategoryID = (CBCategory.SelectedItem as Category).ID;

                Balashova_DB_PaymentEntities1.GetContext().Payment.Add(_currentPayment);
            }
            else
            {
                try
                {
                    Balashova_DB_PaymentEntities1.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно сохранены!");
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }
        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            TBPaymentName.Text = "";
            TBAmount.Text = "";
            TBCount.Text = "";
            TBDate.Text = "";
            CBUser.SelectedItem = null;
            CBCategory.SelectedItem = null;
        }
    }
}
