using System;
using System.ComponentModel.DataAnnotations;

namespace MyNewApi.Models
{
    public class CreateMovieRequest
    {
        [Required(ErrorMessage = "Название фильма обязательно")]
        [StringLength(100, MinimumLength =1, ErrorMessage = "Название должно быть от 1 до 100 символов")]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2026, ErrorMessage ="Год должен быть от {1} до {2}")]
        public int Year { get; set; }
        public bool Watched { get; set; }
    }
}