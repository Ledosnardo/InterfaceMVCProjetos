using Microsoft.EntityFrameworkCore;
using Trabalho.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add services to the container
builder.Services.AddControllersWithViews();

// 🔹 Banco de dados (InMemory)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProjetosDB"));

// 🔹 Injeção de dependência (Repository)
builder.Services.AddScoped<IProjetoRepository, ProjetoRepository>();

var app = builder.Build();

// 🔹 Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseStaticFiles();

// 🔹 Rotas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Projeto}/{action=Index}/{id?}");


// 💥🔥 AQUI ESTÁ O QUE FALTAVA (SEED)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.EnsureCreated();

    if (!context.Projetos.Any())
    {
        context.Projetos.AddRange(
            new Projeto
            {
                Nome = "Sistema Acadêmico",
                Sigla = "SISAC",
                Ano = DateTime.Now.Year,
                Status = StatusProjeto.EmDesenvolvimento
            },
            new Projeto
            {
                Nome = "Controle Financeiro",
                Sigla = "FIN",
                Ano = DateTime.Now.Year,
                Status = StatusProjeto.Implantado
            }
        );

        context.SaveChanges();
    }
}

app.Run();