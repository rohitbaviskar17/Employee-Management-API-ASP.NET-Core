using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementMVC.Data;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Controllers
{
    public class EmployeeClassesController : Controller
    {
        private readonly AppDbContextClass _context;

        public EmployeeClassesController(AppDbContextClass context)
        {
            _context = context;
        }

        // GET: EmployeeClasses
        public async Task<IActionResult> Index()
        {
            return View(await _context.Employees.ToListAsync());
        }

        // GET: EmployeeClasses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeClass = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employeeClass == null)
            {
                return NotFound();
            }

            return View(employeeClass);
        }

        // GET: EmployeeClasses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EmployeeClasses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Position,Salary")] EmployeeClass employeeClass)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employeeClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employeeClass);
        }

        // GET: EmployeeClasses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeClass = await _context.Employees.FindAsync(id);
            if (employeeClass == null)
            {
                return NotFound();
            }
            return View(employeeClass);
        }

        // POST: EmployeeClasses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Position,Salary")] EmployeeClass employeeClass)
        {
            if (id != employeeClass.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employeeClass);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeClassExists(employeeClass.Id))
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
            return View(employeeClass);
        }

        // GET: EmployeeClasses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeClass = await _context.Employees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employeeClass == null)
            {
                return NotFound();
            }

            return View(employeeClass);
        }

        // POST: EmployeeClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employeeClass = await _context.Employees.FindAsync(id);
            if (employeeClass != null)
            {
                _context.Employees.Remove(employeeClass);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeClassExists(int id)
        {
            return _context.Employees.Any(e => e.Id == id);
        }
    }
}
