var app = WebApplication.Create(args);

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run("http://localhost:5000");
