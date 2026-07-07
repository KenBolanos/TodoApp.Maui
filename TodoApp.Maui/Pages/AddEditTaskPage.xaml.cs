using Microsoft.VisualBasic;
using TodoApp.Maui.Services;
using TodoApp.Maui.Models;
using TodoApp.Maui.Controls;

namespace TodoApp.Maui.Pages;

public partial class AddEditTaskPage : ContentPage
{
    private readonly ApiService _api = new();
    private readonly TodoTask? _existingTask;
    private readonly bool _isEdit;

    public string PageTitle => _isEdit ? "Edit Task" : "Add Task";

    // Add mode
    public AddEditTaskPage()
    {
        InitializeComponent();
        _isEdit = false;
        dpDueDate.Date = DateTime.Today;
        pkPriority.SelectedIndex = 0;
        BindingContext = this;
    }

    // Edit mode
    public AddEditTaskPage(TodoTask task)
    {
        InitializeComponent();
        _existingTask = task;
        _isEdit = true;
        BindingContext = this;

        txtTaskName.Text = task.TaskName;
        dpDueDate.Date = task.DueDate;
        pkPriority.SelectedItem = task.Priority;
        chkDone.IsChecked = task.Done;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var name = txtTaskName.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Toast.Show("Task name is required.", ToastType.Warning);
            return;
        }

        if (pkPriority.SelectedItem == null)
        {
            Toast.Show("Please select a priority.", ToastType.Warning);
            return;
        }

        var task = new TodoTask
        {
            TaskID = _existingTask?.TaskID ?? 0,
            TaskName = name,
            DueDate = dpDueDate.Date ?? DateTime.Today,
            Priority = pkPriority.SelectedItem.ToString()!,
            Done = chkDone.IsChecked
        };

        try
        {
            if (_isEdit)
                await _api.UpdateTaskAsync(UserSession.UserID, task);
            else
                await _api.AddTaskAsync(UserSession.UserID, task);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            Toast.Show($"Could not save task: {ex.Message}", ToastType.Error);
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}