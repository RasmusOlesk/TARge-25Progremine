using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly TARge25ShopContext _context;

        public LibraryService(TARge25ShopContext context)
        {
            _context = context;
        }


        public async Task<List<BookDto>> GetAllBooksAsync()
        {
            return await _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                })
                .ToListAsync();
        }

        public async Task<List<ReaderDto>> GetAllReadersAsync()
        {
            return await _context.Readers
                .Select(r => new ReaderDto
                {
                    Id = r.Id,
                    FullName = r.FullName,
                    Email = r.Email
                })
                .ToListAsync();
        }

        public async Task<List<LoanDto>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .OrderByDescending(l => l.LoanDate)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.Book != null ? l.Book.Title : string.Empty,
                    ReaderId = l.ReaderId,
                    ReaderName = l.Reader != null ? l.Reader.FullName : string.Empty,
                    LoanDate = l.LoanDate,
                    ReturnDate = l.ReturnDate
                })
                .ToListAsync();
        }

        public async Task<BookDto> AddBookAsync(BookDto dto)
        {
            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Author = dto.Author,
                PublishedYear = dto.PublishedYear,
                IsAvailable = true
            };

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            dto.Id = book.Id;
            dto.IsAvailable = book.IsAvailable;
            return dto;
        }

        public async Task<List<BookDto>> GetBooksByYearAsync(int year)
        {
            return await _context.Books
                .Where(b => b.PublishedYear == year)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                })
                .ToListAsync();
        }

        public async Task<BookDto?> GetBookByTitleAsync(string title)
        {
            return await _context.Books
                .Where(b => b.Title.ToLower() == title.ToLower())
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<BookDto>> GetBorrowedBooksAsync()
        {
            return await _context.Books
                .Where(b => !b.IsAvailable)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    PublishedYear = b.PublishedYear,
                    IsAvailable = b.IsAvailable
                })
                .ToListAsync();
        }

        public async Task<List<LoanDto>> GetLoansByReaderAsync(Guid readerId)
        {
            return await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .Where(l => l.ReaderId == readerId)
                .OrderByDescending(l => l.LoanDate)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.Book != null ? l.Book.Title : string.Empty,
                    ReaderId = l.ReaderId,
                    ReaderName = l.Reader != null ? l.Reader.FullName : string.Empty,
                    LoanDate = l.LoanDate,
                    ReturnDate = l.ReturnDate
                })
                .ToListAsync();
        }

        public async Task<BookDto?> UpdateBookTitleAsync(Guid bookId, string newTitle)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return null;

            book.Title = newTitle;
            await _context.SaveChangesAsync();

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };
        }

        public async Task<LoanDto> BorrowBookAsync(Guid bookId, Guid readerId)
        {
            var book = await _context.Books.FindAsync(bookId)
                ?? throw new InvalidOperationException("Raamatut ei leitud.");

            var reader = await _context.Readers.FindAsync(readerId)
                ?? throw new InvalidOperationException("Lugejat ei leitud.");

            if (!book.IsAvailable)
                throw new InvalidOperationException("Raamat on juba välja laenutatud.");

            book.IsAvailable = false;

            var loan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = bookId,
                ReaderId = readerId,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            return new LoanDto
            {
                Id = loan.Id,
                BookId = loan.BookId,
                BookTitle = book.Title,
                ReaderId = loan.ReaderId,
                ReaderName = reader.FullName,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            };
        }

        public async Task<LoanDto?> ReturnBookAsync(Guid loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null || loan.ReturnDate != null) return null;

            loan.ReturnDate = DateTime.Now;

            if (loan.Book != null)
            {
                loan.Book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return new LoanDto
            {
                Id = loan.Id,
                BookId = loan.BookId,
                BookTitle = loan.Book?.Title ?? string.Empty,
                ReaderId = loan.ReaderId,
                ReaderName = loan.Reader?.FullName ?? string.Empty,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            };
        }

        public async Task<bool> DeleteBookAsync(Guid bookId)
        {
            var book = await _context.Books
                .Include(b => b.Loans)
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null) return false;

            if (!book.IsAvailable || book.Loans.Any())
            {
                throw new InvalidOperationException("Raamatut ei saa kustutada, sest see on laenutatud või sellega on seotud laenutuste ajalugu.");
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ReaderDto> AddReaderAsync(ReaderDto dto)
        {
            var reader = new Reader
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email
            };

            await _context.Readers.AddAsync(reader);
            await _context.SaveChangesAsync();

            dto.Id = reader.Id;
            return dto;
        }
    }
}
