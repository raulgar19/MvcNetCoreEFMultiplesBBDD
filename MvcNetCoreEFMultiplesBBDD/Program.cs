using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Repositories;
using MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosSqlServer>();
//builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosOracle>();
builder.Services.AddTransient<IRepositoryEmpleados, RepositoryEmpleadosMySQL>();

//string connectionStringSql = builder.Configuration.GetConnectionString("SqlEmpleados");
//builder.Services.AddDbContext<EmpleadosContext>(options => options.UseSqlServer(connectionStringSql));

//string connectionStringOracle = builder.Configuration.GetConnectionString("OracleEmpleados");
//builder.Services.AddDbContext<EmpleadosContext>(options => options.UseOracle(connectionStringOracle));

string connectionStringMySQL = builder.Configuration.GetConnectionString("MySQLEmpleados");
builder.Services.AddDbContext<EmpleadosContext>(options => options.UseMySQL(connectionStringMySQL));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
