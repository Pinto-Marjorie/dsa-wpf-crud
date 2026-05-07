using System;
using System.Collections.Generic;
using System.IO.Packaging;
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

namespace Employees__Pinto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Employee> Employees { get; }
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Title { get; set; }
            public string Department { get; set; }
            public decimal Salary { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();
            // Initialized data 
            Employees = new List<Employee>()
            {

            };
            this.DataContext = this;
           
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void myDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void AddButton(object sender, RoutedEventArgs e)
        {
            try
            {
                if (id.Text != "" && Name.Text != "" && Title.Text != "" && Department.Text != "" && Salary.Text != "")
                {
                    Employees.Add(new Employee
                    {
                        Id = int.Parse(id.Text),
                        Name = Name.Text,
                        Title = Title.Text,
                        Department = Department.Text,
                        Salary = decimal.Parse(Salary.Text)

                    });
                    myDataGrid.Items.Refresh();
                    //empty the textboxes after adding
                    id.Text = "";
                    Name.Text = "";
                    Title.Text = "";
                    Department.Text = "";
                    Salary.Text = "";
                                         
                }
                else
                    MessageBox.Show("Please fill in all fields correctly.");
                { 

                
                }
            }
            catch {
                MessageBox.Show("Please fill in all fields correctly.");
            }
            this.DataContext = this;
        }



        private void TextBox_Title(object sender, TextChangedEventArgs e)
        {

        }

        private void RemoveButton(object sender, RoutedEventArgs e)
        {
            Employee selectedEmployee = myDataGrid.SelectedItem as Employee;
            if (selectedEmployee != null)
            {
                Employees.Remove(selectedEmployee);
                myDataGrid.Items.Refresh();
                MessageBox.Show("Successfully removed.");
            }
            else
            {
                MessageBox.Show("Please select an employee to remove.");
            }
            this.DataContext = this;



        }

        private void Id_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void id_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void Name_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ClearButton(object sender, RoutedEventArgs e)
        {
            id.Clear();
            Name.Clear();
            Title.Clear();
            Department.Clear();
            Salary.Clear();
        }

        private void UpdateButton(object sender, RoutedEventArgs e)
        {

        }
    }
}
