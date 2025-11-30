// PostService.cs
using SocialApp.Models;
using SocialApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Standard C# imports. 'System.Linq' is important here for array manipulation (like 'map', 'filter', 'sort').

namespace SocialMediaApp.Services
{
    // Analogy: Grouping the actual service implementation.

    public class PostService : IPostService
    {
        // Analogy: This is the **Implementation**. It's the class that follows the rules/methods 
        // defined in the 'IPostService' contract.
        // - `public class PostService`: Defines the concrete class.
        // - `: IPostService`: The **colon** signifies that this class is **implementing** the interface.
        //   JS/TS Analogy: `class PostService implements IPostService { ... }`

        // --- Data Storage ---

        private readonly List<Post> _posts = new();
        // Analogy: This is the **In-Memory Data Store** (your "database" for this example).
        // - `private`: Only accessible within this class (like a private variable).
        // - `readonly`: Can only be assigned during declaration or in the constructor (prevents accidental reassignment).
        // - `List<Post>`: A C# generic type for a list (array) that specifically holds 'Post' objects.
        // - `_posts = new()`: Initializes it as an empty list. The underscore prefix (`_`) is a convention for private fields.
        // JS Analogy: `private posts: Post[] = [];` 
        // React Analogy: This is like a piece of state managed by a **Context Provider** or **Redux Store**, but in this simple example, it's just an array inside the service object.

        // --- Interface Methods Implementation ---

        public Task<List<Post>> GetRecentPostsAsync()
        {
            // Analogy: This implements the first required method from IPostService.

            // Return the most recent posts (for simplicity, returning all)
            return Task.FromResult(_posts.OrderByDescending(p => p.Timestamp).ToList());
            // - `_posts.OrderByDescending(p => p.Timestamp)`: Uses LINQ (Language Integrated Query) 
            //   to sort the posts.
            // JS Analogy: `this.posts.sort((a, b) => b.timestamp - a.timestamp)`
            // - `.ToList()`: Converts the sorted sequence back into a standard `List<Post>`.
            // - `Task.FromResult(...)`: Since we're not actually doing an async I/O operation (like a database query) 
            //   but just returning local data, we wrap the result in `Task.FromResult` to fulfill the 
            //   `Task<List<Post>>` (Promise of a Post array) contract defined in the interface.
            // JS Analogy: `return Promise.resolve(sortedPosts);`
        }

        public Task AddPostAsync(Post post)
        {
            // Analogy: This implements the second required method from IPostService.

            _posts.Add(post);
            // C# Analogy: Adds the new 'post' object to the internal list/array.
            // JS Analogy: `this.posts.push(post);`

            return Task.CompletedTask;
            // - `Task.CompletedTask`: Since the operation is synchronous (just modifying the local list) 
            //   and doesn't return data, we return this to fulfill the `Task` (Promise) contract 
            //   defined in the interface.
            // JS Analogy: `return Promise.resolve();`
        }
    }
}