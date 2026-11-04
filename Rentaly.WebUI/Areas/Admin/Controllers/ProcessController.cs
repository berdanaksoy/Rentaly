using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;
using Rentaly.BusinessLayer.Exceptions;
using Rentaly.DtoLayer.ProcessDtos;

namespace Rentaly.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProcessController : Controller
    {
        private readonly IProcessService _processService;
        private readonly IMapper _mapper;

        public ProcessController(IMapper mapper, IProcessService processService)
        {
            _mapper = mapper;
            _processService = processService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _processService.TGetListAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateProcess()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProcess(CreateProcessDto dto)
        {
            try
            {
                await _processService.TInsertAsync(dto);
                TempData["Success"] = "Process başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProcess(int id)
        {
            var value = await _processService.TGetByIdAsync(id);
            if (value is null)
                return NotFound();
            var dto = _mapper.Map<UpdateProcessDto>(value);
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProcess(UpdateProcessDto dto)
        {
            try
            {
                await _processService.TUpdateAsync(dto);
                TempData["Success"] = "Adım başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            catch (BusinessValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProcess(int id)
        {
            try
            {
                await _processService.TDeleteAsync(id);
                TempData["Success"] = "Adım başarıyla silindi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
