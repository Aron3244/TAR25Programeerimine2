using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace ShopTARpe25.LibraryTest
{
    public class LibraryTests : TestBase
    {
      
        // X1: Uus raamat salvestub ja on kohe "saadaval".
    
        [Fact]
        public async Task Should_AddBook_AndSetIsAvailableTrue()
        {
            // Arrange 
            var dto = new BookDto
            {
                Title = "Uus raamat",
                Author = "Test Autor",
                PublishedYear = 2024
            };

            // Act 
            var added = await Svc<IBookServices>().Create(dto);

            // Assert 
            var db = Svc<ShopTARpe25Context>();
            var fromDb = await db.Books.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == added.Id);

            Assert.NotNull(fromDb);                       // raamat leiti üles
            Assert.Equal("Uus raamat", fromDb.Title);     
            Assert.True(fromDb.IsAvailable);              // raamat on saadaval
        }

        //  2 Otsime raamatuid ilmumisaasta järgi.
 
        [Fact]
        public async Task Should_ReturnBooksAAndC_WhenSearchingByYear2020()
        {
            // Arrange: paneme riiulisse raamatud A, B ja C.
            var seed = await SeedAsync();

            // Act: küsime ainult 2020. aasta raamatuid.
            var result = (await Svc<IBookServices>().GetBooksByYear(2020)).ToList();

            // Assert: A ja C on listis, B ei ole.
            Assert.Equal(2, result.Count);
            Assert.Contains(result, b => b.Id == seed.BookA.Id);
            Assert.Contains(result, b => b.Id == seed.BookC.Id);
            Assert.DoesNotContain(result, b => b.Id == seed.BookB.Id);
        }


        // 3: Otsime raamatut pealkirja järgi.
      
        [Fact]
        public async Task Should_ReturnCorrectBook_WhenTitleExists_AndNullWhenMissing()
        {
            var seed = await SeedAsync();

            var found = await Svc<IBookServices>().GetBookByTitle("Andmebaaside alused");
            var notFound = await Svc<IBookServices>().GetBookByTitle("Seda raamatut pole olemas");

            Assert.NotNull(found);
            Assert.Equal(seed.BookB.Id, found.Id);
            Assert.Equal("Jaan Kask", found.Author);
            Assert.Null(notFound);
        }

  
        // 4: Aktiivsed laenutused.
       

        [Fact]
        public async Task Should_ReturnOnlyActiveLoan_NotReturnedOne()
        {
            // Arrange: meil on juba üks aktiivne laenutus (raamat B).
            // Lisame veel ühe laenutuse, mis on JUBA tagasi toodud (raamat A).
            var seed = await SeedAsync();
            var db = Svc<ShopTARpe25Context>();

            var returnedLoan = new Loan
            {
                BookId = seed.BookA.Id,
                ReaderId = seed.ReaderA.Id,
                LoanDate = DateTime.Now.AddDays(-10),
                ReturnDate = DateTime.Now.AddDays(-5)
            };
            db.Loans.Add(returnedLoan);
            await db.SaveChangesAsync();

            // Act: küsime Kati laenutused ja praegu väljalaenatud raamatud.
            var allLoans = (await Svc<IBookServices>()
                .GetLoansByReaderId(seed.ReaderA.Id)).ToList();
            var activeLoans = allLoans.Where(l => l.ReturnDate == null).ToList();
            var loanedBooks = (await Svc<IBookServices>()
                .GetCurrentlyLoanedBooks()).ToList();

            // Assert: Katil on kokku 2 laenutust, aga aktiivne on ainult 1 (raamat B).
            Assert.Equal(2, allLoans.Count);
            Assert.Single(activeLoans);
            Assert.Equal(seed.ActiveLoanB.Id, activeLoans[0].Id);
            Assert.DoesNotContain(activeLoans, l => l.Id == returnedLoan.Id);

            // Väljalaenatud raamatute hulgas on ainult B, mitte A.
            Assert.Single(loanedBooks);
            Assert.Equal(seed.BookB.Id, loanedBooks[0].Id);
        }

        
        // 5: Pealkirja muutmine.
   
      
        [Fact]
        public async Task Should_KeepNewTitle_AfterUpdatingTitle()
        {
            // Arrange: raamat A on riiulis vana nimega.
            // Update muudab ka autorit ja aastat, seega anname need samad kaasa.
            var seed = await SeedAsync();
            var dto = new BookDto
            {
                Id = seed.BookA.Id,
                Title = "Tarkvara testimine 2. trükk",
                Author = seed.BookA.Author,
                PublishedYear = seed.BookA.PublishedYear
            };

            // Act: muudame raamatu A nime.
            var updated = await Svc<IBookServices>().Update(dto);

            // Assert
            var db = Svc<ShopTARpe25Context>();
            var fromDb = await db.Books.AsNoTracking()
                .FirstAsync(b => b.Id == seed.BookA.Id);

            Assert.NotNull(updated);
            Assert.Equal("Tarkvara testimine 2. trükk", fromDb.Title);
            Assert.NotEqual("Tarkvara testimine", fromDb.Title);
            Assert.Equal("Mari Tamm", fromDb.Author); // autor jäi samaks
        }

        // 6: Raamatu tagastamine.
        [Fact]
        public async Task Should_SetReturnDate_AndMakeBookAvailable_WhenReturningBook()
        {
            // Arrange: raamat B on Kati käes.
            var seed = await SeedAsync();

            // Act: Kati toob raamatu tagasi.
            var result = await Svc<IBookServices>().ReturnBook(seed.ActiveLoanB.Id);

            // Assert: vaatame laenutust ja raamatut andmebaasist.
            var db = Svc<ShopTARpe25Context>();
            var loan = await db.Loans.AsNoTracking()
                .FirstAsync(l => l.Id == seed.ActiveLoanB.Id);
            var book = await db.Books.AsNoTracking()
                .FirstAsync(b => b.Id == seed.BookB.Id);

            Assert.NotNull(result);          // teenus ei andnud tühja vastust
            Assert.NotNull(loan.ReturnDate); // tagastamise kuupäev on nüüd olemas
            Assert.True(book.IsAvailable);   // raamat on jälle saadaval
        }

        // 7: Lugeja lisamine
        [Fact]
        public async Task Should_AddReader_AndFindReaderInList()
        {
            // Arrange: uue lugeja andmed.
            var dto = new ReaderDto
            {
                FullName = "Peeter Pirn",
                Email = "peeter.pirn@example.test"
            };

            // Act: lisame lugeja ja küsime kõigi lugejate nimekirja.
            var created = await Svc<IBookServices>().CreateReader(dto);
            var allReaders = (await Svc<IBookServices>().GetAllReaders()).ToList();

            // Assert: Peeter on nimekirjas ja andmed on õiged.
            var found = allReaders.FirstOrDefault(r => r.Id == created.Id);

            Assert.NotNull(found);
            Assert.Equal("Peeter Pirn", found.FullName);
            Assert.Equal("peeter.pirn@example.test", found.Email);
        }

        
        // 8 Kustutamise reegel.
   
        [Fact]
        public async Task Should_NotDeleteBookWithActiveLoan_ButDeleteBookWithoutLoan()
        {
            // Arrange: raamat B on laenutatud, raamat C pole kunagi laenutatud.
            var seed = await SeedAsync();

            // Act: proovime kustutada mõlemat.
            var deletedB = await Svc<IBookServices>().Delete(seed.BookB.Id);
            var deletedC = await Svc<IBookServices>().Delete(seed.BookC.Id);

            // Assert: raamat B jäi alles, raamat C kadus.
            var db = Svc<ShopTARpe25Context>();

            Assert.False(deletedB); // teenus ütles "ei"
            Assert.NotNull(await db.Books.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == seed.BookB.Id));

            Assert.True(deletedC);  // teenus ütles "jah"
            Assert.Null(await db.Books.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == seed.BookC.Id));
        }
    }
}