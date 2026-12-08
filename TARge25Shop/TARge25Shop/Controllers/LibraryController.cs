using Microsoft.AspNetCore.Mvc;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Models.Library;

namespace TARge25Shop.Controllers
{
    public class LibraryController : Controller
    {
        private readonly ILibraryService _libraryService;

        public LibraryController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? year, string? title, bool onlyBorrowed = false, Guid? readerId = null)
        {
            List<BookDto> bookDtos;
            List<LoanDto> loanDtos;
            string filterDescription = "Kõik raamatud ja laenutused";

            if (year.HasValue)
            {
                bookDtos = await _libraryService.GetBooksByYearAsync(year.Value);
                filterDescription = $"Raamatud ilmumisaastaga: {year.Value}";
            }
            else if (!string.IsNullOrWhiteSpace(title))
            {
                var singleBook = await _libraryService.GetBookByTitleAsync(title);
                bookDtos = singleBook != null ? new List<BookDto> { singleBook } : new List<BookDto>();
                filterDescription = $"Otsing pealkirja järgi: '{title}'";
            }
            else if (onlyBorrowed)
            {
                bookDtos = await _libraryService.GetBorrowedBooksAsync();
                filterDescription = "Praegu laenutuses olevad raamatud (IsAvailable = false)";
            }
            else
            {
                bookDtos = await _libraryService.GetAllBooksAsync();
            }

            if (readerId.HasValue && readerId.Value != Guid.Empty)
            {
                loanDtos = await _libraryService.GetLoansByReaderAsync(readerId.Value);
                filterDescription += " | Valitud lugeja laenutused";
            }
            else
            {
                loanDtos = await _libraryService.GetAllLoansAsync();
            }

            var readerDtos = await _libraryService.GetAllReadersAsync();

            var vm = new LibraryDashboardViewModel
            {
                Books = bookDtos.Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                }).ToList(),
                Readers = readerDtos.Select(r => new ReaderViewModel
                {
                    Id = r.Id,
                    FullName = r.FullName,
                    Email = r.Email
                }).ToList(),
                Loans = loanDtos.Select(l => new LoanViewModel
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.BookTitle,
                    ReaderId = l.ReaderId,
                    ReaderName = l.ReaderName,
                    LoanDate = l.LoanDate,
                    ReturnDate = l.ReturnDate
                }).ToList(),
                ActiveFilterDescription = filterDescription,
                SearchYear = year,
                SearchTitle = title,
                SelectedReaderId = readerId
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(string title, string author, int publishedYear)
        {
            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(author))
            {
                await _libraryService.AddBookAsync(new BookDto
                {
                    Title = title,
                    Author = author,
                    PublishedYear = publishedYear
                });
                TempData["Success"] = "Raamat edukalt lisatud (saadavus: true).";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddReader(string fullName, string email)
        {
            if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(email))
            {
                await _libraryService.AddReaderAsync(new ReaderDto
                {
                    FullName = fullName,
                    Email = email
                });
                TempData["Success"] = "Lugeja edukalt lisatud.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTitle(Guid bookId, string newTitle)
        {
            if (!string.IsNullOrWhiteSpace(newTitle))
            {
                await _libraryService.UpdateBookTitleAsync(bookId, newTitle);
                TempData["Success"] = "Raamatu pealkiri muudetud.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> BorrowBook(Guid bookId, Guid readerId)
        {
            try
            {
                await _libraryService.BorrowBookAsync(bookId, readerId);
                TempData["Success"] = "Raamat välja laenutatud.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ReturnBook(Guid loanId)
        {
            await _libraryService.ReturnBookAsync(loanId);
            TempData["Success"] = "Raamat märgitud tagastatuks.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBook(Guid bookId)
        {
            try
            {
                await _libraryService.DeleteBookAsync(bookId);
                TempData["Success"] = "Raamat kustutatud.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
