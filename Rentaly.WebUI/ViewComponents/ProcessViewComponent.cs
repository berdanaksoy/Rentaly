using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;

namespace Rentaly.WebUI.ViewComponents
{
    public class ProcessViewComponent : ViewComponent
    {
        private readonly IProcessService _processService;

        public ProcessViewComponent(IProcessService processService)
        {
            _processService = processService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _processService.TGetListAsync();

            if (values.Count == 0)
                return Content(string.Empty);

            return View(values);
        }
    }
}