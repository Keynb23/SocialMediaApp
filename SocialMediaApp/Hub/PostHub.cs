// PostHub.cs
using Microsoft.AspNetCore.SignalR;
// Analogy: Imports the core SignalR library needed for creating hubs.
using SocialApp.Models;
using SocialApp.Services;

namespace SocialApp.Hubs
{
    // Analogy: Grouping the real-time communication classes.

    public class PostHub : Hub
    {
        // Analogy: This class IS your server-side socket handler. 
        // - `: Hub`: Inheriting from the SignalR 'Hub' base class gives your class all the 
        //   methods and properties needed to manage connections and send messages to clients.
        // JS Analogy: The entire **PostHub** is like the main server-side logic in a 
        // **Socket.IO** server (`io.on('connection', (socket) => { ... })`).

        // --- Dependency Injection ---

        private readonly IPostService _postService;
        // Analogy: A private variable to hold an instance of the Post Service.

        public PostHub(IPostService postService)
        {
            // Analogy: **Constructor Injection**. SignalR automatically finds the registered 
            // implementation of `IPostService` (which is `PostService`) and passes it in here.
            // This is how the Hub gets access to your application logic (saving posts).
            // JS Analogy: `constructor(postService) { this.postService = postService; }`
            _postService = postService;
        }

        // --- Client-to-Server Methods ---

        // Method clients call to post a new message
        public async Task NewPost(Post post)
        {
            // Analogy: This is a function that clients can **call** directly over the persistent connection.
            // Maps to: connection.invoke("NewPost", postObject) on the JavaScript client.
            // JS Analogy: `socket.on('NewPost', async (post) => { ... })`

            // 1. Save the post to the database via the service layer
            await _postService.AddPostAsync(post);
            // Analogy: Calls the service implementation to save the data in the in-memory list.

            // 2. Broadcast the newly saved post to ALL connected clients
            await Clients.All.SendAsync("ReceivePost", post);
            // Analogy: This is the **broadcasting** mechanism—the core of real-time communication.
            // - `Clients.All`: Targets every client currently connected to this Hub.
            // - `SendAsync("ReceivePost", post)`: Executes a method named **"ReceivePost"** //   on all targeted clients, passing the new `post` object as an argument.
            // JS Analogy: `io.emit("ReceivePost", post)` or `socket.broadcast.emit("ReceivePost", post)`
        }

        // --- Targeted Communication ---

        // Optional: Method to send a private message to a specific user
        public async Task SendDirectMessage(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveDM", message);
            // Analogy: This shows SignalR's ability to **target specific users**.
            // - `Clients.User(userId)`: Targets only the client connections authenticated 
            //   with that specific `userId`.
            // JS Analogy: `io.to(userId).emit("ReceiveDM", message)`
        }
    }
}