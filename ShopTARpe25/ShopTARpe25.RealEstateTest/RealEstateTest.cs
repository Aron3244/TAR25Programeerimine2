

using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using System.Net;
using System.Reflection.Metadata;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            // Arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            //Act Siin tuleb kutsuda RealEstate Create meetod esile
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
        }

        //teha test, kus otsib ankeeti id alusel, aga seda ei ole andmebaasis
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            //Arrange
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            Guid wrongGuid = Guid.NewGuid();

            //Act
            await Svc<IRealEstateServices>().DetailAsync(databaseGuid);

            //Assert
            //vastupidist loogikat tuleb kasutada
            Assert.NotEqual(wrongGuid, databaseGuid);
        }

        [Fact]
        //mul on vaja testida DetailAsync meetotit
        //leiab ankeeti ülesse ehk õige id ostsib
        public async Task Should_GetByIdRealestate_WhenReturnEqual()
        {
            //See guid on juba andmebaasis olemas ankeedi juures
            Guid databaseGuid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");
            //kui vajutad nupule, siis see guid saadetakse andmebaasii, mida võrreldakse
            Guid guid = Guid.Parse("d3661e93-4701-40a7-9770-ef18cd3a3253");


            await Svc<IRealEstateServices>().DetailAsync(guid);

            Assert.Equal(databaseGuid, guid);
        }

        //kustutamise meetotit on vaja testida. Andmebaasi on ankeet, mida
        //tahan ära kustutada

        [Fact]
        //vaja oleks mockida ankeeti ehk teha meetod, kus on nakeedi andmed
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            RealEstateDto dto = MockRealEstateData();
            


            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate.Id);
          

            //võrdlen id-sid, kas kustutsin sllle ära, mis olid andmebaasis

            Assert.Equal(addRealEstate.Id, deleteRealEstate.Id);
        }

        //mul on kask ankeeti loodud ja ühe kustutan ära 
        //assertis võrdlen, kas need kask on ühesugused
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealestate()
        {
            //arrange
            var dto = MockRealEstateData();

            //act
            var realEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var realEstate2 = await Svc<IRealEstateServices>().Create(dto);

            var result = await Svc<IRealEstateServices>().Delete((Guid)realEstate2.Id);

            //assert
            Assert.NotEqual(realEstate1.Id, result.Id);
        }


        //uupendab andmeid
        [Fact]
        public async Task Should_UpdateByIdRealEstate_WhenUpdateData()
        {
            Guid guid = new Guid("d3661e93-4701-40a7-9770-ef18cd3a3253");

            RealEstateDto dto = MockRealEstateData();
            RealEstateDto domain = new();

            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "Updata location";
            domain.RoomNumber = 2;
            domain.BuildingType = "FLat";
            domain.CreatedAt = DateTime.Now;
            domain.ModifiedAt = DateTime.Now;

           await Svc<IRealEstateServices>().Update(dto);

            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //DoseNotMatch tahab string andmentüüpi
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);


        }
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2


            RealEstateDto dto = MockRealEstateDataUpdate();
            RealEstateDto dto2 = MockRealEstateData2();


           var CreateRealeEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(dto2);




            Assert.DoesNotMatch(CreateRealeEstate.Address, result.Address);
            Assert.NotEqual(CreateRealeEstate.ModifiedAt, result.ModifiedAt);
        }

        // kasutame ankeeti, kus kõik andmed on NULL
        //Tuleb kasutada create ja update 

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion3()
        {
            RealEstateDto dto = MockRealEstateData();

            RealEstateDto NullDto = MockRealEstateNull();


            var CreateRealeEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(NullDto);

            Assert.NotEqual(CreateRealeEstate.Id, result.Id);
            Assert.NotEqual(CreateRealeEstate.Address, result.Address);
        }

        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativeArea_WhenAreaIsnegative()
        {
            //arrange
            RealEstateDto dto = MockRealEstateNegativeAreaData();
            //act
           var CreateNegativeArea = await Svc<IRealEstateServices>().Create(dto);
            //assert
            //kontrolime, et kas loodud kinnisvara objekt aksepteerib negatiivset pindala
            Assert.NotNull(CreateNegativeArea);
        }

        //test kontrollib, et kas RealEstate kustutamisel
        //kaob ankeet süsteemis
        //tuleb kasutada assertis equal ja null
        [Fact]
        public async Task Should_RemoveRealEstateFromDatabase_WhenDelete()
        {
            RealEstateDto dto = MockRealEstateData();

            var CreateRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var DeleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)CreateRealEstate.Id);

            var reuslt = await Svc<IRealEstateServices>().DetailAsync((Guid)CreateRealEstate.Id);

            Assert.Equal(CreateRealEstate.Id, DeleteRealEstate.Id);
            Assert.Null(reuslt);


        }



        //test kontrollib, et RealEstate Roomnumber-i uuendamisel muutuks see DB-s ära
        [Fact]
        public async Task Should_RealEstateRoomnumberUpdate_WhenUpdateNr()
        {
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto UpdateRoomnumber = MockRealEstateDataUpdate();

            var CreateRealEstate = await Svc<IRealEstateServices>().Create(dto);

            UpdateRoomnumber.RoomNumber = 10;
            //kasutame creat-int, et välitida

            var RoomnuberUpdate = await Svc<IRealEstateServices>().Update(UpdateRoomnumber);

            Assert.Equal(10, RoomnuberUpdate.RoomNumber);
            Assert.NotEqual(CreateRealEstate.RoomNumber, RoomnuberUpdate.RoomNumber);




        }

        //kontrollime, kus ModifierAt muutub peal uuendamist

        [Fact]
        public async Task Should_RealEstateModifierAtUpdate_WhenUpdateData()
        {
            

            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            var Update = await Svc<IRealEstateServices>().Update(MockRealEstateData2());

            Assert.NotEqual(create.ModifiedAt, Update.ModifiedAt);

        }

        //[Fact]
        //public async Task Should_RealEstate_WithTest()
        //{
        //     Arrange
        //    RealEstateDto dto = MockRealEstateData();
        //    RealEstateDto updateData = MockRealEstateData2();
        //    RealEstateDto invalidDto = new()
        //    {
        //        Area = 50,
        //        Address = null,
        //        RoomNumber = 1,
        //        BuildingType = null,
        //    };

        //     Act
        //    var create = await Svc<IRealEstateServices>().Create(dto);

        //    updateData.Id = create.Id;
        //    var update = await Svc<IRealEstateServices>().Update(updateData);

        //    await Svc<IRealEstateServices>().Delete((Guid)create.Id);
        //    var deletedResult = await Svc<IRealEstateServices>().DetailAsync((Guid)create.Id);

        //    dto.Address = null;
        //    dto.BuildingType = null;

        //     Assert
        //    Assert.NotNull(create);
        //    Assert.InRange(create.Area.Value, 1, 1000);
        //    Assert.Equal(updateData.Area, update.Area);
        //    Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        //    await Assert.ThrowsAsync<DbUpdateException>(async () =>
        //        await Svc<IRealEstateServices>().Create(dto));
        //    Assert.Null(deletedResult);
        //}

        //teha test, kus kogu ankeedis on väärtused null ka lisada andmebaasi
        //NotNull

        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate()
        {

            RealEstateDto dto = MockRealEstateNull();

            var result = await Svc<IRealEstateServices>().Create(dto);

            Assert.NotNull(result);


        }

        [Fact]
        public async Task Should_ReturnRealEstate_WhenCorrectDataDetailsAsync()
        {
            //arrange
            var dto = MockRealEstateData();

            //Act
            var create = await Svc<IRealEstateServices>().Create(dto);
            var detail = await Svc<IRealEstateServices>().DetailAsync((Guid)create.Id);


            //Assert
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Area, detail.Area);
            Assert.Equal(create.Address, detail.Address);
            Assert.Equal(create.RoomNumber, detail.RoomNumber);
            Assert.Equal(create.BuildingType, detail.BuildingType);
        

        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataIsValid()
        {
            var dto = MockRealEstateData();

            var create = await Svc<IRealEstateServices>().Create(dto);


            Assert.IsType<int>(create.RoomNumber);
            Assert.IsType<string>(create.Address);
            Assert.IsType<DateTime>(create.CreatedAt);
        }

        [Fact]
        public async Task Should_DeleteRealEstateImgaes_WhendeleteRealEstate()
        {
            var dto = MockRealEstateData();

            var created = await Svc<IRealEstateServices>().Create(dto);

            var db = Svc<ShopTARpe25Context>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "Bart.jpg",
                ImageData = new byte[] {1, 2, 3, 4}
            });

            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "S.jpg",
                ImageData = new byte[] { 5, 6, 7, 8 }
            });
            await db.SaveChangesAsync();

            //act
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //ASSERT
            var leftovers = db.FileToDatabases.Where(x => x.RealEstateId == created.Id).ToList();

            Assert.Empty(leftovers);
        }



        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Address = "TestAadress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now

            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area =120.00,
                Address = "SampleAadress",
                RoomNumber = 8,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now

            };
        }

        private RealEstateDto MockRealEstateNull()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt =null,
                ModifiedAt = null

            };
        }

        private RealEstateDto MockRealEstateNegativeAreaData()
        {
            return new RealEstateDto
            {
                Area = -11,
                Address = "Negative location",
                RoomNumber = 1,
                BuildingType = "negative",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now

            };
        }

        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 100.00,
                Address = "WoodLand",
                RoomNumber = 2,
                BuildingType = "Mansion",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now

            };
        }




    }
}
