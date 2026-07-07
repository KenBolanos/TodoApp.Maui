using System.Collections.ObjectModel;
using TodoApp.Maui.Services;
using TodoApp.Maui.Models;

namespace TodoApp.Maui.Pages;

public partial class TaskListPage : ContentPage
{
    private readonly ApiService _api = new();
    public ObservableCollection<TodoTask> Tasks { get; set; } = new();

    public TaskListPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasks();
    }

    private int _loadSequence = 0;

    private async Task LoadTasks(string? search = null)
    {
        int currentSequence = ++_loadSequence;

        var tasks = await _api.GetTasksAsync(UserSession.UserID, search);

        if (currentSequence != _loadSequence)
            return;

        Tasks.Clear();
        foreach (var t in tasks) Tasks.Add(t);
    }

    private async void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        await LoadTasks(e.NewTextValue);
    }

    private async void OnToggleDone(object sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is TodoTask task)
        {
            await _api.ToggleTaskAsync(UserSession.UserID, task.TaskID);
            await LoadTasks();
        }
    }

    private async void OnDeleteTask(object sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is TodoTask task)
        {
            bool confirm = await DisplayAlertAsync("Confirm Delete",
                "Are you sure you want to delete this task?", "Yes", "No");
            if (!confirm) return;

            await DisplayAlertAsync("Task Deleted", "Task deleted successfully", "OK");

            await _api.DeleteTaskAsync(UserSession.UserID, task.TaskID);
            await LoadTasks();
        }
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddEditTaskPage());
    }

    private async void OnTaskTapped(object sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is TodoTask task)
        {
            await Navigation.PushAsync(new AddEditTaskPage(task));
        }
    }
}