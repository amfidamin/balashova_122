using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _122_Balashova.Pages
{
    /// <summary>
    /// Логика взаимодействия для ChanegPwdPage.xaml
    /// </summary>
    public partial class ChangePwdPage : Page
    {
        private static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>
                x.ToString("X2")));
            }
        }
        public ChangePwdPage()
        {
            InitializeComponent();
        }

        private void Exit_Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void Save_Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(OldPwdBox.Password) ||
                    string.IsNullOrEmpty(NewPwdBox.Password) ||
                    string.IsNullOrEmpty(NewRepeatPwdBox.Password) ||
                    string.IsNullOrEmpty(LoginTextBox.Text))
            {
                MessageBox.Show("Все поля обязательны к заполнению!");
                return;
            }

            string hashedPass = GetHash(OldPwdBox.Password);
            var user = Balashova_DB_PaymentEntities1.GetContext().User
            .FirstOrDefault(u => u.Login == LoginTextBox.Text && u.Password ==
            hashedPass);

            if (user == null)
            {
                MessageBox.Show("Текущий пароль/Логин неверный!");
                return;
            }

            if (NewPwdBox.Password.Length >= 8)
            {
                bool en = true;
                bool number = false;

                for (int i = 0; i < NewPwdBox.Password.Length; i++)
                {
                    if (NewPwdBox.Password[i] >= '0' && NewPwdBox.Password[i] <= '9') number =
                    true;
                    else if (!((NewPwdBox.Password[i] >= 'A' && NewPwdBox.Password[i] <=
                    'Z') || (NewPwdBox.Password[i] >= 'a' && NewPwdBox.Password[i] <= 'z'))) en =
                    false;
                }

                if (!en)
                {
                    MessageBox.Show("Используйте только английскую расскладку!");
                    return;
                }
                else if (!number)
                {
                    MessageBox.Show("Добавьте хотябы одну цифру!");
                    return;
                }
                else if (en && number)
                {
                    if (NewPwdBox.Password != NewPwdBox.Password)
                    {
                        MessageBox.Show("Пароли не совпадают!");
                        return;
                    }
                    else
                    {
                        user.Password = GetHash(NewPwdBox.Password);
                        Balashova_DB_PaymentEntities1.GetContext().SaveChanges();
                        MessageBox.Show("Пароль успешно изменен!");
                        NavigationService?.GoBack();
                    }
                }
            }
            else
            {
                MessageBox.Show("Пароль слишком короткий, должно быть минимум 8 символов!");
                return;
            }
        }
    }
}
