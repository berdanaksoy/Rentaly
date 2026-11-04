using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DtoLayer.AwardDtos;

namespace Rentaly.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AwardController : Controller
    {
        private readonly IAwardService _awardService;
        private readonly IMapper _mapper;

        public AwardController(IAwardService awardService, IMapper mapper)
        {
            _awardService = awardService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _awardService.TGetListAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateAward()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAward(CreateAwardDto dto)
        {
            try
            {
                await _awardService.TInsertAsync(dto);
                TempData["Success"] = "Ödül başarıyla eklendi.";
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
        public async Task<IActionResult> UpdateAward(int id)
        {
            var value = await _awardService.TGetByIdAsync(id);
            if (value is null)
                return NotFound();
            var dto = _mapper.Map<UpdateAwardDto>(value);
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAward(UpdateAwardDto dto)
        {
            try
            {
                await _awardService.TUpdateAsync(dto);
                TempData["Success"] = "Ödül başarıyla güncellendi.";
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
        public async Task<IActionResult> DeleteAward(int id)
        {
            try
            {
                await _awardService.TDeleteAsync(id);
                TempData["Success"] = "Ödül başarıyla silindi.";
                return RedirectToAction("Index");
            }
            catch (BusinessRuleException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
