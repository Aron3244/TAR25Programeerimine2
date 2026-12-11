using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using ShopTARpe25.ApplicationServices.Services;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace ShopTARpe25.LibraryTest
{
 
    public abstract class TestBase
    {
        protected IServiceProvider ServiceProvider { get; set; }

        // xUnit teeb IGA TESTI JAOKS UUE TestBase objekti.
        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        public virtual void SetupServices(IServiceCollection services)
        {

            services.AddScoped<IBookServices, LibaryService>();

          
         
            var uniqueDbName = "TEST_" + Guid.NewGuid();

            services.AddDbContext<ShopTARpe25Context>(x =>
            {
                x.UseInMemoryDatabase(uniqueDbName);

                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        }

        // Abimeetod: küsib teenuse tüübi järgi.
        protected T Svc<T>()
        {
            return ServiceProvider.GetService<T>();
        }

        // Väike kast, kus paneme ettevalmistatud asjad,
        // et test saaks neid hiljem kasutada.
        protected class SeedData
        {
            public Book BookA { get; set; }
            public Book BookB { get; set; }
            public Book BookC { get; set; }
            public Reader ReaderA { get; set; }
            public Loan ActiveLoanB { get; set; }
        }


        // Teeb täpselt need andmed, mis ülesandes on tabelis:
        // 3 raamatut, 1 lugeja ja 1 aktiivne laenutus (raamat B).
        protected async Task<SeedData> SeedAsync()
        {
            var db = Svc<ShopTARpe25Context>();

            var bookA = new Book
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };
            var bookB = new Book
            {
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false   
            };
            var bookC = new Book
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };
            var readerA = new Reader
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            db.Books.AddRange(bookA, bookB, bookC);
            db.Readers.Add(readerA);
            await db.SaveChangesAsync(); 

            var loan = new Loan
            {
                BookId = bookB.Id,
                ReaderId = readerA.Id,
                LoanDate = DateTime.Now.AddDays(-3),
                ReturnDate = null 
            };
            db.Loans.Add(loan);
            await db.SaveChangesAsync();

            return new SeedData
            {
                BookA = bookA,
                BookB = bookB,
                BookC = bookC,
                ReaderA = readerA,
                ActiveLoanB = loan
            };
        }
    }
}