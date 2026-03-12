using BlazorApp_Rooms.Components;
using DomainMajani.Commands;
using DomainMajani.Queries;
using FrameworkMajani.Queries;
using MajaniFramework.Commands;
using MajaniRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register Repository and Command/Query services
builder.Services.AddSingleton<Repository>();
builder.Services.AddScoped<ICreateRoom, CreateRoom>();
builder.Services.AddScoped<IUpdateRoom, UpdateRoom>();
builder.Services.AddScoped<IDeleteRoom, DeleteRoom>();
builder.Services.AddScoped<IGetAllRooms, GetAllRooms>();
builder.Services.AddScoped<IGetRoomByNumber, GetRoomByNumber>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();