using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Constract.Presistence;
using StudentManagement.Domain.Models;
using StudentManagement.Infratructure.Comman;
using StudentManagement.Infratructure.UnitOfWork;
using System.Reflection.Metadata;

namespace Student_Managemant_System.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
       

        public DepartmentController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var departments  = await _unitOfWork.Department.GetAllAsync();

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(Department department)
        {
            string webRootPath = _webHostEnvironment.WebRootPath;
            var file = HttpContext.Request.Form.Files;

            if (file.Count > 0 )
            {
                string newFileName = Guid.NewGuid().ToString();
                var upload = Path.Combine(webRootPath, @"images/department");
                var extension = Path.GetExtension(file[0].FileName);
                using (var fileStream = new FileStream(Path.Combine(upload, newFileName + extension), FileMode.Create))
                {
                    file[0].CopyTo(fileStream);
                }

                department.Logo = @"/images/department/" + newFileName + extension;
            }

            if (ModelState.IsValid)
            {
                _unitOfWork.Department.Create(department);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Details (Guid id)
        {
            Department department = await _unitOfWork.Department.GetByIdAsync(id);

            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            Department department = await _unitOfWork.Department.GetByIdAsync(id);

            return View(department);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Department department)
        {
            string webRootPath = _webHostEnvironment.WebRootPath;
            var file = HttpContext.Request.Form.Files;

            if (file.Count > 0)
            {
                string newFileName = Guid.NewGuid().ToString();
                var upload = Path.Combine(webRootPath, @"images/department");
                var extension = Path.GetExtension(file[0].FileName);



                //old image delete

                var objFromDb = await _unitOfWork.Department.GetByIdAsync(department.Id);

                if(objFromDb.Logo != null)
                {
                    var oldImagePath = Path.Combine(webRootPath, objFromDb.Logo.Trim('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }
                


                using (var fileStream = new FileStream(Path.Combine(upload, newFileName + extension), FileMode.Create))
                {
                    file[0].CopyTo(fileStream);
                }

                department.Logo = @"/images/department/" + newFileName + extension;
            }

            if (ModelState.IsValid)
            {
                _unitOfWork.Department.Update(department);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            Department department = await _unitOfWork.Department.GetByIdAsync(id);

            return View(department);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Department department)
        {
            string webRootPath = _webHostEnvironment.WebRootPath;

            var objFromDb = await _unitOfWork.Department.GetByIdAsync(department.Id);

            if (objFromDb.Logo != null)
            {
                var oldImagePath = Path.Combine(webRootPath, objFromDb.Logo.Trim('/'));

                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            _unitOfWork.Department.Delete(objFromDb);

            return RedirectToAction(nameof(Index));

        }

    }
}
