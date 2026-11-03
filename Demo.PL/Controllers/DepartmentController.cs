using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Context;
using Demo.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly IUnitOfWork _unitofwork;

        public DepartmentController(IUnitOfWork Unitofwork)
        {
            _unitofwork = Unitofwork;
        }
        public async Task<IActionResult> Index()
        {
            //var isAuth = User.Identity.IsAuthenticated; just to check cookies 
            var departments = await _unitofwork.DepartmentRepository.GetAll();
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

            if(ModelState.IsValid)
            {
                await _unitofwork.DepartmentRepository.Add(department);

                // TempData to send data Request to Request 
                
                return RedirectToAction(nameof(Index));
            }
            return View(department);

        }
        public async Task<IActionResult> Details(int? id)
        {
            if(id is null)
            {
                return BadRequest();
            }
            var department = await _unitofwork.DepartmentRepository.Get(id.Value);

            if(department is null)
            {
                return NotFound();
            }

            return View(department);
            
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            var department = await _unitofwork.DepartmentRepository.Get(id.Value);
            return View(department);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id , Department department)
        {
            if(id !=department.ID)
                return BadRequest();
            if (ModelState.IsValid)  
            {
                try
                {
                    _unitofwork.DepartmentRepository.update(department);
                    await _unitofwork.complete();
                    return RedirectToAction(nameof(Index));
                }
                catch(Exception ex)
                {
                    // 1. Log Exception  
                    // 2. Friendly Message

                    ModelState.AddModelError(string.Empty, ex.Message);
                    


                }

            }

            return View(department);
        }
        
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
          {
            var department = await _unitofwork.DepartmentRepository.Get(id);

            if (department == null)
                return NotFound();

            return View(department);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Department department)
        {
            
            if (department == null)
                    return NotFound();

            _unitofwork.DepartmentRepository.Delete(department);
            await _unitofwork.complete();

            return RedirectToAction(nameof(Index));

        }

    }
}
