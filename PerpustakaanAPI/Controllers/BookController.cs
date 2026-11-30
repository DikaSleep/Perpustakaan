using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PerpustakaanAPI.Data;
using PerpustakaanAPI.Model;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace PerpustakaanAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookController : ControllerBase
    {
        private readonly perpusContext dbc;
        public BookController(perpusContext context)
        {
            dbc = context;
        }

       [HttpGet("GetBook")]
        public IActionResult Getbook()
        {
            var user = User.FindFirstValue("userid");

            if(user == null)
            {
                return BadRequest("Token Tidak ditemukan");
            }

            var book =  dbc.Books.Select(u => new
            {
                u.Id,
                u.Title,
                u.Author,
                u.PublishedYear,
                u.Stock,
                u.CategoryId

            }).ToList();

            return Ok(book);
        }

        [HttpPost("CreateBook")]
        [Authorize (Roles = "admin")]
        public async Task<IActionResult> Createbook(CreateBooks result)
        {
            var user = User.FindFirstValue("userId");
            
            if(result.Title == null)
            {
                return BadRequest("Tidak boleh kosong");
            }

            if (result.Author == null)
            {
                return BadRequest("Tidak boleh kosong");
            }
            if (result.PublishedYear == null)
            {
                return BadRequest("Tidak boleh kosong");
            }

            if (result.Stock == null)
            {
                return BadRequest("Tidak boleh kosong");
            }

            if (result.categoryId == null)
            {
                return BadRequest("Tidak boleh kosong");
            }

            var book = new Book
            {
                Title = result.Title,
                Author = result.Author,
                PublishedYear = result.PublishedYear,
                Stock = result.Stock,
                CategoryId = result.categoryId
            };

            dbc.Books.Add(book);

            await dbc.SaveChangesAsync();

            return Ok(new
            {
                message = "berhasil DIbuat",
                data = book
            });
            

        }

        [HttpPut("UpdateBook/{id}")]
        [Authorize (Roles = "admin")]
        public async Task<IActionResult> UpdateBook (int id, CreateBooks result)
        {

            var user = User.FindFirstValue("userId");

            var book =  await dbc.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound("Buku tidak ditemukan");
            }

            book.Title = result.Title;
            book.Author = result.Author;
            book.PublishedYear = result.PublishedYear;
            book.Stock = result.Stock;
            book.CategoryId = result.categoryId;

            await dbc.SaveChangesAsync();

            return Ok(book);


        }


        [HttpDelete("books/{id}")]
        [Authorize (Roles = "admin")]
        public async Task<IActionResult> Delete(int id)
        {

            var user = User.FindFirstValue("userId");

            var book = await dbc.Books.FindAsync (id);

            if(book == null)
            {
                return BadRequest("Buku tidak ditemukan");
            }

            dbc.Books.Remove(book);

            await dbc.SaveChangesAsync();

            return Ok("berhasil dihapus");
        }

        public class CreateBooks
        {
            [Required] public string Title { get; set; }
            [Required] public string Author { get; set; }
            [Required] public int PublishedYear { get; set; }

            [Required]public int Stock { get; set; }
            [Required] public int categoryId { get; set; }
        }
    }

}
