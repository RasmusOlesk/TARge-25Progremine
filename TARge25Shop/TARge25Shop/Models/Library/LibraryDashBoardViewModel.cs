namespace TARge25Shop.Models.Library
{
    public class LibraryDashboardViewModel
    {
        public List<BookViewModel> Books { get; set; } = new();
        public List<ReaderViewModel> Readers { get; set; } = new();
        public List<LoanViewModel> Loans { get; set; } = new();

        public string ActiveFilterDescription { get; set; } = "Kõik raamatud ja laenutused";
        public int? SearchYear { get; set; }
        public string? SearchTitle { get; set; }
        public Guid? SelectedReaderId { get; set; }
    }
}