using System.Text;
using PresenceBL;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresenceUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void LoadStudents()
        {
            dgAllStudents.ItemsSource = new StudentBL().GetAllStudents();
        }

        private void Window_Loded(object sender, RoutedEventArgs e)
        {
            LoadStudents();
        }

        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            AddStudentWindow addWindow = new AddStudentWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadStudents(); // מרענן את הטבלה מיד אחרי שנוספה תלמידה
            }
        }
    }
}