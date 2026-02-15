using Microsoft.AspNetCore.Mvc;
using ShopManagement.DTOs;
using ShopManagement.Models;
using ShopManagement.Services.Interfaces;
using ShopManagement.ViewModels;

namespace ShopManagement.Controllers
{
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;

        public SalesController(
            ISaleService saleService,
            ICustomerService customerService,
            IProductService productService)
        {
            _saleService = saleService;
            _customerService = customerService;
            _productService = productService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var sales = await _saleService.GetSaleAllAsync(search);
            ViewBag.Search = search;
            return View(sales);
        }

        public async Task<IActionResult> Details(int id)
        {
            var sale = await _saleService.GetSaleByIdAsync(id);
            if (sale == null)
                return NotFound();

            return View(sale);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _customerService.GetAllCustomerAsync();
            ViewBag.Products = await _productService.GetAllProductAsync();

            return View(new SaleDto
            {
                Date = DateTime.Now,
                SaleItems = new List<SaleItemDto>()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleDto saleDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers = await _customerService.GetAllCustomerAsync();
                ViewBag.Products = await _productService.GetAllProductAsync();
                return View(saleDto);
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(saleDto.NewCustomerName))
                {
                    var newCustomer = await _customerService.CreateCustomerAsync(new CustomerDto
                    {
                        CustomerName = saleDto.NewCustomerName
                    });
                    saleDto.CustomerId = newCustomer.CustomerId;
                }

                saleDto.CreatedBy = User.Identity?.Name ?? "Admin";
                await _saleService.CreateSaleAsync(saleDto);
                TempData["success"] = "Sale created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Customers = await _customerService.GetAllCustomerAsync();
                ViewBag.Products = await _productService.GetAllProductAsync();
                return View(saleDto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var sale = await _saleService.GetSaleByIdAsync(id);
            if (sale == null)
                return NotFound();

            ViewBag.Customers = await _customerService.GetAllCustomerAsync();
            ViewBag.Products = await _productService.GetAllProductAsync();
            return View(sale);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaleDto saleDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers = await _customerService.GetAllCustomerAsync();
                ViewBag.Products = await _productService.GetAllProductAsync();
                return View(saleDto);
            }

            var success = await _saleService.UpdateSaleAsync(saleDto);
            if (!success)
                return NotFound();

            TempData["success"] = "Sale updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var sale = await _saleService.DeleteSaleAsync(id);
            if (!sale)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
