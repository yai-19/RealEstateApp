using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstateApp.Core.Application.Interfaces.Services;
using RealEstateApp.Core.Application.ViewModels.Mejoras;

namespace RealEstateApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MejorasController : Controller
    {
        private readonly IMejoraService _mejoraService;

        public MejorasController(IMejoraService mejoraService)
        {
            _mejoraService = mejoraService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _mejoraService.GetAllViewModelAsync());
        }

        public IActionResult Create()
        {
            return View(new SaveMejoraViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SaveMejoraViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var todas = await _mejoraService.GetAllViewModelAsync();
            if (todas.Any(m => m.Nombre.Equals(vm.Nombre, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Nombre", "Ya existe una mejora con este nombre.");
                return View(vm);
            }

            await _mejoraService.AddAsync(vm);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _mejoraService.GetByIdSaveViewModelAsync(id);
            if (vm == null)
            {
                return NotFound();
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SaveMejoraViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var todas = await _mejoraService.GetAllViewModelAsync();
            if (todas.Any(m => m.Nombre.Equals(vm.Nombre, StringComparison.OrdinalIgnoreCase) && m.Id != vm.Id))
            {
                ModelState.AddModelError("Nombre", "Ya existe una mejora con este nombre.");
                return View(vm);
            }

            await _mejoraService.UpdateAsync(vm, vm.Id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _mejoraService.GetByIdSaveViewModelAsync(id);
            if (vm == null)
            {
                return NotFound();
            }

            return View(vm);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeletePost(int id)
        {
            await _mejoraService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
