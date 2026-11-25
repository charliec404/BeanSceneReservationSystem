namespace BeanSceneReservationSystem.Areas.Admin.ViewModels
{
    public class AdminViewModels
    {
        // Displays a user and their assigned roles.
        public class UserRolesViewModel
        {
            public string UserId { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public IList<string> Roles { get; set; } = new List<string>();
        }

        // Displays all available roles as checkboxes.
        public class EditUserRolesViewModel
        {
            public string UserId { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public IList<RoleCheckBox> Roles { get; set; } = new List<RoleCheckBox>();
        }

        // Represents an individual role checkbox.
        public class RoleCheckBox
        {
            public string RoleName { get; set; } = string.Empty;
            public bool IsSelected { get; set; }
        }
    }
}