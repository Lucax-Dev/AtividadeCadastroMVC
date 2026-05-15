using FUTEBOL_MVC.context;       // Onde está o seu ClubeDBContext
using FUTEBOL_MVC.Repositories;  // Onde está o seu ClubeRepository
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços de Controller e View
builder.Services.AddControllersWithViews();

// 1. Configuração do Banco de Dados (Contexto)
builder.Services.AddDbContext<ClubeDBContext>(option =>
  option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registro do Repositório (Injeção de Dependência)
builder.Services.AddScoped<ClubeRepository>();

var app = builder.Build();

// Configurações do ambiente (Pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Clube/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// No .NET 9 ou superior usa-se MapStaticAssets, mas o UseStaticFiles é o padrão
app.UseStaticFiles(); 

// 3. Rota Padrão - Alterado de 'Filme' para 'Clube'
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Clube}/{action=Index}/{id?}");

app.Run();