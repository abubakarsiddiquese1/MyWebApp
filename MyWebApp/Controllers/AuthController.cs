
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;
using MyWebApp.Dto;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {

        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            // Logic for handling login
            return View();
        }
        public IActionResult Registration()
        {
            // Logic for handling registration
            return View();
        }

        public async Task<IActionResult> RegisterUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill all the details";
                return View("Registration");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if(existingUser == null)
            {
                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    Password = dto.Password // In a real application, make sure to hash the password before storing it
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exists.";
                return View("Registration");
            }
            TempData["SuccessMessage"] = "User register successfully";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill all the details";
                return View("Login");
            }

            var isUserExist = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (isUserExist == null)
            {
                ViewBag.ErrorMessage = "User not found";
                return View("Login");
            }
            else
            {
                if (isUserExist.Password == dto.Password) // In a real application, you would compare hashed passwords
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password";
                    return View("Login");
                }
            }
        }
    }
}
