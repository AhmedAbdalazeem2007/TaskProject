using ExapmleProject.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ExapmleProject.Controllers
{ 
    public class EmployeeController : BaseApiController
    {
        private readonly MyDataBase _myDataBase;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(MyDataBase myDataBase, IWebHostEnvironment  web)
        {
            _myDataBase = myDataBase;
            this._env = web;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page, int pagesize)
        {
            var count = await _myDataBase.Employees.CountAsync();
            var employees = await _myDataBase.Employees.OrderBy(e => e.Id)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync();
            return Ok(new
            {
                count,
                page,
                pagesize,
                employees
            });
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetById(int id)
        {
            var emp = await _myDataBase.Employees.FindAsync(id);
            if (emp == null)
                return NotFound();
            return Ok(emp);
        }
        [HttpPost]
        public async Task<ActionResult> Create([FromForm] CreateEmployee createEmployee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var folderpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", "images");
            var filename = $"{Guid.NewGuid()}{Path.GetFileName(createEmployee.Url.FileName)}";
            var filepath = Path.Combine(folderpath, filename);
            using var filestream = new FileStream(filepath, FileMode.Create);
            createEmployee.Url.CopyTo(filestream);         
        var emp = new Employee()
            {
                Email = createEmployee.Email,
                FirstName = createEmployee.FirstName,
                LastName = createEmployee.LastName,
                ImgUrl = filename,
                Phone = createEmployee.Phone,
                Position = createEmployee.Position,
                CreatedAt = DateTime.UtcNow
            };
            await _myDataBase.AddAsync(emp);
           await _myDataBase.SaveChangesAsync();
            return Ok();
        }
        [HttpPut]
        public async Task<ActionResult> Update(int id,[FromForm]UpdateEmployee updateEmployee)
        {
            var emp = await _myDataBase.Employees.FindAsync(id);
            if (emp == null)
                return NotFound();
            emp.Position=updateEmployee.Position;
            emp.FirstName=updateEmployee.FirstName;
            emp.LastName=updateEmployee.LastName;
            emp.Phone=updateEmployee.Phone;
            emp.ImgUrl = updateEmployee.Url;
            emp.Email = updateEmployee.Email;
            _myDataBase.Update(emp);
           await _myDataBase.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var emp = await _myDataBase.Employees.FindAsync(id);
            if (emp == null)
                return NotFound();
            _myDataBase.Remove(emp);
            await _myDataBase.SaveChangesAsync();
            return Ok();
        }
    }
}
