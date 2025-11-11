using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Interaction logic for RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
            RoleCmbBox.SelectedIndex = 0;
        }

        private static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>
                x.ToString("X2")));
            }
        }

        private void ChangeType_Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AuthPage());
        }

        private void Enter_Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTextBox.Text) ||
                string.IsNullOrEmpty(FIOTextBox.Text) || string.IsNullOrEmpty(PwdBox.Password) ||
                string.IsNullOrEmpty(PwdRepeatBox.Password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (var db = new Balashova_DB_PaymentEntities1())
            {
                var user = db.User
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Login == LoginTextBox.Text);

                if (user != null)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!");
                    return;
                }

                if (PwdBox.Password.Length >= 8)
                {
                    bool en = true;
                    bool number = false;

                    for (int i = 0; i < PwdBox.Password.Length; i++)
                    {
                        if (PwdBox.Password[i] >= '0' && PwdBox.Password[i] <= '9') number =
                        true;
                        else if (!((PwdBox.Password[i] >= 'A' && PwdBox.Password[i] <=
                        'Z') || (PwdBox.Password[i] >= 'a' && PwdBox.Password[i] <= 'z'))) en =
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
                        if (PwdBox.Password != PwdRepeatBox.Password)
                        {
                            MessageBox.Show("Пароли не совпадают!");
                            return;
                        }
                        else
                        {
                            User userObject = new User
                            {
                                FIo = FIOTextBox.Text,
                                Login = LoginTextBox.Text,
                                Password = GetHash(PwdBox.Password),

                                Role = RoleCmbBox.Text
                            };
                            db.User.Add(userObject);
                            db.SaveChanges();
                            MessageBox.Show("Пользователь успешно зарегистрирован!");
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
}
