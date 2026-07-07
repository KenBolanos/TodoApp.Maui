using System;
using System.Collections.Generic;
using System.Text;

namespace TodoApp.Maui.Services
{
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; } = "";
    }
}
