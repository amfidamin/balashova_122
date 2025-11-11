using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace _122_Balashova.Pages
{
    /// <summary>
    /// Interaction logic for AddUserPage.xaml
    /// </summary>
    public partial class AddUserPage : Page
    {
        private User _currentUser;
        private static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>
                x.ToString("X2")));
            }
        }
        public AddUserPage(User selectedUser)
        {
            InitializeComponent();
            _currentUser = selectedUser;
            if (_currentUser != null)
            {
                DataContext = _currentUser;
            }
        }
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(TBLogin.Text))
                errors.AppendLine("Укажите логин!");
            if (string.IsNullOrWhiteSpace(TBPass.Text))
                errors.AppendLine("Укажите пароль!");
            if (_currentUser == null && cmbRole.Text == "")
                errors.AppendLine("Выберите роль!");
            if (string.IsNullOrWhiteSpace(TBFio.Text))
                errors.AppendLine("Укажите ФИО");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (_currentUser == null) 
            { 
                _currentUser = new User();
                _currentUser.Login = TBLogin.Text;
                _currentUser.Password = GetHash(TBPass.Text);
                _currentUser.Role = cmbRole.Text;
                _currentUser.FIo = TBFio.Text;
                _currentUser.Photo = null;
                Balashova_DB_PaymentEntities1.GetContext().User.Add(_currentUser);
            }
            else 
            {
                try
                {
                    if (cmbRole.Text != "")
                    {
                        _currentUser.Role = cmbRole.Text;
                    }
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
            TBLogin.Text = "";
            TBPass.Text = "";
            cmbRole.Items.Clear();
            TBFio.Text = "";
            TBPhoto.Text = "";

        }
    }
}
