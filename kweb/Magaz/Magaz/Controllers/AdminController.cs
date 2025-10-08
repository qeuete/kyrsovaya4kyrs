using Magaz.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Magaz.Controllers
{
    [Route("Admin/[action]")]
    public class AdminController : Controller
    {
        private readonly CategoryApiService _categoryApiService;
        private readonly ProductApiService _productApiService;
        private readonly UserApiService _userApiService;
        private readonly RoleApiService _roleApiService;
        private readonly TehnicalShopContext _context;


        public AdminController(
     TehnicalShopContext context,
     CategoryApiService categoryApiService,
     ProductApiService productApiService,
     UserApiService userApiService,
     RoleApiService roleApiService)
        {
            _context = context;
            _categoryApiService = categoryApiService;
            _productApiService = productApiService;
            _userApiService = userApiService;
            _roleApiService = roleApiService;
        }


        public IActionResult Management() => View();

        // ========== CATEGORIES ==========
        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryApiService.GetCategoriesAsync();
            return View(categories);
        }

        public IActionResult CreateCategory() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            var allCategories = await _categoryApiService.GetCategoriesAsync();
            if (allCategories.Any(c => c.NameCategory.Trim().ToLower() == category.NameCategory.Trim().ToLower()))
            {
                ModelState.AddModelError("NameCategory", "Категория с таким названием уже существует.");
            }

            if (ModelState.IsValid)
            {
                if (await _categoryApiService.CreateCategoryAsync(category))
                    return RedirectToAction(nameof(Categories));

                ModelState.AddModelError("", "Ошибка при создании категории.");
            }

            return View(category);
        }

        public async Task<IActionResult> EditCategory(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryApiService.GetCategoryAsync(id.Value);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category category)
        {
            if (id != category.IdCategory) return NotFound();

            var allCategories = await _categoryApiService.GetCategoriesAsync();
            if (allCategories.Any(c =>
                    c.IdCategory != id &&
                    c.NameCategory.Trim().ToLower() == category.NameCategory.Trim().ToLower()))
            {
                ModelState.AddModelError("NameCategory", "Категория с таким названием уже существует.");
            }

            if (ModelState.IsValid)
            {
                if (await _categoryApiService.UpdateCategoryAsync(id, category))
                    return RedirectToAction(nameof(Categories));

                ModelState.AddModelError("", "Ошибка при обновлении категории.");
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var products = await _productApiService.GetProductsByCategoryIdAsync(id);
            if (products.Any())
            {
                ModelState.AddModelError("", "Нельзя удалить категорию, пока к ней привязаны товары.");
                var categories = await _categoryApiService.GetCategoriesAsync();
                return View("Categories", categories);
            }

            var result = await _categoryApiService.DeleteCategoryAsync(id);
            if (!result.Success)
            {
                ModelState.AddModelError("", "Ошибка при удалении категории: " + result.ErrorMessage);
                var categories = await _categoryApiService.GetCategoriesAsync();
                return View("Categories", categories);
            }

            return RedirectToAction(nameof(Categories));
        }

        // ========== PRODUCTS ==========
        public async Task<IActionResult> Product()
        {
            var products = await _productApiService.GetProductsAsync();
            return View(products);
        }

        public async Task<IActionResult> CreateProduct()
        {
            var categories = await _categoryApiService.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "IdCategory", "NameCategory");
            return View();
        }

        // ========== PRODUCTS ==========

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(ProductViewModel model)
        {
                var product = new Product
                {
                    CategoryId = model.CategoryId,
                    Name = model.Name,
                    Brand = model.Brand,
                    Price = model.Price,
                    Description = model.Description,
                    ProductUrl = model.ProductUrl,
                    IsMain = model.IsMain
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                switch (model.CategoryId)
                {
                    case 1: // Laptop
                        _context.Laptops.Add(new Laptop
                        {
                            ProductId = product.IdProduct,
                            Cpu = model.CPU,
                            Gpu = model.GPU,
                            Ram = model.RAM ?? 0,
                            Storage = model.Storage,
                            Os = model.Os,
                            ScreenSize = model.ScreenSize,
                            Length = model.Length ?? 0,
                            Width = model.Width ?? 0,
                            Height = model.Height ?? 0,
                            Weight = model.Weight ?? 0
                        });
                        break;

                    case 2: // Computer
                        _context.Computers.Add(new Computer
                        {
                            ProductId = product.IdProduct,
                            Cpu = model.CPU,
                            Gpu = model.GPU,
                            Ram = model.RAM ?? 0,
                            Storage = model.Storage,
                            Motherboard = model.Motherboard,
                            Os = model.Os,
                            Length = model.Length ?? 0,
                            Width = model.Width ?? 0,
                            Height = model.Height ?? 0
                        });
                        break;

                    case 3: // Phone
                        _context.Phones.Add(new Phone
                        {
                            ProductId = product.IdProduct,
                            ScreenSize = model.ScreenSize,
                            ScreenType = model.ScreenType,
                            Os = model.Os,
                            OsVersion = model.OsVersion,
                            Storage = model.Storage,
                            ChargingInterface = model.ChargingInterface,
                            Length = model.Length ?? 0,
                            Width = model.Width ?? 0,
                            Height = model.Height ?? 0,
                            Weight = model.Weight ?? 0
                        });
                        break;

                    case 4: // TV
                        _context.Tvs.Add(new Tv
                        {
                            ProductId = product.IdProduct,
                            ScreenSize = model.TvScreenSize ?? 0,
                            ScreenType = model.TvScreenType,
                            ScreenResolution = model.ScreenResolution,
                            SmartTv = model.SmartTv,
                            Ports = model.Ports ?? 0
                        });
                        break;

                    case 5: // AudioDevice
                        _context.AudioDevices.Add(new AudioDevice
                        {
                            ProductId = product.IdProduct,
                            AudioType = model.AudioType,
                            Power = model.Power ?? 0,
                            Connectivity = model.Connectivity
                        });
                        break;

                    case 6: // Tablet
                        _context.Tablets.Add(new Tablet
                        {
                            ProductId = product.IdProduct,
                            ScreenSize = decimal.TryParse(model.ScreenSize, out var size) ? size : 0,
                            ScreenType = model.ScreenType,
                            Os = model.Os,
                            OsVersion = model.OsVersion,
                            Storage = model.Storage,
                            ChargingInterface = model.ChargingInterface,
                            Length = model.Length ?? 0,
                            Width = model.Width ?? 0,
                            Height = model.Height ?? 0,
                            Weight = model.Weight ?? 0
                        });
                        break;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Product));

            ViewBag.Categories = new SelectList(_context.Categories, "IdCategory", "NameCategory", model.CategoryId);
            return View(model);
        }

        // =================== GET ===================
        public async Task<IActionResult> EditProduct(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(p => p.IdProduct == id);
            if (product == null) return NotFound();

            var model = new ProductViewModel
            {
                IdProduct = product.IdProduct,   // ✅ ОБЯЗАТЕЛЬНО
                CategoryId = product.CategoryId,
                Name = product.Name,
                Brand = product.Brand,
                Price = product.Price,
                Description = product.Description,
                ProductUrl = product.ProductUrl,
                IsMain = product.IsMain ?? false
            };

            switch (product.CategoryId)
            {
                case 1:
                    var laptop = await _context.Laptops.FirstOrDefaultAsync(l => l.ProductId == product.IdProduct);
                    if (laptop != null)
                    {
                        model.CPU = laptop.Cpu;
                        model.GPU = laptop.Gpu;
                        model.RAM = laptop.Ram;
                        model.Storage = laptop.Storage;
                        model.Os = laptop.Os;
                        model.ScreenSize = laptop.ScreenSize;
                        model.Length = laptop.Length;
                        model.Width = laptop.Width;
                        model.Height = laptop.Height;
                        model.Weight = laptop.Weight;
                    }
                    break;

                case 2:
                    var comp = await _context.Computers.FirstOrDefaultAsync(c => c.ProductId == product.IdProduct);
                    if (comp != null)
                    {
                        model.CPU = comp.Cpu;
                        model.GPU = comp.Gpu;
                        model.RAM = comp.Ram;
                        model.Storage = comp.Storage;
                        model.Motherboard = comp.Motherboard;
                        model.Os = comp.Os;
                        model.Length = comp.Length;
                        model.Width = comp.Width;
                        model.Height = comp.Height;
                    }
                    break;

                case 3:
                    var phone = await _context.Phones.FirstOrDefaultAsync(ph => ph.ProductId == product.IdProduct);
                    if (phone != null)
                    {
                        model.ScreenSize = phone.ScreenSize;
                        model.ScreenType = phone.ScreenType;
                        model.Os = phone.Os;
                        model.OsVersion = phone.OsVersion;
                        model.Storage = phone.Storage;
                        model.ChargingInterface = phone.ChargingInterface;
                        model.Length = phone.Length;
                        model.Width = phone.Width;
                        model.Height = phone.Height;
                        model.Weight = phone.Weight;
                    }
                    break;

                case 4:
                    var tv = await _context.Tvs.FirstOrDefaultAsync(t => t.ProductId == product.IdProduct);
                    if (tv != null)
                    {
                        model.TvScreenSize = tv.ScreenSize;
                        model.TvScreenType = tv.ScreenType;
                        model.ScreenResolution = tv.ScreenResolution;
                        model.SmartTv = tv.SmartTv;
                        model.Ports = tv.Ports;
                    }
                    break;

                case 5:
                    var audio = await _context.AudioDevices.FirstOrDefaultAsync(a => a.ProductId == product.IdProduct);
                    if (audio != null)
                    {
                        model.AudioType = audio.AudioType;
                        model.Power = audio.Power;
                        model.Connectivity = audio.Connectivity;
                    }
                    break;

                case 6:
                    var tab = await _context.Tablets.FirstOrDefaultAsync(t => t.ProductId == product.IdProduct);
                    if (tab != null)
                    {
                        model.ScreenSize = tab.ScreenSize.ToString();
                        model.ScreenType = tab.ScreenType;
                        model.Os = tab.Os;
                        model.OsVersion = tab.OsVersion;
                        model.Storage = tab.Storage;
                        model.ChargingInterface = tab.ChargingInterface;
                        model.Length = tab.Length;
                        model.Width = tab.Width;
                        model.Height = tab.Height;
                        model.Weight = tab.Weight;
                    }
                    break;
            }

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = new SelectList(categories, "IdCategory", "NameCategory", product.CategoryId);

            return View(model);
        }

        // =================== POST ===================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(ProductViewModel model)   // ✅ убрал int id
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.IdProduct == model.IdProduct);
            if (product == null) return NotFound();


                product.Name = model.Name;
                product.Brand = model.Brand;
                product.Price = model.Price;
                product.Description = model.Description;
                product.ProductUrl = model.ProductUrl;
                product.IsMain = model.IsMain;

                _context.Products.Update(product);

                switch (model.CategoryId)
                {
                    case 1:
                        var laptop = await _context.Laptops.FirstOrDefaultAsync(l => l.ProductId == product.IdProduct);
                        if (laptop != null)
                        {
                            laptop.Cpu = model.CPU;
                            laptop.Gpu = model.GPU;
                            laptop.Ram = model.RAM ?? 0;
                            laptop.Storage = model.Storage;
                            laptop.Os = model.Os;
                            laptop.ScreenSize = model.ScreenSize;
                        }
                        break;

                    case 2:
                        var comp = await _context.Computers.FirstOrDefaultAsync(c => c.ProductId == product.IdProduct);
                        if (comp != null)
                        {
                            comp.Cpu = model.CPU;
                            comp.Gpu = model.GPU;
                            comp.Ram = model.RAM ?? 0;
                            comp.Storage = model.Storage;
                            comp.Motherboard = model.Motherboard;
                            comp.Os = model.Os;
                        }
                        break;

                    case 3:
                        var phone = await _context.Phones.FirstOrDefaultAsync(ph => ph.ProductId == product.IdProduct);
                        if (phone != null)
                        {
                            phone.ScreenSize = model.ScreenSize;
                            phone.ScreenType = model.ScreenType;
                            phone.Os = model.Os;
                            phone.OsVersion = model.OsVersion;
                            phone.Storage = model.Storage;
                            phone.ChargingInterface = model.ChargingInterface;
                        }
                        break;

                    case 4:
                        var tv = await _context.Tvs.FirstOrDefaultAsync(t => t.ProductId == product.IdProduct);
                        if (tv != null)
                        {
                            tv.ScreenSize = model.TvScreenSize ?? 0;
                            tv.ScreenType = model.TvScreenType;
                            tv.ScreenResolution = model.ScreenResolution;
                            tv.SmartTv = model.SmartTv;
                            tv.Ports = model.Ports ?? 0;
                        }
                        break;

                    case 5:
                        var audio = await _context.AudioDevices.FirstOrDefaultAsync(a => a.ProductId == product.IdProduct);
                        if (audio != null)
                        {
                            audio.AudioType = model.AudioType;
                            audio.Power = model.Power ?? 0;
                            audio.Connectivity = model.Connectivity;
                        }
                        break;

                    case 6:
                        var tab = await _context.Tablets.FirstOrDefaultAsync(t => t.ProductId == product.IdProduct);
                        if (tab != null)
                        {
                            tab.ScreenSize = decimal.TryParse(model.ScreenSize, out var size) ? size : 0;
                            tab.ScreenType = model.ScreenType;
                            tab.Os = model.Os;
                            tab.OsVersion = model.OsVersion;
                            tab.Storage = model.Storage;
                            tab.ChargingInterface = model.ChargingInterface;
                        }
                        break;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Product));
            

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = new SelectList(categories, "IdCategory", "NameCategory", model.CategoryId);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productApiService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Product));
        }

        // ========== USERS ==========

        // Список пользователей
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            return View(users);
        }

        // GET: Создать пользователя
        public async Task<IActionResult> CreateUser()
        {
            var roles = await _context.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "IdRole", "NameRole");
            return View();
        }

        // POST: Создать пользователя
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user, string Password)
        {
            bool hasError = false;

            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6 || !Password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                ModelState.AddModelError("Password", "Пароль должен содержать минимум 6 символов и хотя бы один специальный символ.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
            {
                ModelState.AddModelError("Email", "Некорректный Email. Должен содержать символ '@'.");
                hasError = true;
            }

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Пользователь с такой почтой уже существует.");
                hasError = true;
            }

            if (hasError)
            {
                var roles = await _context.Roles.ToListAsync();
                ViewBag.Roles = new SelectList(roles, "IdRole", "NameRole", user.RoleId);
                return View(user);
            }

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
            user.PasswordHash = Convert.ToBase64String(hashBytes);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Users));
        }


        // GET: Редактировать пользователя
        public async Task<IActionResult> EditUser(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var roles = await _context.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "IdRole", "NameRole", user.RoleId);
            return View(user);
        }

        // POST: Редактировать пользователя
        // POST: Редактировать пользователя
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(User user, string? Password)
        {
            if (user == null || user.IdUser == 0) return NotFound();

            bool hasError = false;

            // Проверка уникальности email
            if (await _context.Users.AnyAsync(u => u.IdUser != user.IdUser && u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Пользователь с такой почтой уже существует.");
                hasError = true;
            }

            // Проверка валидности email
            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains('@'))
            {
                ModelState.AddModelError("Email", "Email некорректен. Должен содержать символ '@'.");
                hasError = true;
            }

            // Проверка пароля (только если он указан)
            bool changePassword = !string.IsNullOrWhiteSpace(Password);
            if (changePassword)
            {
                if (Password.Length < 6)
                {
                    ModelState.AddModelError("Password", "Пароль должен содержать минимум 6 символов.");
                    hasError = true;
                }

                if (!Password.Any(ch => !char.IsLetterOrDigit(ch)))
                {
                    ModelState.AddModelError("Password", "Пароль должен содержать хотя бы один специальный символ.");
                    hasError = true;
                }
            }

            if (hasError)
            {
                var roles = await _context.Roles.ToListAsync();
                ViewBag.Roles = new SelectList(roles, "IdRole", "NameRole", user.RoleId);
                return View(user);
            }

            var existingUser = await _context.Users.FindAsync(user.IdUser);
            if (existingUser == null) return NotFound();

            // Получаем текущего авторизованного пользователя
            var currentUserEmail = User.Identity.Name;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == currentUserEmail);

            // ⚡ Проверка: если админ меняет роль САМОМУ СЕБЕ → разлогин
            if (currentUser != null && currentUser.IdUser == user.IdUser)
            {
                var currentUserRole = await _context.Roles.FirstOrDefaultAsync(r => r.IdRole == currentUser.RoleId);
                var newRole = await _context.Roles.FirstOrDefaultAsync(r => r.IdRole == user.RoleId);

                // Если текущий пользователь - админ и пытается изменить свою собственную роль
                if (currentUserRole != null && currentUserRole.NameRole == "Админ" && existingUser.RoleId != user.RoleId)
                {
                    existingUser.RoleId = user.RoleId;
                    _context.Users.Update(existingUser);
                    await _context.SaveChangesAsync();

                    // Разлогин + редирект на авторизацию
                    await HttpContext.SignOutAsync();
                    return RedirectToAction("Autorization", "Account");
                }
            }

            // Обновляем данные пользователя
            existingUser.Name = user.Name;
            existingUser.Surname = user.Surname;
            existingUser.MiddleName = user.MiddleName;
            existingUser.Email = user.Email;
            existingUser.RoleId = user.RoleId;

            // Обновление пароля только если он указан
            if (changePassword)
            {
                using var sha256 = SHA256.Create();
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
                existingUser.PasswordHash = Convert.ToBase64String(hashBytes);
            }

            _context.Users.Update(existingUser);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Users));
        }


        // POST: Удалить пользователя
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var role = await _context.Roles.FindAsync(user.RoleId);
            if (role != null && role.NameRole == "Админ")
            {
                ModelState.AddModelError("", "Нельзя удалить пользователя с ролью 'Админ'.");
                var users = await _context.Users.Include(u => u.Role).ToListAsync();
                return View("Users", users);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Users));
        }


        // ========== ROLES ==========
        public IActionResult CreateRole()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(Role role)
        {
            if (string.IsNullOrWhiteSpace(role.NameRole))
            {
                ModelState.AddModelError("NameRole", "Название роли не может быть пустым.");
            }

            if (ModelState.IsValid)
            {
                if (await _roleApiService.CreateRoleAsync(role))
                    return RedirectToAction(nameof(Roles));

                ModelState.AddModelError("", "Ошибка при создании роли.");
            }

            return View(role);
        }

        public async Task<IActionResult> EditRole(int? id)
        {
            if (id == null) return NotFound();

            var role = await _roleApiService.GetRoleAsync(id.Value);
            if (role == null) return NotFound();

            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(int id, Role role)
        {
            if (id != role.IdRole) return NotFound();

            if (string.IsNullOrWhiteSpace(role.NameRole))
            {
                ModelState.AddModelError("NameRole", "Название роли не может быть пустым.");
            }

            if (ModelState.IsValid)
            {
                if (await _roleApiService.UpdateRoleAsync(id, role))
                    return RedirectToAction(nameof(Roles));

                ModelState.AddModelError("", "Ошибка при обновлении роли.");
            }

            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var users = await _userApiService.GetUsersAsync();
            if (users.Any(u => u.RoleId == id))
            {
                ModelState.AddModelError("", "Нельзя удалить роль, так как она назначена одному или нескольким пользователям.");

                var roles = await _roleApiService.GetRolesAsync();
                return View("Roles", roles);
            }
            var success = await _roleApiService.DeleteRoleAsync(id);
            if (!success)
            {
                ModelState.AddModelError("", "Ошибка при удалении роли.");
                var roles = await _roleApiService.GetRolesAsync();
                return View("Roles", roles);
            }

            return RedirectToAction(nameof(Roles));
        }

        public async Task<IActionResult> Roles()
        {
            var roles = await _roleApiService.GetRolesAsync();
            return View(roles);
        }
    }
}
