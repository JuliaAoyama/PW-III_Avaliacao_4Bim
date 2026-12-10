using BrincaSpace.Data;
using BrincaSpace.Repository;
using BrincaSpace.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("A conexão Database não foi configurada.");

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IBrinquedoRepository, BrinquedoRepository>();
builder.Services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    database.Database.Migrate();

    // Cria a conta inicial e armazena a senha usando o mesmo hash Argon2
    // utilizado pelo fluxo normal de cadastro e login.
    const string emailInicial = "julia@gmail.com";
    const string senhaInicial = "1234";
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    var usuarioInicial = database.Usuarios
        .FirstOrDefault(usuario => usuario.Email == emailInicial);

    if (usuarioInicial is null)
    {
        database.Usuarios.Add(new BrincaSpace.Models.Usuario
        {
            Nome = "julia",
            Email = emailInicial,
            Senha = hasher.Hash(senhaInicial),
            NivelPermissao = 1,
            DataCadastro = new DateTime(2026, 12, 1, 10, 34, 33)
        });
        database.SaveChanges();
    }
    else if (usuarioInicial.Senha == senhaInicial)
    {
        // Corrige o registro criado anteriormente com senha em texto puro.
        usuarioInicial.Senha = hasher.Hash(senhaInicial);
        database.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
