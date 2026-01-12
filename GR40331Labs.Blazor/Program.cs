using GR40331Labs.Blazor.Components;
using GR40331Labs.Blazor.Services;
using GR40331Labs.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Регистрируем HttpClient для API
builder.Services.AddHttpClient<IProductService<ContestParticipant>, ApiProductService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7002/");
    Console.WriteLine("API настроен на: https://localhost:7002/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();