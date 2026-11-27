using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;

namespace Rentaly.WebUI.ViewComponents
{
    public class OurFeatureViewComponent : ViewComponent
    {
        private readonly IOurFeatureService _ourFeatureService;

        public OurFeatureViewComponent(IOurFeatureService ourFeatureService)
        {
            _ourFeatureService = ourFeatureService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _ourFeatureService.TGetListAsync();

            if (values.Count == 0)
                return Content(string.Empty);

            return View(values);
        }
    }
}