
using AppointmentSystem.Application.Interfaces;
using AppointmentSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IGenericRepository<Customer> _repository;

        public CustomerController(IGenericRepository<Customer> repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _repository.GetAllAsync();
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _repository.AddAsync(customer);
            await _repository.SaveAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer)
        {
            _repository.Update(customer);
            await _repository.SaveAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer != null)
            {
                _repository.Delete(customer);
                await _repository.SaveAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
