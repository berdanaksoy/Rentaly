using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DtoLayer.FaqDtos;

namespace Rentaly.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FaqController : Controller
    {
        private readonly IFaqService _faqService;
        private readonly IMapper _mapper;

        public FaqController(IFaqService faqService, IMapper mapper)
        {
            _faqService = faqService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _faqService.TGetListAsync();

            return View(values);
        }

        [HttpGet]
        public IActionResult CreateFaq()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateFaq(CreateFaqDto dto)
        {
            try
            {
                await _faqService.TInsertAsync(dto);
                TempData["Success"] = "SSS başarıyla eklendi.";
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
        public async Task<IActionResult> UpdateFaq(int id)
        {
            var value = await _faqService.TGetByIdAsync(id);

            if (value is null)
                return NotFound();

            var dto = _mapper.Map<UpdateFaqDto>(value);

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFaq(UpdateFaqDto dto)
        {
            try
            {
                await _faqService.TUpdateAsync(dto);
                TempData["Success"] = "SSS başarıyla güncellendi.";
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
        public async Task<IActionResult> DeleteFaq(int id)
        {
            try
            {
                await _faqService.TDeleteAsync(id);
                TempData["Success"] = "SSS başarıyla silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}