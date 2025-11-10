using AuthenticationAPI.Data;
using AuthenticationAPI.Models;
using AuthenticationAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AuthenticationAPI.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class UserManagementController
        (AppDbContext context, 
        ILogger<UserManagementController> logger) : Controller
    {
        private string GetCurrentUsername()
        {
            return User.Identity?.Name ?? "system";
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var users = await context.Users
                    .Include(u => u.Role)
                    .Select(u => new UserViewModel
                    {
                        Id = u.Id,
                        Username = u.Username,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        PhoneNumber = u.PhoneNumber,
                        Company = u.Company,
                        Address = u.Address,
                        RoleId = u.RoleId,
                        RoleName = u.Role.RoleName,
                        CreatedAt = u.CreatedAt,
                        CreatedBy = u.CreatedBy,
                        ModifiedOn = u.ModifiedOn,
                        LastPasswordChanged = u.LastPasswordChanged,
                        IsActive = u.IsActive
                    })
                    .ToListAsync();

                return View(users);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while fetching users");
                return Problem("Error occurred while fetching users");
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                ViewBag.Roles = await context.Roles
                    .Where(r => r.IsActive)
                    .ToListAsync();

                return View(new UserCreateViewModel());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while preparing create user form");
                return Problem("Error occurred while preparing create user form");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var userExists = await context.Users.AnyAsync(u => u.Username == model.Username);
                    if (userExists)
                    {
                        ModelState.AddModelError("Username", "Username already exists");
                    }
                    else
                    {
                        var currentUser = GetCurrentUsername();
                        
                        var user = new User
                        {
                            Username = model.Username,
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Email = model.Email,
                            PhoneNumber = model.PhoneNumber,
                            Company = model.Company,
                            Address = model.Address,
                            RoleId = model.RoleId,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = currentUser, // Set CreatedBy to current admin's username
                            LastPasswordChanged = DateTime.UtcNow,
                            IsActive = true
                        };

                        context.Users.Add(user);
                        await context.SaveChangesAsync();
                        logger.LogInformation("User {Username} created by admin {AdminUsername}", user.Username, currentUser);
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while creating user");
                ModelState.AddModelError("", "Error occurred while creating user");
            }

            ViewBag.Roles = await context.Roles
                .Where(r => r.IsActive)
                .ToListAsync();

            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var user = await context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    logger.LogWarning("User with ID {UserId} not found", id);
                    return NotFound();
                }

                ViewBag.Roles = await context.Roles
                    .Where(r => r.IsActive)
                    .ToListAsync();

                var model = new UserEditViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Company = user.Company,
                    Address = user.Address,
                    RoleId = user.RoleId,
                    IsActive = user.IsActive
                };

                return View(model);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while preparing edit form for user {UserId}", id);
                return Problem("Error occurred while preparing edit form");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserEditViewModel model)
        {
            if (id != model.Id)
            {
                logger.LogWarning("ID mismatch in Edit - Route ID: {RouteId}, Model ID: {ModelId}", id, model.Id);
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    var user = await context.Users.FindAsync(id);
                    if (user == null)
                    {
                        logger.LogWarning("User with ID {UserId} not found for updating", id);
                        return NotFound();
                    }

                    var currentUser = GetCurrentUsername();

                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Email = model.Email;
                    user.PhoneNumber = model.PhoneNumber;
                    user.Company = model.Company;
                    user.Address = model.Address;
                    user.RoleId = model.RoleId;
                    user.IsActive = model.IsActive;
                    user.ModifiedOn = DateTime.UtcNow;
                    user.ModifiedBy = currentUser; // Set ModifiedBy to current admin's username

                    context.Update(user);
                    await context.SaveChangesAsync();
                    logger.LogInformation("User {UserId} updated by admin {AdminUsername}", id, currentUser);
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateConcurrencyException ex)
            {
                logger.LogError(ex, "Concurrency error while updating user {UserId}", id);
                if (!await context.Users.AnyAsync(u => u.Id == id))
                    return NotFound();
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while updating user {UserId}", id);
                ModelState.AddModelError("", "Error occurred while updating user");
            }

            ViewBag.Roles = await context.Roles
                .Where(r => r.IsActive)
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = await context.Users.FindAsync(id);
                if (user == null)
                {
                    logger.LogWarning("User with ID {UserId} not found for deletion", id);
                    return NotFound();
                }

                var currentUser = GetCurrentUsername();
                user.ModifiedBy = currentUser;
                user.ModifiedOn = DateTime.UtcNow;
                user.IsActive = false;

                await context.SaveChangesAsync();
                logger.LogInformation("User {UserId} deleted by admin {AdminUsername}", id, currentUser);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while deleting user {UserId}", id);
                TempData["Error"] = "Failed to delete user";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}