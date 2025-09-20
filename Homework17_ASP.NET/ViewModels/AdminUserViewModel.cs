using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace MySocialApp.Models.ViewModels
{
    public class AdminUserViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool LockoutEnabled { get; set; }
        public bool IsLocked { get; set; }
        public IList<string> Roles { get; set; } 
    }
}
