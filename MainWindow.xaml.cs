using _122_Balashova.Pages;
using System;
using System.Windows;
using System.Windows.Navigation;

namespace _122_Balashova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool isLightTheme = true;
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
            MainFrame.Navigate(new AuthPage());
            this.Loaded += ThemeChanged;
            ChangeTheme_Button.Click += ThemeChanged;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.IsEnabled = true;
            timer.Tick += (o, t) => {
                DateTimeNow.Text = DateTime.Now.ToString();
            };
            timer.Start();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите закрыть окно?", "Message",
                MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.No)
                e.Cancel = true;
            else
                e.Cancel = false;
        }
        private void ChangeTheme_Button_Click(object sender, RoutedEventArgs e)
        {
            isLightTheme = !isLightTheme;
        }

        private void ThemeChanged(object sender, RoutedEventArgs e)
        {
            Uri uri;
            if (isLightTheme)
            {
                uri = new Uri("DictionaryLight.xaml", UriKind.Relative);
                ChangeTheme_Button.Content = "Текущаяя тема: светлая";
            }
            else 
            {
                uri = new Uri("DictionaryDark.xaml", UriKind.Relative);
                ChangeTheme_Button.Content = "Текущаяя тема: темная";
            }
            ResourceDictionary resourceDictionary = Application.LoadComponent(uri) as ResourceDictionary;
            Application.Current.Resources.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);
        }

        private void Back_Button_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.GoBack();
        }
    }
}
