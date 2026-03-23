using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyNewApi.Data;
using MyNewApi.Models;
using System.Security.Claims;

namespace MyNewApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovieController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovie()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var movies = await _context.Movies
                .Where(m => m.UserId == int.Parse(userId))
                .ToListAsync();

            return movies;
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> CreateMovie(CreateMovieRequest request)
        {
            var movie = new Movie
            {
                Title = request.Title,
                Year = request.Year,
                Watched = request.Watched,
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier))
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(int id)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id && m.UserId == int.Parse(userId));


            if (movie==null) return NotFound();
            return movie;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie(int id, CreateMovieRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id && m.UserId == int.Parse(userId));

            if (movie == null) return NotFound();

            movie.Title = request.Title;
            movie.Year = request.Year;
            movie.Watched = request.Watched;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> ToogleMovie(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id && m.UserId == int.Parse(userId));

            if (movie == null)
            {
                return NotFound();
            }

            movie.Watched = !movie.Watched;
            await _context.SaveChangesAsync();
            return Ok(movie);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id && m.UserId == int.Parse(userId));
            
            
            if (movie == null) return NotFound();
            

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}