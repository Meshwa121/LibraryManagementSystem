using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Models
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Librarian> Librarians { get; set; } = null!;
        public DbSet<LoginUser> Logins { get; set; } = null!;
        public DbSet<Magazine> Magazines { get; set; } = null!;
        public DbSet<Newspaper> Newspapers { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 1, Title = "The Pragmatic Programmer", Author = "Andrew Hunt and David Thomas", ISBN = "978-0201616224", PublishedDate = new DateTime(2021, 10, 30), IsAvailable = true },
                new Book { BookId = 2, Title = "Design Pattern using C#", Author = "Robert C. Martin", ISBN = "978-0132350884", PublishedDate = new DateTime(2023, 8, 1), IsAvailable = true },
                new Book { BookId = 3, Title = "Mastering ASP.NET Core", Author = "Pranaya Kumar Rout", ISBN = "978-0451616235", PublishedDate = new DateTime(2022, 11, 22), IsAvailable = true },
                new Book { BookId = 4, Title = "SQL Server with DBA", Author = "Rakesh Kumar", ISBN = "978-4562350123", PublishedDate = new DateTime(2020, 8, 15), IsAvailable = true }
            );

            modelBuilder.Entity<LoginUser>().HasData(
                new LoginUser { Id = 1, Username = "admin", Password = "12345", Role = "Admin" },
                new LoginUser { Id = 2, Username = "mycodingproject", Password = "myc546", Role = "Student" },
                new LoginUser { Id = 3, Username = "my", Password = "myc", Role = "Librarian" }
            );

            modelBuilder.Entity<Librarian>().HasData(
                new Librarian { LibrarianId = 1, Name = "Sarah Connor", Age = 34, Phone = "555-0201" },
                new Librarian { LibrarianId = 2, Name = "John Doe", Age = 28, Phone = "555-0202" },
                new Librarian { LibrarianId = 3, Name = "Michael Scott", Age = 45, Phone = "555-0203" },
                new Librarian { LibrarianId = 4, Name = "Ellen Ripley", Age = 39, Phone = "555-0204" },
                new Librarian { LibrarianId = 5, Name = "James Bond", Age = 40, Phone = "555-0205" }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, StudentName = "Alice Johnson", Email = "alice.j@email.com", Phone = "555-0101" },
                new Student { StudentId = 2, StudentName = "Bob Smith", Email = "bob.smith@email.com", Phone = "555-0102" },
                new Student { StudentId = 3, StudentName = "Charlie Brown", Email = "charlie.b@email.com", Phone = "555-0103" },
                new Student { StudentId = 4, StudentName = "Diana Prince", Email = "diana.p@email.com", Phone = "555-0104" },
                new Student { StudentId = 5, StudentName = "Evan Wright", Email = "evan.w@email.com", Phone = "555-0105" }
            );
        }
    }
}