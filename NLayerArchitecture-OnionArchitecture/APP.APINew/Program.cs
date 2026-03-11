using App.Application.Extensions;
using App.Persistence.Extensions;
using APP.APINew.Extensions;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle


//dbcontext eklendi repository extension ile
builder.Services.AddRepositories(builder.Configuration).AddServices(builder.Configuration);


// Add services to the container.
builder.Services.AddControllersWithFiltersExt().AddSwaggerExt().AddExceptionHandlerExt().AddCacheExt().AddFilterExt(); 

var app = builder.Build();

app.UseConfigurePipelineExt();

app.MapControllers();

app.Run();
