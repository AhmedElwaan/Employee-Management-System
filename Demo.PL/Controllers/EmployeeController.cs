using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.DAL.Context;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        //private readonly IEmployeeRepository _EmployeeRepository;
        //private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitofwork;
        private readonly IMapper _mapper;

        public EmployeeController(IUnitOfWork unitofwork , 
            IMapper mapper)
        {
            //_EmployeeRepository = EmployeeRepository;
            //_departmentRepository = departmentRepository;
            _unitofwork = unitofwork;
            _mapper = mapper;
        } 
        public async Task<IActionResult> Index(string SearchValue)
        {
            if(string.IsNullOrEmpty(SearchValue))
            {
                var Employees = await _unitofwork.EmployeeRepository.GetAll();
                var mappedEmp = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeViewModel>>(Employees);
                return View(mappedEmp);
            }
            else
            {
                var SearchEmp = _unitofwork.EmployeeRepository.SearchEmployeeByName(SearchValue);

                var mappedEmp = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeViewModel>>(SearchEmp);


                return View(mappedEmp);
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.departments = _unitofwork.DepartmentRepository.GetAll();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel EmployeeVM)
        {

            if (ModelState.IsValid) // server side validation 
            {

                var mappedEmp = _mapper.Map<EmployeeViewModel, Employee>(EmployeeVM);

                await _unitofwork.EmployeeRepository.Add(mappedEmp);
                await _unitofwork.complete();
               
                return RedirectToAction(nameof(Index));
            }

            ViewBag.departments = _unitofwork.DepartmentRepository.GetAll();

            return View(EmployeeVM);  

        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            var Employee = await _unitofwork.EmployeeRepository.Get(id.Value);

            if (Employee is null)
            {
                return NotFound();
            }

            var mappedEmp =  _mapper.Map<Employee, EmployeeViewModel>(Employee);
            return View(mappedEmp);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return BadRequest();
            }
            ViewBag.departments = _unitofwork.DepartmentRepository.GetAll();
            var Employee = await _unitofwork.EmployeeRepository.Get(id.Value);
            return View(Employee);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, EmployeeViewModel EmployeeVM)
        {
            if (id != EmployeeVM.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var mappedEmp = _mapper.Map<EmployeeViewModel, Employee>(EmployeeVM);

                    _unitofwork.EmployeeRepository.update(mappedEmp);
                    await _unitofwork.complete();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // 1. Log Exception  
                    // 2. Friendly Message

                    ModelState.AddModelError(string.Empty, ex.Message);



                }

            }
            ViewBag.departments = _unitofwork.DepartmentRepository.GetAll();


            return View(EmployeeVM);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var Employee = await _unitofwork.EmployeeRepository.Get(id);

            if (Employee == null)
                return NotFound();

            return View(Employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(EmployeeViewModel EmployeeVM)
        {

            if (EmployeeVM == null)
                return NotFound();

            var mappedEmp = _mapper.Map<EmployeeViewModel, Employee>(EmployeeVM);


            _unitofwork.EmployeeRepository.Delete(mappedEmp);

            await _unitofwork.complete();


            return RedirectToAction(nameof(Index));

        }
    }
}
