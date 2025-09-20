using MySocialApp.Models;
using System.ComponentModel.DataAnnotations;

namespace MySocialApp.ViewModels
{
    public class PostViewModel
    {
        [Required(ErrorMessage = "Введите заголовок")]
        [StringLength(100, ErrorMessage = "Заголовок не может быть длиннее 100 символов")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Введите текст поста")]
        [StringLength(1000, ErrorMessage = "Текст поста слишком длинный")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Выберите видимость поста")]
        public PostVisibility Visibility { get; set; } = PostVisibility.Public;
    }
}
