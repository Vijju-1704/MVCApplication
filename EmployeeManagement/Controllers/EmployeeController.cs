using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class EmployeeController : Controller
{
    
    private static List<Employee> _employees = new List<Employee>
    {
        new Employee { Id = 1, Name = "John Doe", Email = "john@test.com", Phone = "123-456-7890", Age = 30, Department = "IT", Salary = 5000, JoinDate = new DateTime(2020, 1, 15), IsActive = true },
        new Employee { Id = 2, Name = "Jane Smith", Email = "jane@test.com", Phone = "123-456-7891", Age = 28, Department = "HR", Salary = 4500, JoinDate = new DateTime(2021, 3, 20), IsActive = true },
        new Employee { Id = 3, Name = "Bob Johnson", Email = "bob@test.com", Phone = "123-456-7892", Age = 35, Department = "Finance", Salary = 6000, JoinDate = new DateTime(2019, 6, 10), IsActive = false }
    };

    // ========== CONCEPT 1: List View (Strongly Typed with Collection) ==========
    public IActionResult Index()
    {
        ViewBag.Departments = GetDepartments();
        return View(_employees);
    }

    // ========== CONCEPT 2: Details View (Strongly Typed with Single Object) ==========
    public IActionResult Details(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            TempData["Error"] = "Employee not found!";
            return RedirectToAction("Index");
        }

        // Pass single Employee object to view
        return View(employee);
    }

    // ========== CONCEPT 3: Create Form - GET (Empty Model) ==========
    public IActionResult Create()
    {
        // Pass empty model to view
        var employee = new Employee
        {
            JoinDate = DateTime.Today,
            IsActive = true
        };

        // Pass departments to ViewBag for dropdown
        ViewBag.Departments = GetDepartments();

        return View(employee);
    }

    // ========== CONCEPT 4: Create Form - POST (Model Binding) ==========
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Employee employee)
    {
        // Model binding automatically fills employee object from form

        if (ModelState.IsValid)
        {
            // Generate new ID
            employee.Id = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;

            _employees.Add(employee);

            TempData["Success"] = $"Employee '{employee.Name}' created successfully!";
            return RedirectToAction("Index");
        }

        // If validation fails, reload dropdown
        ViewBag.Departments = GetDepartments();
        return View(employee);
    }

    // ========== CONCEPT 5: Edit Form - GET ==========
    public IActionResult Edit(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            TempData["Error"] = "Employee not found!";
            return RedirectToAction("Index");
        }

        ViewBag.Departments = GetDepartments();
        return View(employee);
    }

    // ========== CONCEPT 6: Edit Form - POST ==========
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Employee employee)
    {
        if (id != employee.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            var existingEmployee = _employees.FirstOrDefault(e => e.Id == id);

            if (existingEmployee == null)
            {
                TempData["Error"] = "Employee not found!";
                return RedirectToAction("Index");
            }

            // Update properties
            existingEmployee.Name = employee.Name;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.Age = employee.Age;
            existingEmployee.Department = employee.Department;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.JoinDate = employee.JoinDate;
            existingEmployee.IsActive = employee.IsActive;

            TempData["Success"] = $"Employee '{employee.Name}' updated successfully!";
            return RedirectToAction("Details", new { id = employee.Id });
        }

        ViewBag.Departments = GetDepartments();
        return View(employee);
    }

    // ========== CONCEPT 7: Delete Confirmation ==========
    public IActionResult Delete(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            TempData["Error"] = "Employee not found!";
            return RedirectToAction("Index");
        }

        return View(employee);
    }

    // ========== CONCEPT 8: Delete Confirmed ==========
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);

        if (employee != null)
        {
            _employees.Remove(employee);
            TempData["Success"] = $"Employee '{employee.Name}' deleted successfully!";
        }

        return RedirectToAction("Index");
    }

    // ========== CONCEPT 9: Search (Filtered List) ==========
    public IActionResult Search(string searchTerm, string department)
    {
        var query = _employees.AsQueryable();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(e =>
                e.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                e.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(department))
        {
            query = query.Where(e => e.Department == department);
        }

        var results = query.ToList();

        ViewBag.SearchTerm = searchTerm;
        ViewBag.SelectedDepartment = department;
        ViewBag.Departments = GetDepartments();

        return View("Index", results);
    }

    // Helper method
    private List<SelectListItem> GetDepartments()
    {
        return new List<SelectListItem>
        {
            new SelectListItem { Value = "IT", Text = "IT Department" },
            new SelectListItem { Value = "HR", Text = "Human Resources" },
            new SelectListItem { Value = "Finance", Text = "Finance" },
            new SelectListItem { Value = "Marketing", Text = "Marketing" },
            new SelectListItem { Value = "Sales", Text = "Sales" }
        };
    }
}