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
using System.Windows.Shapes;
using System.Windows;
using TaskPlanner.Cursovaya;

namespace Task_Planner.Cursovaya
{



    public partial class AddTaskWindow : Window
    {
        public TaskBase? CreatedTask { get; private set; }

        public AddTaskWindow()
        {
            InitializeComponent();
            DueDatePicker.SelectedDate = DateTime.Today;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TaskBase task = TaskTypeComboBox.SelectedIndex == 1
                    ? new RecurringTask()
                    : new SimpleTask();

                task.Title = TitleTextBox.Text;
                task.Description = DescriptionTextBox.Text.Trim();
                task.DueDate = DueDatePicker.SelectedDate ?? DateTime.Today;
                task.Priority = PriorityComboBox.SelectedIndex switch
                {
                    0 => TaskPriority.Low,
                    2 => TaskPriority.High,
                    _ => TaskPriority.Medium
                };


                CreatedTask = task;
                DialogResult = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

