using System.Text.Json;
using PostAPI.DTOs;
using PostAPI.Models;

namespace PostAPI.Services
{
    public class PostService
    {
        private readonly string _filePath = Path.Combine("Data", "posts.json");

        private async Task<List<Post>> ReadPosts()
        {
            if (!File.Exists(_filePath))
                return new List<Post>();

            string json = await File.ReadAllTextAsync(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Post>();

            return JsonSerializer.Deserialize<List<Post>>(json) ?? new List<Post>();
        }

        private async Task SavePosts(List<Post> posts)
        {
            string json = JsonSerializer.Serialize(posts, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<Post>> GetAllPosts()
        {
            return await ReadPosts();
        }

        public async Task<Post?> GetPostById(int id)
        {
            List<Post> posts = await ReadPosts();

            return posts.FirstOrDefault(p => p.Id == id);
        }

        public async Task<Post> CreatePost(CreatePostDTO dto) // Create

        {
            List<Post> posts = await ReadPosts();

            int newId = posts.Any() ? posts.Max(p => p.Id) + 1 : 1;

            Post post = new Post
            {
                Id = newId,
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            posts.Add(post);

            await SavePosts(posts);

            return post;
        }

        public async Task<bool> UpdatePost(int id, UpdatePostDTO dto) // Update

        {
            List<Post> posts = await ReadPosts();

            Post? post = posts.FirstOrDefault(p => p.Id == id);

            if (post == null)
                return false;

            post.Title = dto.Title;
            post.Content = dto.Content;
            post.UpdatedAt = DateTime.UtcNow;

            await SavePosts(posts);

            return true;
        }

        public async Task<bool> DeletePost(int id) //Delete
        {
            List<Post> posts = await ReadPosts();

            Post? post = posts.FirstOrDefault(p => p.Id == id);

            if (post == null)
                return false;

            posts.Remove(post);

            await SavePosts(posts);

            return true;
        }
    }
}