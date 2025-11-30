// program.cs

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SocialApp.Hubs;
using SocialApp.Services;
using SocialMediaApp.Services;

// Think of these as 'import' statements in JavaScript:
// import { WebApplication, Builder } from 'aspnet-core';
// import { Services, Hosting } from 'extensions';

// (1) Initialize the Application Builder
// var builder = WebApplication.CreateBuilder(args); 
// Analogy: This is like the entry point where you initialize the main 'app' object, 
// e.g., 'const app = express();' or 'const root = createRoot(container);'
var builder = WebApplication.CreateBuilder(args);

// ---

// (2) Configure Services (Dependency Injection)
// Analogy: This entire section is where you configure global state, services, and 
// third-party libraries that will be available throughout your application. 
// Think of it as setting up your Redux store, context providers, or global utility imports.

builder.Services.AddControllers();
// Analogy: Registers services needed for API controllers (like setting up routing for REST endpoints).

builder.Services.AddSignalR();
// Analogy: Registers the core library/middleware for real-time communication (like importing and 
// initializing a WebSocket client/server library, e.g., 'socket.io').

builder.Services.AddSingleton<IPostService, PostService>();
// Analogy: **Dependency Injection (DI)**. This is a crucial concept.
// It's similar to setting up a global **Context Provider** or a **Redux Service Layer**.
// It says: "Whenever someone asks for the interface 'IPostService' (the contract/type), 
// give them an instance of the concrete class 'PostService' (the actual implementation)."
// 'AddSingleton' means a single instance is created and shared for the entire app's lifetime. 
// This is like a global service object you might export and import.

builder.Services.AddCors(options =>
{
    // Analogy: CORS is like a security policy to allow your client-side code 
    // (e.g., a React app running on a different URL/port) to make API calls to the server.
    // It's configuring what origins (domains) are allowed to access your API.
    options.AddPolicy("CorsPolicy",
        builder => builder.WithOrigins("http://127.0.0.1:5500/") // Replace with your frontend URL
                                                                // Analogy: Like setting a fetch header 'Access-Control-Allow-Origin'
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

var app = builder.Build();
// Analogy: This is where you finalize the configuration and create the runnable application instance.
// e.g., 'const app = configureAndCreateApp(builder);'

// ---

// (3) Configure HTTP Request Pipeline (Middleware)
// Analogy: This is like the **main router/Express middleware chain**. Every incoming request 
// passes through these functions in order.

app.UseCors("CorsPolicy");
// Analogy: Inserts the CORS security check into the request flow. 
// If the client's origin isn't allowed, the request is stopped here (e.g., app.use(corsMiddleware)).

app.UseRouting();
// Analogy: Sets up the routing capability. The application now knows how to match the request's URL 
// to a specific endpoint (like `app.use(express.router)`).

// ---

// (4) Map Endpoints (Controllers and SignalR Hubs)
// Analogy: This is where you define the specific URL paths and what code runs when they are hit.

app.MapHub<PostHub>("/posthub");
// Analogy: Creates a dedicated WebSocket-style endpoint for real-time SignalR communication.
// Similar to setting up your specific 'socket.io' listener path (e.g., 'io.on('connection', (socket) => { ... })').

app.MapControllers();
// Analogy: Maps all the endpoints defined in your API Controller classes (standard REST routes).
// e.g., defining `app.get('/api/posts', ...)` routes.

app.Run();
// Analogy: Starts the HTTP server, making the application accessible. 
// e.g., 'app.listen(port, () => console.log('Server running...'));'