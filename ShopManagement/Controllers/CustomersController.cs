using Microsoft.AspNetCore.Mvc;
using ShopManagement.DTOs;
using ShopManagement.Services.Interfaces;

namespace ShopManagement.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var customers = await _customerService.GetAllCustomerAsync(search);
            ViewData["Search"] = search;
            return View(customers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var customer = await _customerService.CreateCustomerAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerDto dto)
        {
            if (id != dto.CustomerId) return BadRequest();
            if (!ModelState.IsValid) return View(dto);

            var updatedCustomer = await _customerService.UpdateCustomerAsync(dto);
            if (updatedCustomer == null) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await _customerService.DeleteCustomerAsync(id);
            if (!result) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
