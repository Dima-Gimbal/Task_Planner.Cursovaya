using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Task_Planner.Cursovaya
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private const string DataFilePath = "tasks.json";
        private readonly List<TaskBase> _tasks = new();
        private readonly TaskStorageService _storage = new();

        public MainWindow()
        {
            InitializeComponent();
            RefreshTaskList();
        }

        private void RefreshTaskList()
        {
            if (TasksListView is null)
                return;

            IEnumerable<TaskBase> query = _tasks;

            if (StatusFilterComboBox.SelectedIndex == 1)
                query = query.Where(t => !t.IsCompleted);
            else if (StatusFilterComboBox.SelectedIndex == 2)
                query = query.Where(t => t.IsCompleted);

            query = SortComboBox.SelectedIndex == 1
                ? query.OrderByDescending(t => t.Priority)
                : query.OrderBy(t => t.DueDate);


            TasksListView.ItemsSource = query.ToList();
        }

        private void FilterOrSort_Changed(object sender, SelectionChangedEventArgs e) => RefreshTaskList();

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddTaskWindow { Owner = this };
            if (dialog.ShowDialog() == true && dialog.CreatedTask is not null)
            {
                _tasks.Add(dialog.CreatedTask);
                RefreshTaskList();
            }

        }
        private void TasksListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TasksListView.SelectedItem is not TaskBase selected)
                return;

            var dialog = new AddTaskWindow(selected) { Owner = this };
            if (dialog.ShowDialog() == true)
                RefreshTaskList();
        }

        private void ToggleStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is not TaskBase selected)
                return;

            selected.ToggleStatus();
            RefreshTaskList();
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is not TaskBase selected)
                return;

            _tasks.Remove(selected);
            RefreshTaskList();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _storage.Save(DataFilePath, _tasks);
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _tasks.Clear();
                _tasks.AddRange(_storage.Load(DataFilePath));
                RefreshTaskList();
            }
            catch (JsonException)
            {
                MessageBox.Show("Файл tasks.json повреждён.", "Ошибка загрузки",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }   


}
