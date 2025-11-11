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
    /// Interaction logic for UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        public UserPage()
        {
            InitializeComponent();
            var currentUsers = Balashova_DB_PaymentEntities1.GetContext().User.ToList();
            ListUser.ItemsSource = currentUsers;
        }
        private void fioFilterTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateUsers();
        }
        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUsers();
        }
        private void onlyAdminCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }
        private void onlyAdminCheckBox_Unchecked(object sender, RoutedEventArgs
        e)
        {
            UpdateUsers();
        }
        private void UpdateUsers()
        {
            if (!IsInitialized)
            {
                return;
            }
            try
            {
                List<User> currentUsers = Balashova_DB_PaymentEntities1.GetContext().User.ToList();
                //Филтрация по фамилии
                if (!string.IsNullOrWhiteSpace(FIOFilterTextBox.Text))
                {
                    currentUsers = currentUsers.Where(x =>
                    x.FIo.ToLower().Contains(FIOFilterTextBox.Text.ToLower())).ToList();
                }
                //Фильтрация по роли
                if (onlyAdminCheckBox.IsChecked.Value)
                {

                    currentUsers = currentUsers.Where(x => x.Role ==
                    "Admin").ToList();
                }
                //Фильтрация по убыванию/возрастанию
                ListUser.ItemsSource = (sortComboBox.SelectedIndex == 0) ?
                currentUsers.OrderBy(x => x.FIo).ToList() : currentUsers.OrderByDescending(x =>
                x.FIo).ToList();
            }
            catch (Exception)
            {
            }
        }
    }
}

