using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PostAPI.DTOs;
using PostAPI.Services;

namespace PostAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly PostService _postService;

        //inject PostService into the controller
        public PostsController(PostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _postService.GetAllPosts();

            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var post = await _postService.GetPostById(id);

            if (post == null)
            {
                return NotFound();
            }

            return Ok(post);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePostDTO postDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var post = await _postService.CreatePost(postDTO);

            return StatusCode(StatusCodes.Status201Created, post);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,UpdatePostDTO postDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool updated = await _postService.UpdatePost(id, postDTO);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _postService.DeletePost(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
