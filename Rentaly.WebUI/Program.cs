using Microsoft.Extensions.WebEncoders;
using Rentaly.BusinessLayer.Container;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRentalyServices(builder.Configuration);

builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    options.ModelBindingMessageProvider
        .SetValueMustNotBeNullAccessor(_ => "Bu alan boş bırakılamaz.");
    options.ModelBindingMessageProvider
        .SetAttemptedValueIsInvalidAccessor((value, field) => $"'{value}' geçerli bir değer değil.");
    options.ModelBindingMessageProvider
        .SetValueIsInvalidAccessor(value => $"'{value}' geçersiz.");
    options.ModelBindingMessageProvider
        .SetMissingBindRequiredValueAccessor(field => $"{field} alanı gönderilmedi.");
});

builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();