using Microsoft.AspNetCore.Identity;
using BeanSceneReservationSystem.Models;

namespace BeanSceneReservationSystem.Data
{
    public class ApplicationUser : IdentityUser
    {
        public Customer? Customer { get; set; }
    }
}