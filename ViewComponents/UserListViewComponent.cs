using AuthenticationAPI.Data;
using AuthenticationAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAPI.ViewComponents
{
    public class UserListViewComponent
        (AppDbContext context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var users = await context.Users
                .Include(u => u.Role)
                .Where(u => u.IsActive)
                .Select(u => new UserViewModel
                {
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Company = u.Company,
                    RoleName = u.Role.RoleName,
                    CreatedAt = u.CreatedAt,
                    Email = u.Email,
                    Address = u.Address,
                    PhoneNumber = u.PhoneNumber,
                    IsActive = u.IsActive,
                    CreatedBy = u.CreatedBy,
                })
                .ToListAsync();

            return View(users);
        }
    }
}