using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;

namespace Rentaly.WebUI.ViewComponents
{
    public class AwardViewComponent : ViewComponent
    {
        private readonly IAwardService _awardService;
        public AwardViewComponent(IAwardService awardService)
        {
            _awardService = awardService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _awardService.TGetListAsync();
            if (values.Count == 0)
                return Content(string.Empty);
            return View(values);
        }
    }
}
