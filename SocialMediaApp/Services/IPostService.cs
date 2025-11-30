// IPostService.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SocialApp.Models;

// Analogy: Imports necessary types. 'using SocialApp.Models;' is crucial here, 
// as it allows the interface to use the 'Post' data structure you defined earlier.

namespace SocialApp.Services
{
    // Analogy: The namespace logically groups service contracts.

    public interface IPostService
    {
        // Analogy: An **Interface** is similar to a **TypeScript Interface** or a **Contract** // that a JavaScript class must adhere to. It defines the public methods/API 
        // that any implementing class must provide. 
        Task<List<Post>> GetRecentPostsAsync();
        // Analogy: This defines an asynchronous method that any implementing class (like PostService) 
        // MUST implement.
        // - `Task`: C#'s standard for asynchronous operations, similar to a **JavaScript Promise**.
        // - `<List<Post>>`: Specifies the type that the Task/Promise will resolve with—a list (array) 
        //   of Post objects.
        // - `GetRecentPostsAsync()`: The method signature.
        // JS Analogy: `getRecentPosts(): Promise<Post[]>;` 
        // (A function that returns a Promise which resolves to an array of Post objects.)
        Task AddPostAsync(Post post);
        // Analogy: Defines an asynchronous method to add a new Post.
        // - `Task`: Indicates an asynchronous operation that doesn't return a specific value (similar to `void`).
        // - `(Post post)`: Specifies that the method takes one argument, which must be a 'Post' object.
        // JS Analogy: `addPost(post: Post): Promise<void>;`
        // (An async function that takes a Post object and saves it.)
    }
}