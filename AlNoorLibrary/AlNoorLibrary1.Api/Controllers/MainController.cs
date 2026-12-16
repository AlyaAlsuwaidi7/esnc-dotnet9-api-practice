using AlNoorLibrary.Api;
using AlNoorLibrary1.Api.Data;
using AlNoorLibrary1.Api.Models;
using AlNoorLibrary1.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AlNoorLibrary.Api.Controllers
{
    [Route("api")]
    [ApiController]
    public class MainController : ControllerBase
    {
        private readonly LibraryDbContext _context;
        public MainController(LibraryDbContext context)
        {
            _context = context;
        }
        [HttpGet("books")]
        public IActionResult Get(string? category)
        {
            var result = _context.Book.Include(x => x.Category).ToList();
            if (category != null)
                result = result.Where(x => x.Category?.Name == category).ToList();

            var books = result.Select(x => new { x.BookId, x.Title, x.Author, x.Isbn, Category = x.Category?.Name }).ToList();
            return Ok(books);
        }
        [HttpGet("books/{id}")]
        public IActionResult GetById(int id)
        {
            var book = _context.Book.FirstOrDefault(x => x.BookId == id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }
        [HttpPost("books")]
        public IActionResult CreateBook(Book newBook)
        {
            if (newBook.Title.Length > 120)
                return BadRequest("Title must be 120 characters or less.");
            if (newBook.Author.Length > 80)
                return BadRequest("Author must be 80 characters or less.");
            var book = _context.Book.FirstOrDefault(x => x.Isbn == newBook.Isbn);
            if (book != null)
                return Conflict("This ISBN already exists.");
            var category = _context.Category.FirstOrDefault(x => x.CategoryId == newBook.CategoryId); //Im using categoryid and not name because they didnt ask, only use name when its asked because theres a whole class just so i use categoryid to reference name
            if (category == null)
                return BadRequest("Category must exist.");
            if (newBook.TotalCopies < 1)
                return BadRequest("Total copies must be at least 1.");

            _context.Book.Add(newBook);
            _context.SaveChanges();

            return Created(nameof(Get), newBook);
        }

        [HttpPut("books/{id}")]
        public IActionResult Update(int id, Book update) //Didn't add ISBN because we can't edit ISBN
        {
            var newBook = _context.Book.FirstOrDefault(x => x.BookId == id); // i wrote newBook for reference, because whatever's created is all with the other books too, i understand it this way for line 73
            if (newBook == null)
                return NotFound();
            if (update.Title.Length > 120)
                return BadRequest("Title must be 120 characters or less.");
            if (update.Author.Length > 80)
                return BadRequest("Author must be 80 characters or less.");
            var book = _context.Book.FirstOrDefault(x => x.Isbn == newBook.Isbn);
            if (book == null)
                return BadRequest("Book must have an existing ISBN.");
            var category = _context.Category.FirstOrDefault(x => x.CategoryId == update.CategoryId); //Im using categoryid and not name because they didnt ask, only use name when its asked because theres a whole class just so i use categoryid to reference name
            if (category == null)
                return BadRequest("Category must exist.");
            if (update.TotalCopies < 1)
                return BadRequest("Total copies must be at least 1.");
            newBook.Title = update.Title;
            newBook.Author = update.Author;
            newBook.CategoryId = update.CategoryId;
            newBook.TotalCopies = update.TotalCopies;

            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("books/{id}")]
        public IActionResult Delete(int id)
        {
            var book = _context.Book.FirstOrDefault(x => x.BookId == id); //checks if the book we want to delete exists or not
            if (book == null)
                return NotFound();
            var loan = _context.Loan.FirstOrDefault(x => x.BookId == id && x.Status == "Open"); //checks if the book is still on loan
            if (loan != null)
                return Conflict("This book is still on loan");
            var loans = _context.Loan.Where(x => x.BookId == id).ToList();
            _context.Loan.RemoveRange(loans); //we used removerange cause each book can have more than one loan id(counts how many times the book has been loaned)
            _context.Book.Remove(book);

            _context.SaveChanges();
            return NoContent();

        } //FirstOrDefault automatically gives the results in a list, Where doesn't so we should add .ToList

        [HttpGet("members/search")]
        public IActionResult Search(string name)//name refers to part of full name or email
        {
            var result = _context.Member.ToList();
            if (name != null)
                name = name.ToLower(); //ToLower(); ignore captial and small letters
            result = result.Where(x => x.FullName.ToLower().Contains(name) || x.Email.ToLower().Contains(name)).ToList();//although i used or, if both are correct both will appear
            return Ok(result);
        }

        [HttpPost("loans/{id}/return")]
        public IActionResult Return(int id, [FromBody] JsonElement body)//this returnedon is the one the user writes
        {
            DateOnly returnedOn = DateOnly.Parse(body.GetProperty("returnedOn").GetString());
            var loan = _context.Loan.FirstOrDefault(x => x.LoanId == id);
            if (loan == null)
                return NotFound();
            if (loan.Status != "Open")
                return Conflict("Only an open loan can be returned");
            if (returnedOn < loan.BorrowedOn)//this returnedOn is the actual one
                return BadRequest("Return date cannot be before borrowed date.");
            int daysLate = returnedOn.DayNumber - loan.DueOn.DayNumber;
            decimal fee = LateFeeCalculator.CalculateFee(daysLate);
            loan.ReturnedOn = returnedOn;
            loan.LateFee = fee;
            loan.Status = "Returned";

            _context.SaveChanges();
            return Ok(loan);
        }

        [HttpGet("loans/overdue")]
        public IActionResult GetOverdue(DateOnly asOf)
        {
            var result = _context.Loan.Where(x => x.Status == "Open" && x.DueOn < asOf).ToList();
            var overdueLoans = result.Select(x => new
            {
                loanId = x.LoanId,
                bookTitle = x.Book?.Title,
                memberName = x.Member?.FullName,
                dueOn = x.DueOn,
                daysLate = asOf.DayNumber - x.DueOn.DayNumber,
                fee = LateFeeCalculator.CalculateFee(asOf.DayNumber - x.DueOn.DayNumber)
            }).OrderByDescending(x => x.daysLate).ToList();
            return Ok(overdueLoans);
        }
    }
}
