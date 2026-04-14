var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("FrontendPolicy");

app.MapGet("/", () =>
{
    const string html = """
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <title>Todo API</title>
        <style>
            body {
                font-family: Arial, sans-serif;
                background: #f5f7fb;
                color: #1f2937;
                margin: 0;
                padding: 40px 20px;
            }
            main {
                max-width: 720px;
                margin: 0 auto;
                background: #ffffff;
                border-radius: 16px;
                padding: 32px;
                box-shadow: 0 12px 32px rgba(15, 23, 42, 0.08);
            }
            h1 {
                margin-top: 0;
            }
            code, a {
                color: #0f766e;
            }
            ul {
                line-height: 1.8;
            }
        </style>
    </head>
    <body>
        <main>
            <h1>Finals_Q1 Todo API</h1>
            <p>The backend is running successfully.</p>
            <p>Available endpoints:</p>
            <ul>
                <li><a href="/api/todos"><code>GET /api/todos</code></a></li>
                <li><code>POST /api/todos</code></li>
                <li><code>PUT /api/todos/{id}</code></li>
                <li><code>DELETE /api/todos/{id}</code></li>
            </ul>
            <p>You can now click <code>http://localhost:5000</code> after running the project.</p>
        </main>
    </body>
    </html>
    """;

    return Results.Content(html, "text/html");
});

app.MapControllers();

app.Run();
