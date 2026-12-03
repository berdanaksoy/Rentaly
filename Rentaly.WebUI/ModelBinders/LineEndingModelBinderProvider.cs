using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace Rentaly.WebUI.ModelBinders
{
    public class LineEndingModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType != typeof(string))
                return null;

            var loggerFactory = context.Services.GetRequiredService<ILoggerFactory>();
            var defaultBinder = new SimpleTypeModelBinder(typeof(string), loggerFactory);
            return new LineEndingModelBinder(defaultBinder);
        }
    }
}