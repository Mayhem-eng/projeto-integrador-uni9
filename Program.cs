using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.Data;
using Pizzaria.Infra;
using Pizzaria.Models;
using Pizzaria.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC: antiforgery em todo POST e preço aceito com vírgula ou ponto.
builder.Services.AddControllersWithViews(opcoes =>
{
    opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    opcoes.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
    opcoes.ModelBindingMessageProvider.UsarPortugues();
});

// Session: usada pelo carrinho de compras e pelo login.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opcoes =>
{
    opcoes.Cookie.Name = ".Pizzaria.Sessao";
    opcoes.Cookie.HttpOnly = true;
    opcoes.Cookie.IsEssential = true;
    opcoes.Cookie.SameSite = SameSiteMode.Lax;
    opcoes.IdleTimeout = TimeSpan.FromHours(2);
});
builder.Services.AddHttpContextAccessor();

// Acesso a dados
builder.Services.AddSingleton<Banco>();
builder.Services.AddScoped<CategoriaRepositorio>();
builder.Services.AddScoped<ProdutoRepositorio>();
builder.Services.AddScoped<UsuarioRepositorio>();
builder.Services.AddScoped<PedidoRepositorio>();
builder.Services.AddScoped<InicializadorBanco>();

// Regras de negócio
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<CarrinhoService>();

var app = builder.Build();

// Cria as tabelas e a carga inicial antes de atender requisições.
using (var escopo = app.Services.CreateScope())
{
    escopo.ServiceProvider.GetRequiredService<InicializadorBanco>().Inicializar();
}

var culturaBrasil = new CultureInfo("pt-BR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaBrasil),
    SupportedCultures = new[] { culturaBrasil },
    SupportedUICultures = new[] { culturaBrasil }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Painel}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
