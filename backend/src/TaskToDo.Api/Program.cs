using TaskToDo.Api.Authentication;
using TaskToDo.Api.Common;
using TaskToDo.Api.Features.Tasks.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("FrontendDevelopment");
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapDevelopmentLoginEndpoint();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .WithTags("Health")
    .Produces(StatusCodes.Status200OK);

app.MapTaskEndpoints();

app.Run();

public partial class Program;
