using System;
using System.ComponentModel.DataAnnotations;

namespace MySocialApp.Models
{
    public enum PostVisibility
    {
        Public,
        Private,
        FriendsOnly
    }

    public class Post
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; }
        [Required] public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public PostVisibility Visibility { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
