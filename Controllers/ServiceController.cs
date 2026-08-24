using AppointmentSystem.Application.Interfaces;
using AppointmentSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentSystem.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IGenericRepository<Service> _repository;

        public ServiceController(IGenericRepository<Service> repository)
        {
            _repository = repository;
        }

        
        public async Task<IActionResult> Index()
        {
            var services = await _repository.GetAllAsync();

            return View(services);
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> Create(Service service)
        {
            await _repository.AddAsync(service);

            return RedirectToAction("Index");
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _repository.GetByIdAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        
        [HttpPost]
        public async Task<IActionResult> Edit(Service service)
        {
            await _repository.UpdateAsync(service);

            return RedirectToAction("Index");
        }

        
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _repository.GetByIdAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _repository.GetByIdAsync(id);

            if (service != null)
            {
                await _repository.DeleteAsync(service);
            }

            return RedirectToAction("Index");
        }
    }
}