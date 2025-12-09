using Microsoft.AspNetCore.Mvc;
using ValidationDemo.Models;
using ValidationDemo.Services;
using System.Linq;
namespace ValidationDemo.Controllers
{
    [Route("user")]
    public class UserController : Controller
    {
        private readonly IUserService UserService;

        // Dependency Injection - Inject IUserService instead of DbContext
        public UserController(IUserService userService)
        {
            UserService = userService;
        }

        // GET: /user/register
        [HttpGet("register")]
        public IActionResult Register([FromQuery] string referral = null)
        {
            if (!string.IsNullOrEmpty(referral))
            {
                ViewBag.Referral = $"Referred by: {referral}";
            }

            return View(new UserRegistrationModel());
        }

        // POST: /user/register
        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromForm] UserRegistrationModel model)
        {
            if (ModelState.IsValid)
            {
                // Use service to register user
                var result = await UserService.RegisterUserAsync(model);

                if (!result.Success)
                {
                    ModelState.AddModelError(string.Empty, result.Message);
                    return View(model);
                }

                HttpContext.Session.SetString("Registered", "true");

                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Success", new { id = result.User.Id });
            }

            return View(model);
        }

        // GET: /user/success/{id}
        [HttpGet("success/{id}")]
        public async Task<IActionResult> Success([FromRoute] int id)
        {
            var user = await UserService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            ViewBag.Username = user.Username;
            ViewBag.Email = user.Email;
            return View();
        }

        // GET: /user/list
        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var users = await UserService.GetAllActiveUsersAsync();
            return View(users);
        }

        // GET: /user/details/{id}
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            var user = await UserService.GetUserByIdAsync(id);

            if (user == null || !user.IsActive)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: /user/edit/{id}
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var user = await UserService.GetUserByIdAsync(id);

            if (user == null || !user.IsActive)
            {
                return NotFound();
            }

            // Map UserEntity to EditUserModel
            var editModel = new EditUserModel
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Age = user.Age,
                PhoneNumber = user.PhoneNumber,
                Website = user.Website,
                Gender = user.Gender,
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                SubscribeNewsletter = user.SubscribeNewsletter
            };

            return View(editModel);
        }

        // POST: /user/edit/{id}
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] EditUserModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                // Use service to update user
                var result = await UserService.UpdateUserAsync(model);

                if (!result.Success)
                {
                    ModelState.AddModelError(string.Empty, result.Message);
                    return View(model);
                }

                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction("Details", new { id = result.User.Id });
            }

            return View(model);
        }

        // GET: /user/delete/{id}
        [HttpGet("delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var user = await UserService.GetUserByIdAsync(id);

            if (user == null || !user.IsActive)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: /user/delete/{id}
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            // Use service to delete user
            var result = await UserService.DeleteUserAsync(id);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("List");
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("List");
        }

        // GET: /user/deleted
        [HttpGet("deleted")]
        public async Task<IActionResult> DeletedUsers()
        {
            var deletedUsers = await UserService.GetAllDeletedUsersAsync();
            return View(deletedUsers);
        }

        // POST: /user/restore/{id}
        [HttpPost("restore/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore([FromRoute] int id)
        {
            // Use service to restore user
            var result = await UserService.RestoreUserAsync(id);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
            }
            else
            {
                TempData["SuccessMessage"] = result.Message;
            }

            return RedirectToAction("DeletedUsers");
        }

        /// <summary>
        /// API endpoint for user registration (JSON)
        /// </summary>
        [HttpPost("api/register")]
        public async Task<IActionResult> ApiRegister([FromBody] UserRegistrationModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new
                {
                    success = false,
                    message = "Validation failed",
                    errors = errors
                });
            }

            var result = await UserService.RegisterUserAsync(model);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message,
                data = new
                {
                    id = result.User.Id,
                    username = result.User.Username,
                    email = result.User.Email
                }
            });
        }
    }
}