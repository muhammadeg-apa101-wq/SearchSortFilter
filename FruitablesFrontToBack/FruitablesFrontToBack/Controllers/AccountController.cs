using FruitablesFrontToBack.Enums;
using FruitablesFrontToBack.Models;
using FruitablesFrontToBack.Services.Interfaces;
using FruitablesFrontToBack.ViewModels.AccountVMs;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MimeKit.Text;

namespace FruitablesFrontToBack.Controllers
{
    public class AccountController : Controller
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IFileService fileService, IEmailService emailService, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _fileService = fileService;
            _emailService = emailService;
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            AppUser newUser = new()
            {
                Name = request.Name,
                Surname = request.Surname,
                UserName = request.Username,
                Email = request.Email
            };

            IdentityResult result = await _userManager.CreateAsync(newUser, request.Password);


            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(request);
            }

            await _userManager.AddToRoleAsync(newUser, Roles.SuperAdmin.ToString());

            string token = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);

            string confirmationLink = Url.Action("ConfirmEmail", "Account", new { userId = newUser.Id, token }, Request.Scheme);

            string emailBody = await _fileService.ReadFile("wwwroot/template/verify.html");

            emailBody = emailBody.Replace("{{link}}", confirmationLink);
            emailBody = emailBody.Replace("{{name}}", newUser.Name);
            emailBody = emailBody.Replace("{{surname}}", newUser.Surname);

            _emailService.SendEmail(newUser.Email, "emaili tesdiqle celd sekilde", emailBody);


            return RedirectToAction("ConfirmEmailInfo", "Account");
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }


            AppUser? user = await _userManager.FindByNameAsync(request.UsernameOrEmail);

            user ??= await _userManager.FindByEmailAsync(request.UsernameOrEmail);


            if (user == null)
            {
                ModelState.AddModelError("", "Username or password is incorrect");
                return View(request);
            }


            Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(user, request.Password, false, false);


            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Username or password is incorrect");
                return View(request);
            }
            else 
            {
               await _signInManager.SignInAsync(user, false);
            }
                return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ConfirmEmailInfo()
        {
            return View();
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
           AppUser appUser = await _userManager.FindByIdAsync(userId);

            if(appUser == null) return NotFound();

            IdentityResult result = await _userManager.ConfirmEmailAsync(appUser, token);

            if(!result.Succeeded) return BadRequest();


            return RedirectToAction("Login", "Account");
        }

        public async Task<IActionResult> CreateRoles() 
        {

            foreach (var role in Enum.GetValues<Roles>()) 
            {
                if (!await _roleManager.RoleExistsAsync(role.ToString()))
                {
                    await _roleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
                }
                else 
                {
                return Json($"Role {role} already exists");
                }
            }
                
            return Json("Role sucessfully created");
        }
    }
}
