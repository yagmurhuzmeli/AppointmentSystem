
using AppointmentSystem.Application.Interfaces;
using AppointmentSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppointmentSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IGenericRepository<Appointment> _repository;
        private readonly IGenericRepository<Employee> _employeeRepository;
        private readonly IGenericRepository<Customer> _customerRepository;
        private readonly IGenericRepository<Service> _serviceRepository;

        public AppointmentController(
            IGenericRepository<Appointment> repository,
            IGenericRepository<Employee> employeeRepository,
            IGenericRepository<Customer> customerRepository,
            IGenericRepository<Service> serviceRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _customerRepository = customerRepository;
            _serviceRepository = serviceRepository;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _repository.GetAllAsync(
                a => a.Employee,
                a => a.Customer,
                a => a.Service);

            return View(appointments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _repository.GetByIdAsync(
                id, a => a.Employee, a => a.Customer, a => a.Service);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(appointment);
            }

            await _repository.AddAsync(appointment);
            await _repository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _repository.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            await LoadDropdowns(
                appointment.EmployeeId,
                appointment.CustomerId,
                appointment.ServiceId);

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(
                    appointment.EmployeeId,
                    appointment.CustomerId,
                    appointment.ServiceId);

                return View(appointment);
            }

            _repository.Update(appointment);
            await _repository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _repository.GetByIdAsync(
                id, a => a.Employee, a => a.Customer, a => a.Service);

            if (appointment == null)
                return NotFound();

            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _repository.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            _repository.Delete(appointment);
            await _repository.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns(
            int? employeeId = null,
            int? customerId = null,
            int? serviceId = null)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var customers = await _customerRepository.GetAllAsync();
            var services = await _serviceRepository.GetAllAsync();

            ViewBag.Employees = new SelectList(
                employees, "Id", "Name", employeeId);

            ViewBag.Customers = new SelectList(
                customers, "Id", "Name", customerId);

            ViewBag.Services = new SelectList(
                services, "Id", "Name", serviceId);
        }
    }
}
