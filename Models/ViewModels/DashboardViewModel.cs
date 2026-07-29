namespace LibraryManagement.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalMagazines { get; set; }
        public int TotalNewspapers { get; set; }
        public int TotalMembers { get; set; }
        public int TotalLibrarians { get; set; }
        public int TotalCategories { get; set; }
        public int ActiveBorrows { get; set; }
        public List<RecentActivityItem> RecentActivity { get; set; } = new();
    }

    public class RecentActivityItem
    {
        public string? BookTitle { get; set; }
        public string? BorrowerName { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}