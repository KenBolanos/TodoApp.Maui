namespace TodoApp.Maui.Models
{
    public class TodoTask
    {
        public int TaskID { get; set; }
        public bool Done { get; set; }
        public string TaskName { get; set; } = "";
        public DateTime DueDate { get; set; }
        public string Priority { get; set; } = "";

        // Computed, not sent to/from the API — just for display
        public string DaysRemainingText
        {
            get
            {
                if (Done)
                    return "Completed";

                var days = (DueDate.Date - DateTime.Today).Days;

                if (days < 0)
                    return $"Overdue by {Math.Abs(days)} day{(Math.Abs(days) == 1 ? "" : "s")}";
                if (days == 0)
                    return "Due today";
                if (days == 1)
                    return "Due tomorrow";

                return $"{days} days left";
            }
        }

        public Color DaysRemainingColor
        {
            get
            {
                if (Done) return Colors.Gray;

                var days = (DueDate.Date - DateTime.Today).Days;

                if (days < 0) return Colors.Red;
                if (days <= 1) return Colors.OrangeRed;
                return Colors.DarkGreen;
            }
        }
    }
}
