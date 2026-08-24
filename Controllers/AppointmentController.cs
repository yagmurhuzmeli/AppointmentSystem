using AppointmentSystem.Application.Interfaces;
using AppointmentSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace AppointmentSystem.Controllers;

public class AppointmentController : Controller
{
    private readonly IGenericRepository<Appointment> _repository;
    private readonly IGenericRepository<Employee> _employeeRepository;
    private readonly IGenericRepository<Customer> _customerRepository;
    private readonly IGenericRepository<Service> _serviceRepository;
    public AppointmentController(IGenericRepository<Appointment> repository,
                                  IGenericRepository<Employee> employeeRepository,
                                  IGenericRepository<Customer> customerRepository,
                                  IGenericRepository<Service> serviceRepository)
    {
        _repository = repository;
        _employeeRepository = employeeRepository;
        _customerRepository = customerRepository;
        _serviceRepository = serviceRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
          {
        var appointments = await _repository.GetAllAsync(
            a => a.Employee,
            a => a.Customer,
            a => a.Service
        );
        return View(appointments);
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var employees = await _employeeRepository.GetAllAsync();
        var customers = await _customerRepository.GetAllAsync();
        var services = await _serviceRepository.GetAllAsync();

        ViewBag.Employees = new SelectList(employees, "Id", "Name");
        ViewBag.Customers = new SelectList(customers, "Id", "Name");
        ViewBag.Services = new SelectList(services, "Id", "Name");

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (!ModelState.IsValid)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var customers = await _customerRepository.GetAllAsync();
            var services = await _serviceRepository.GetAllAsync();

            ViewBag.Employees = new SelectList(employees, "Id", "Name");
            ViewBag.Customers = new SelectList(customers, "Id", "Name");
            ViewBag.Services = new SelectList(services, "Id", "Name");

            return View(appointment);
        }

        await _repository.AddAsync(appointment);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null)
        {
            return NotFound();
        }

        var employees = await _employeeRepository.GetAllAsync();
        var customers = await _customerRepository.GetAllAsync();
        var services = await _serviceRepository.GetAllAsync();
        ViewBag.Employees = new SelectList(employees, "Id", "Name", appointment.EmployeeId);
        ViewBag.Customers = new SelectList(customers, "Id", "Name", appointment.CustomerId);
        ViewBag.Services = new SelectList(services, "Id", "Name", appointment.ServiceId);

        return View(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Appointment appointment)
    {
        if (!ModelState.IsValid)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var customers = await _customerRepository.GetAllAsync();
            var services = await _serviceRepository.GetAllAsync();
            ViewBag.Employees = new SelectList(employees, "Id", "Name", appointment.EmployeeId);
            ViewBag.Customers = new SelectList(customers, "Id", "Name", appointment.CustomerId);
            ViewBag.Services = new SelectList(services, "Id", "Name", appointment.ServiceId);
            return View(appointment);
        }

        await _repository.UpdateAsync(appointment);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var appointment = await _repository.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(appointment);

        return RedirectToAction(nameof(Index));
    }
}