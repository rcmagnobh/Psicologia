using Psicare.Infrastructure;
using Psicare.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuração de serviços MVC
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<Psicare.Web.Filters.AuthFilter>();
builder.Services.AddSingleton<IAssetContentService, AssetContentService>();

// Sessão para autenticação do usuário logado
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Camada Infrastructure (EF Core + Serviços)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=psicare.db";
builder.Services.AddInfrastructure(connectionString, useSqlite: true);

var app = builder.Build();

// Inicializa banco de dados e seed
await DependencyInjection.InitializeDatabaseAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
