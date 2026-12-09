using APH.SiteHub.Gateway;
using APH.SiteHub.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddGateway();
var app = builder.Build();
app.UseGateway();
app.Run();
