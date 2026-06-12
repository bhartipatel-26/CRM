using System.Net;
using System.Net.Mail;
using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault();

                if (role == "Employee")
                    return RedirectToAction("EmployeeDashboard", "Employee");

                // Add other role redirects here

                return RedirectToAction("Index", "Home");
            }



            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Email is required");
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ModelState.AddModelError("", "No user found with this email.");
                return View();
            }

            try
            {
                // ❌ delete old tokens for this user before creating new one
                var oldTokens = _context.UserTokens
                    .Where(t => t.UserId == user.Id &&
                                t.LoginProvider == "ResetPassword" &&
                                t.Name == "PasswordResetToken");

                _context.UserTokens.RemoveRange(oldTokens);
                await _context.SaveChangesAsync();

                // ✅ create new token

                var token = Guid.NewGuid().ToString();
                await _context.UserTokens.AddAsync(new IdentityUserToken<string>
                {
                    UserId = user.Id,
                    LoginProvider = "ResetPassword",
                    Name = "PasswordResetToken",
                    Value = token
                });
                await _context.SaveChangesAsync();


                //var resetLink = Url.Action("ResetPassword", "Login", new { token = token, email = user.Email }, Request.Scheme);
                var tokenData = $"{user.Email}|{token}";
                var encodedToken = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(tokenData));

                var resetLink = Url.Action("ResetPassword", "Login", new { data = encodedToken }, Request.Scheme);

                await SendEmail(email, "Password Reset", $"Click <a href='{resetLink}'>here</a> to reset your password");

                ViewBag.Message = "Password reset link sent to your email.";

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error sending email: " + ex.Message);
            }

            return View(); // ✅ always returns something
        }
        private async Task SendEmail(string toEmail, string subject, string body)
        {
            using (var client = new SmtpClient("smtp.gmail.com", 587))
            {
                client.Credentials = new NetworkCredential("bharti.test.87@gmail.com", "tgiv ucvx abqz qkbg");
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("bharti.test.87@gmail.com", "CRM App"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);
                await client.SendMailAsync(mailMessage);
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> ForgotPassword(string email)
        //{
        //    if (string.IsNullOrEmpty(email))
        //    {
        //        ModelState.AddModelError("", "Email is required");
        //        return View();
        //    }

        //    // If user is logged in, force them to use only their own email
        //    if (User.Identity.IsAuthenticated)
        //    {
        //        var loggedInUser = await _userManager.GetUserAsync(User);
        //        if (loggedInUser.Email != email)
        //        {
        //            ModelState.AddModelError("", "You can only reset the password for your own account.");
        //            return View();
        //        }
        //    }


        //    var user = await _userManager.FindByEmailAsync(email);
        //    if (user == null)
        //    {
        //        ModelState.AddModelError("", "No user found with this email.");
        //        return View();
        //    }

        //    // proceed with generating token + sending mail...
        //    try
        //    {
        //        // delete old tokens
        //        var oldTokens = _context.UserTokens
        //            .Where(t => t.UserId == user.Id &&
        //                        t.LoginProvider == "ResetPassword" &&
        //                        t.Name == "PasswordResetToken");

        //        _context.UserTokens.RemoveRange(oldTokens);
        //        await _context.SaveChangesAsync();

        //        var token = Guid.NewGuid().ToString();
        //        await _context.UserTokens.AddAsync(new IdentityUserToken<string>
        //        {
        //            UserId = user.Id,
        //            LoginProvider = "ResetPassword",
        //            Name = "PasswordResetToken",
        //            Value = token
        //        });
        //        await _context.SaveChangesAsync();

        //        var tokenData = $"{user.Email}|{token}";
        //        var encodedToken = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(tokenData));

        //        var resetLink = Url.Action("ResetPassword", "Login", new { data = encodedToken }, Request.Scheme);

        //        await SendEmail(email, "Password Reset", $"Click <a href='{resetLink}'>here</a> to reset your password");

        //        ViewBag.Message = "Password reset link sent to your email.";
        //    }
        //    catch (Exception ex)
        //    {
        //        ModelState.AddModelError("", "Error sending email: " + ex.Message);
        //    }

        //    return View();
        //}
        //private async Task SendEmail(string toEmail, string subject, string body)
        //{
        //    using (var client = new SmtpClient("smtp.gmail.com", 587))
        //    {
        //        client.Credentials = new NetworkCredential("bharti.test.87@gmail.com", "tgiv ucvx abqz qkbg");
        //        client.EnableSsl = true;
        //        client.DeliveryMethod = SmtpDeliveryMethod.Network;

        //        var mailMessage = new MailMessage
        //        {
        //            From = new MailAddress("bharti.test.87@gmail.com", "CRM App"),
        //            Subject = subject,
        //            Body = body,
        //            IsBodyHtml = true
        //        };

        //        mailMessage.To.Add(toEmail);
        //        await client.SendMailAsync(mailMessage);
        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string data)
        {
            // Decode
            var decodedBytes = Convert.FromBase64String(data);
            var decodedData = System.Text.Encoding.UTF8.GetString(decodedBytes);

            var parts = decodedData.Split('|');
            if (parts.Length != 2) return RedirectToAction("Login");

            var email = parts[0];
            var token = parts[1];

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return RedirectToAction("Login");

            var storedToken = await _context.UserTokens
                .Where(t => t.UserId == user.Id &&
                            t.LoginProvider == "ResetPassword" &&
                            t.Name == "PasswordResetToken")
                .FirstOrDefaultAsync();

            if (storedToken == null) return RedirectToAction("Login");

            ViewBag.Token = token;
            return View(new Login { Email = email });
        }
       
        [HttpPost]
        public async Task<IActionResult> ResetPassword(string Email, string Token, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                TempData["Error"] = "Password and Confirm Password do not match.";
                return View(new Login { Email = Email });
            }

            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null) return RedirectToAction("Login");

            var storedToken = await _context.UserTokens
                .Where(t => t.UserId == user.Id &&
                            t.LoginProvider == "ResetPassword" &&
                            t.Name == "PasswordResetToken")
                .FirstOrDefaultAsync();

            // ✅ Validate token
            if (storedToken == null || storedToken.Value != Token)
            {
                TempData["Error"] = "Invalid or expired reset token.";
                return RedirectToAction("Login");
            }

            // ✅ Update password hash directly
            var hashedPassword = _userManager.PasswordHasher.HashPassword(user, Password);
            user.PasswordHash = hashedPassword;
            _context.Update(user);

            // ✅ Remove token so it cannot be reused
            _context.UserTokens.Remove(storedToken);

            await _context.SaveChangesAsync();

            TempData["Message"] = "Password changed successfully. Please login with your new password.";
            return RedirectToAction("Login");
        }

    }
}
