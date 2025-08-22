using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp11
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            CPost.ItemsSource = new List<string> {"Программист","Менеджер","Строитель"};
            CCity.ItemsSource = new List<string> { "Чита", "Москва", "Владивосток" };
            СStreet.ItemsSource = new List<string> { "Пушкина", "Бабушкина", "Рабочая" };
        }

        private bool NotNull() 
        {
            if (string.IsNullOrEmpty(CPost.Text) && string.IsNullOrEmpty(CCity.Text) && string.IsNullOrEmpty(СStreet.Text))
            {
                return true;
            }
            else { return false; }
        }
        
        private void Button_Click(object sender, RoutedEventArgs e)
        {

            LisB.Items.Add(Surname.Text);
            
            string path = @"C:\Users\Wizard\Documents\Text.txt";
            if (!NotNull()) 
            {
                int.TryParse(Salary.Text, out int result);
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("Фамилия: " + Surname.Text);
                    writer.WriteLine("Зарплата: " + result);
                    writer.WriteLine("Должность: " + CPost.Text);
                    writer.WriteLine("Город: " + CCity.Text);
                    writer.WriteLine("Улица: " + СStreet.Text);
                    writer.WriteLine("Дом: " + House.Text);
                }
            }
            else 
            {
                MessageBox.Show("В поле: Должность, Город, Улица, пусто");
            }
            
        }
    }
}
