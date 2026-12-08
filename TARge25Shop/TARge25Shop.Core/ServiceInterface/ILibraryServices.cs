using TARge25Shop.Core.Dto;

namespace TARge25Shop.Core.ServiceInterface
{
    public interface ILibraryService
    {
        
        Task<List<BookDto>> GetAllBooksAsync();
        Task<List<ReaderDto>> GetAllReadersAsync();
        Task<List<LoanDto>> GetAllLoansAsync();

        
        Task<BookDto> AddBookAsync(BookDto dto);

        
        Task<List<BookDto>> GetBooksByYearAsync(int year);
        Task<BookDto?> GetBookByTitleAsync(string title);
        Task<List<BookDto>> GetBorrowedBooksAsync();
        Task<List<LoanDto>> GetLoansByReaderAsync(Guid readerId);

        
        Task<BookDto?> UpdateBookTitleAsync(Guid bookId, string newTitle);
        Task<LoanDto> BorrowBookAsync(Guid bookId, Guid readerId);
        Task<LoanDto?> ReturnBookAsync(Guid loanId);
        Task<bool> DeleteBookAsync(Guid bookId);
        Task<ReaderDto> AddReaderAsync(ReaderDto dto);
    }
}
