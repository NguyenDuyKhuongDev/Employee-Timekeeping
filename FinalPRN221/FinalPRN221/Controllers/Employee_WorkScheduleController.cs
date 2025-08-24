using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FinalPRN221.Models;

namespace FinalPRN221.Controllers
{
    public class Employee_WorkScheduleController : Controller
    {
        private readonly ApplicationDBContext _context;

        public Employee_WorkScheduleController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Employee_WorkSchedule
        public async Task<IActionResult> Index()
        {
            var applicationDBContext = _context.EmployeeWorkSchedules.Include(e => e.Employee).Include(e => e.WorkSchedule);
            return View(await applicationDBContext.ToListAsync());
        }

        // GET: Employee_WorkSchedule/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee_WorkSchedule = await _context.EmployeeWorkSchedules
                .Include(e => e.Employee)
                .Include(e => e.WorkSchedule)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee_WorkSchedule == null)
            {
                return NotFound();
            }

            return View(employee_WorkSchedule);
        }

        // GET: Employee_WorkSchedule/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Users, "Id", "Email");
            ViewData["WorkScheduleId"] = new SelectList(_context.WorkSchedules, "Id", "Name");
            return View();
        }

        // POST: Employee_WorkSchedule/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string EmployeeId, string WorkScheduleId)
        {
            var testExist = _context.EmployeeWorkSchedules.FirstOrDefault(e => e.EmployeeId == EmployeeId && e.WorkScheduleId == int.Parse(WorkScheduleId));
            if (testExist != null)
            {
                TempData["Error"] = $" User {EmployeeId} is Already have this WorkSchedule";

                return RedirectToAction("Create");
            }
            var employee_WorkSchedule = new Employee_WorkSchedule()
            {
                EmployeeId = EmployeeId,
                WorkScheduleId = int.Parse(WorkScheduleId)
            };
            if (ModelState.IsValid)
            {
                _context.Add(employee_WorkSchedule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Users, "Id", "Id", employee_WorkSchedule.EmployeeId);
            ViewData["WorkScheduleId"] = new SelectList(_context.WorkSchedules, "Id", "Id", employee_WorkSchedule.WorkScheduleId);
            return View(employee_WorkSchedule);
        }

        // GET: Employee_WorkSchedule/Edit/5
        /*   public async Task<IActionResult> Edit(string employeeId, string workScheduleId)
           {
               if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(workScheduleId))
               {
                   return NotFound();
               }

               var employee_WorkSchedule = await _context.EmployeeWorkSchedules.FirstOrDefaultAsync(e => e.EmployeeId.Equals(employeeId) && e.WorkScheduleId.Equals(int.Parse(workScheduleId)));
               if (employee_WorkSchedule == null)
               {
                   return NotFound();
               }
               ViewData["EmployeeId"] = new SelectList(_context.Users, "Id", "Id", employee_WorkSchedule.EmployeeId);
               ViewData["WorkScheduleId"] = new SelectList(_context.WorkSchedules, "Id", "Id", employee_WorkSchedule.WorkScheduleId);
               return View(employee_WorkSchedule);
           }*/

        // POST: Employee_WorkSchedule/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /*  [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Edit()
          {
              if (id != employee_WorkSchedule.EmployeeId)
              {
                  return NotFound();
              }

              if (ModelState.IsValid)
              {
                  try
                  {
                      _context.Update(employee_WorkSchedule);
                      await _context.SaveChangesAsync();
                  }
                  catch (DbUpdateConcurrencyException)
                  {
                      if (!Employee_WorkScheduleExists(employee_WorkSchedule.EmployeeId))
                      {
                          return NotFound();
                      }
                      else
                      {
                          throw;
                      }
                  }
                  return RedirectToAction(nameof(Index));
              }
              ViewData["EmployeeId"] = new SelectList(_context.Users, "Id", "Id", employee_WorkSchedule.EmployeeId);
              ViewData["WorkScheduleId"] = new SelectList(_context.WorkSchedules, "Id", "Id", employee_WorkSchedule.WorkScheduleId);
              return View(employee_WorkSchedule);
          }*/

        // GET: Employee_WorkSchedule/Delete/5
        public async Task<IActionResult> Delete(string employeeId, string workScheduleId)
        {
            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(workScheduleId))
            {
                return NotFound();
            }

            var employee_WorkSchedule = await _context.EmployeeWorkSchedules
                .Include(e => e.Employee)
                .Include(e => e.WorkSchedule)
                .FirstOrDefaultAsync(m => m.EmployeeId.CompareTo(employeeId) == 0 && m.WorkScheduleId == int.Parse(workScheduleId));
            if (employee_WorkSchedule == null)
            {
                return NotFound();
            }

            return View(employee_WorkSchedule);
        }

        // POST: Employee_WorkSchedule/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string employeeId, string workScheduleId)
        {
            var employee_WorkSchedule = await _context.EmployeeWorkSchedules
                .Include(e => e.Employee)
                .Include(e => e.WorkSchedule)
                .FirstOrDefaultAsync(m => m.EmployeeId.CompareTo(employeeId) == 0 && m.WorkScheduleId == int.Parse(workScheduleId));
            if (employee_WorkSchedule != null)
            {
                _context.EmployeeWorkSchedules.Remove(employee_WorkSchedule);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Employee_WorkScheduleExists(string id)
        {
            return _context.EmployeeWorkSchedules.Any(e => e.EmployeeId == id);
        }
    }
}