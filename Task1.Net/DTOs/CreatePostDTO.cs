using System.ComponentModel.DataAnnotations;

namespace PostAPI.DTOs
{
    public class CreatePostDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Content { get; set; }
    }
}
