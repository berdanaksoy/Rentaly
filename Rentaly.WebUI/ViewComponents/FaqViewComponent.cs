using Microsoft.AspNetCore.Mvc;
using Rentaly.BusinessLayer.Abstract;

namespace Rentaly.WebUI.ViewComponents
{
    public class FaqViewComponent : ViewComponent
    {
        private readonly IFaqService _faqService;

        public FaqViewComponent(IFaqService faqService)
        {
            _faqService = faqService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _faqService.TGetListAsync();

            if (values.Count == 0)
                return Content(string.Empty);

            return View(values);
        }
    }
}