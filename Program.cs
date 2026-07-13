using BlazorSignalRChat.Components;
using BlazorSignalRChat.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Razor Components + interactive server-side rendering
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// SignalR for the real-time chat hub
builder.Services.AddSignalR();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Chat hub endpoint used by the client-side HubConnection
app.MapHub<ChatHub>("/chathub");

app.Run();
