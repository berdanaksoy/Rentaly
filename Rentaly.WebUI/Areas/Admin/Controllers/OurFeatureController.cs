using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DtoLayer.OurFeatureDtos;

namespace Rentaly.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OurFeatureController : Controller
    {
        private readonly IOurFeatureService _ourFeatureService;
        private readonly IMapper _mapper;

        public OurFeatureController(IOurFeatureService ourFeatureService, IMapper mapper)
        {
            _ourFeatureService = ourFeatureService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _ourFeatureService.TGetListAsync();

            return View(values);
        }

        [HttpGet]
        public IActionResult CreateOurFeature()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOurFeature(CreateOurFeatureDto dto)
        {
            try
            {
                await _ourFeatureService.TInsertAsync(dto);
                TempData["Success"] = "Özellik başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateOurFeature(int id)
        {
            var value = await _ourFeatureService.TGetByIdAsync(id);
            if (value is null)
                return NotFound();
            var dto = _mapper.Map<UpdateOurFeatureDto>(value);
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOurFeature(UpdateOurFeatureDto dto)
        {
            try
            {
                await _ourFeatureService.TUpdateAsync(dto);
                TempData["Success"] = "Özellik başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOurFeature(int id)
        {
            try
            {
                await _ourFeatureService.TDeleteAsync(id);
                TempData["Success"] = "Özellik başarıyla silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
