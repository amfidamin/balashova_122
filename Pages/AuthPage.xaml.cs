using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace _122_Balashova.Pages
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private int failedAttempts = 0;
        private static string GetHash(string password) 
        {
            using (var hash = SHA1.Create())
            {
                return
                string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x =>
                x.ToString("X2")));
            }
        }
       
        public AuthPage()
        {
            InitializeComponent();
        }
        private void CaptchaSwitch()
        {
            if (CaptchaGrid.Visibility == Visibility.Collapsed)
            {
                MainGrid.Visibility = Visibility.Collapsed;
                CaptchaGrid.Visibility = Visibility.Visible;
                Controls_StackPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                MainGrid.Visibility = Visibility.Visible;
                CaptchaGrid.Visibility = Visibility.Collapsed;
                Controls_StackPanel.Visibility = Visibility.Visible;
            }
        }
        private void CaptchaChange()

        {
            String allowchar = " ";
            allowchar = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
            allowchar += "a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,y,z";
            allowchar += "1,2,3,4,5,6,7,8,9,0";
            char[] a = { ',' };
            String[] ar = allowchar.Split(a);
            String pwd = "";
            string temp = "";
            Random r = new Random();

            for (int i = 0; i < 6; i++)
            {
                temp = ar[(r.Next(0, ar.Length))];
                pwd += temp;
            }
            captcha.Text = pwd;
        }
        private void Enter_Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTextBox.Text) ||
                string.IsNullOrEmpty(PwdBox.Password))
            {
                MessageBox.Show("Введите логин или пароль");
                return;
            }
            string hashedPassword = GetHash(PwdBox.Password);

            using (var db = new Balashova_DB_PaymentEntities1())
            {
                var user = db.User
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Login == LoginTextBox.Text &&
                    u.Password == hashedPassword);

                if (user == null)
                {
                    MessageBox.Show("Пользователь с такими данными не найден!");
                    failedAttempts++;
                    if (failedAttempts >= 3)
                    {
                        CaptchaSwitch();
                        CaptchaChange();
                    }
                    return;
                }
                else
                {
                    switch (user.Role)
                    {
                        case "User":
                            NavigationService?.Navigate(new UserPage());
                            break;
                        case "Admin":
                            NavigationService?.Navigate(new AdminPage());
                            break;
                    }
                }
            }
        } 

        private void ChangeType_Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegPage());
        }

        private void ChangePassword_Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePwdPage());
        }

        private void SubmitCaptcha_Button_Click(object sender, RoutedEventArgs e)
        {
            if (captchaInput.Text != captcha.Text)
            {
                MessageBox.Show("Неверно введена капча", "Ошибка");
                CaptchaChange();
            }
            else
            {
                CaptchaSwitch();
                failedAttempts = 0;
            }
        }
        private void textBox_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Copy ||
            e.Command == ApplicationCommands.Cut ||
            e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }
    }
}
