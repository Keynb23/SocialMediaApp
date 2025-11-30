using Microsoft.AspNetCore.Mvc;
using SocialApp.Models;
using SocialApp.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SocialApp.Controllers
{
    // Analogy: This defines the base route for all methods in this class: /api/posts
    [Route("api/[controller]")] 
    [ApiController] // Tells ASP.NET Core this is an API controller
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        // Analogy: Dependency Injection - The PostService is automatically provided here.
        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        // Analogy: Maps to a GET request at the full route: /api/Posts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetRecentPosts()
        {
            // Analogy: Calls the service layer to get the data.
            var posts = await _postService.GetRecentPostsAsync();
            
            // Returns the list of posts with a 200 OK status.
            return Ok(posts); 
        }
    }
}