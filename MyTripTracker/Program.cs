using Microsoft.AspNetCore.Authentication.Cookies;
using MyTripTrackerLibrary.Service;
using DatabaseLibrary.Storage;
using DatabaseLibrary.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<IStorageManager, DatabaseManager>();
builder.Services.AddScoped<IServiceValidator, ServiceValidator>();
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<TripManager>();
builder.Services.AddScoped<LandmarkManager>();
builder.Services.AddScoped<TripProcessor>();
builder.Services.AddScoped<ConferenceManager>();
builder.Services.AddScoped<NoteManager>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie( options =>
    {
        options.LoginPath = new PathString("/LogIn");
        //TODO: Add Access Denied Path
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
