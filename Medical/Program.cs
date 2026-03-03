using Medical.Application;
using Medical.Application.Mappings.Mapster;
using Scalar.AspNetCore;

using Medical.Infrastructure;
using Medical.Infrastructure.Data;
using Medical.Domain.Identity;
using Medical.Infrastructure.TokenServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Generic;

using Medical.Application.Services.Chat;
using Medical.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Dependency Injection
builder.Services.AddSignalR();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.RegisterMapsterConfig();
#endregion



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

 
}
app.UseHttpsRedirection();
app.MapHub<ChatHub>("/chatHub");
app.UseMiddleware<ExceptionMiddleware>();


app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
