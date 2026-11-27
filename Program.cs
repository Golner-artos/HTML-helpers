var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

app.UseRouting();
app.UseSession();
app.MapRazorPages();

app.Run();


public record Question(string Text, string[] Answers, int CorrectIndex);

public static class QuizData
{
    public static readonly List<Question> Questions = new()
    {
        new("Какой язык программирования используется в ASP.NET Core?",
            new[] { "C#", "Java", "Python", "PHP" }, 0),

        new("Как называется файл точки входа в шаблоне ASP.NET Core?",
            new[] { "Startup.cs", "Program.cs", "Main.html", "App.config" }, 1),

        new("Какой атрибут Tag-хелпера привязывает поле ввода к свойству модели?",
            new[] { "asp-action", "asp-route", "asp-for", "asp-page" }, 2),

        new("Какое расширение имеют файлы Razor-страниц?",
            new[] { ".html", ".razor.cs", ".aspx", ".cshtml" }, 3),

        new("Какой HTTP-метод обычно используется для отправки данных формы?",
            new[] { "GET", "POST", "HEAD", "TRACE" }, 1),

        new("Какой метод подключает маршруты Razor Pages?",
            new[] { "MapRazorPages", "UseRazor", "AddRoutes", "MapPages" }, 0),

        new("В какой папке по умолчанию хранятся статические файлы?",
            new[] { "static", "public", "wwwroot", "assets" }, 2),

        new("Что означает аббревиатура MVC?",
            new[] { "Model-View-Component", "Module-View-Controller", "Main-View-Code", "Model-View-Controller" }, 3),
    };
}
