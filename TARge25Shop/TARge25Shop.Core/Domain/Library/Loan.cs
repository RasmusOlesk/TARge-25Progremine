namespace TARge25Shop.Core.Domain
{
    public class Loan
    {
        public Guid Id { get; set; }

        // Võõrvõtmed (Foreign Keys)
        public Guid BookId { get; set; }
        public Guid ReaderId { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; } 

       
        public Book? Book { get; set; }
        public Reader? Reader { get; set; }
    }
}