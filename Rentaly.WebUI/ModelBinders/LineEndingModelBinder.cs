using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Rentaly.WebUI.ModelBinders
{
    public class LineEndingModelBinder : IModelBinder
    {
        private readonly IModelBinder _innerBinder;

        public LineEndingModelBinder(IModelBinder innerBinder)
        {
            _innerBinder = innerBinder;
        }

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            await _innerBinder.BindModelAsync(bindingContext);

            if (bindingContext.Result.IsModelSet && bindingContext.Result.Model is string text)
            {
                bindingContext.Result = ModelBindingResult.Success(text.Replace("\r\n", "\n"));
            }
        }
    }
}