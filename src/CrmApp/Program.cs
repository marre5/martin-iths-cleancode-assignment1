using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddSingleton<INoteRepository, InMemoryNoteRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IWelcomeMailer, ConsoleWelcomeMailer>();

builder.Services.AddSingleton<IPricingRule, StandardPricing>();
builder.Services.AddSingleton<IPricingRule, PremiumPricing>();
builder.Services.AddSingleton<IPricingRule, VipPricing>();
builder.Services.AddSingleton<IPricingRule, PartnerPricing>();
builder.Services.AddSingleton<IPriceCalculator, PriceCalculator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
