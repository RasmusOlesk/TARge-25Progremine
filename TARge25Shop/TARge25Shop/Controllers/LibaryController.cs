using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.Models.Libary;
using static System.Net.Mime.MediaTypeNames;

namespace TARge25Shop.Controllers
{
    public class LibaryController : Controller
    {
        private readonly ILibaryServices _libaryServices;
        private readonly TARge25ShopContext _context;


        public LibaryController
            (
                ILibaryServices LibaryServices,
                TARge25ShopContext context
            )
        {
            _libaryServices = LibaryServices;
            _context = context;
        }

        public IActionResult Index()
        {
            var result = _context.Libaries
                .Select(x => new LibaryIndexViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Author = x.Author,
                    PublishedYear = x.PublishedYear,
                    IsAvailable = x.IsAvailable
                });

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LibaryCreateUpdateViewModel result = new();

            return View("CreateUpdate", result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LibaryCreateUpdateViewModel vm)
        {
            var dto = new LibaryDto
            {
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = vm.IsAvailable,
            };

            var result = await _libaryServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var libary = await _libaryServices.DetailAsync(id);

            if (libary == null)
            {
                return NotFound();
            }

            var vm = new LibaryCreateUpdateViewModel();

            vm.Id = libary.Id;
            vm.Title = libary.Title;
            vm.Author = libary.Author;
            vm.PublishedYear = libary.PublishedYear;
            vm.IsAvailable = libary.IsAvailable;
            vm.CreatedAt = libary.CreatedAt;
            vm.ModifiedAt = libary.ModifiedAt;

            return View("CreateUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(LibaryCreateUpdateViewModel vm)
        {
            var dto = new LibaryDto()
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = vm.IsAvailable,
                CreatedAt = vm.CreatedAt,
                ModifiedAt = vm.ModifiedAt,
            };

            var result = await _libaryServices.Update(dto);

            var libaryId = result.Id;

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var libary = await _libaryServices.DetailAsync(id);

            if (libary == null)
            {
                return NotFound();
            }

            var vm = new LibaryDeleteViewModel();

            vm.Id = libary.Id;
            vm.Title = libary.Title;
            vm.Author = libary.Author;
            vm.PublishedYear = libary.PublishedYear;
            vm.IsAvailable = libary.IsAvailable;
            vm.CreatedAt = libary.CreatedAt;
            vm.ModifiedAt = libary.ModifiedAt;

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var libary = await _libaryServices.Delete(id);

            if (libary == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var libary = await _libaryServices.DetailAsync(id);

            if (libary == null)
            {
                return NotFound();
            }

            var vm = new LibaryDetailsViewModel();

            vm.Id = libary.Id;
            vm.Title = libary.Title;
            vm.Author = libary.Author;
            vm.PublishedYear = libary.PublishedYear;
            vm.IsAvailable = libary.IsAvailable;
            vm.CreatedAt = libary.CreatedAt;
            vm.ModifiedAt = libary.ModifiedAt;

            return View(vm);
        }
    }
}
