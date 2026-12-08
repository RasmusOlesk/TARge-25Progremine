using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.RealEstateTest;
using TARge25Shop.RealEstateTest.Mock;

namespace TARge25ShopRealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //arrange
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Location = "Test location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);

        }

        //testime detailAsync. Ei leia andmebaasist ülesse ankeeti
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsNotEqual()
        {
            //arrange


            var first = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var second = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act

            var realResult = await Svc<IRealEstateServices>().DetailAsync((Guid)second.Id);

            //assert
            Assert.NotNull(realResult);
            Assert.NotEqual(first.Id, realResult.Id);
        }



        // detailAsync testida ja kasutada Assert.Equal
        [Fact]
        public async Task Should_GetByIdRealEstate_WhenReturnsEqual()
        {
            //arrange
            var first = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var second = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var realResult = await Svc<IRealEstateServices>().DetailAsync((Guid)second.Id);

            //assert
            Assert.NotNull(realResult);
            Assert.Equal(second.Id, realResult.Id);
        }

        //teha Delete testimine ja Assert.Equal
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //act
            var result = await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);

            //assert
            Assert.NotNull(result);
            Assert.Equal(createdRealEstate.Id, result.Id);
        }


        //teha Delete testimine nr 2 ja Assert.NotEqual
        //ei kustuta valet ankeeti
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealEstate()
        {
            //arrange
            var first = await Svc<IRealEstateServices>().Create(MockRealEstateData());
            var second = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var delete = await Svc<IRealEstateServices>().Delete((Guid)second.Id);
            var details2 = await Svc<IRealEstateServices>().DetailAsync((Guid)second.Id);
            var details1 = await Svc<IRealEstateServices>().DetailAsync((Guid)first.Id);

            //assert
            //kontrollisime ega ei kustutanud esimest teise asemel
            Assert.NotEqual(first.Id, delete.Id);
            //tahame teada, kas ikka kustutas details2 ära
            Assert.Null(details2);
            //details1 ei tohtinud ära kustutada
            Assert.NotNull(details1);
        }

        //Create testimine, aga NULL väärtustega sisestada andmed
        [Fact]
        public async Task ShouldNot_AddNullRealEstate_WhendidNotAddData()
        {
            //arrange
            RealEstateDto dto = MockRealEstateWithNullData();

            //act & assert
            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            {
                await Svc<IRealEstateServices>().Create(dto);
            });
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataTypeIsValid()
        {
            // arrange
            RealEstateDto dto = MockRealEstateData();

            // act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // assert
            Assert.NotNull(result);
            Assert.IsType<int>(result.RoomNumber);
            Assert.IsType<string>(result.Location);
            Assert.IsType<DateTime>(result.CreatedAt);

            //IsType kasutada RoomNumber, Location ja CreatedAt
        }

        [Fact]
        public async Task Should_DeleteRelatedImages_WhenDeleteRealEstate()
        {
            // arrange
            var dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            // Lisame ankeedile seotud pildi DB-sse
            var file = new FileToDatabase
            {
                Id = Guid.NewGuid(),
                ImageTitle = "TestImage.jpg",
                ImageData = new byte[] { 1, 2, 3 },
                RealEstateId = createdRealEstate.Id
            };

            var dbContext = Svc<TARge25ShopContext>(); // Asenda oma tegeliku DbContext nimega
            await dbContext.FileToDatabases.AddAsync(file); // Asenda oma tegeliku DbSet nimega
            await dbContext.SaveChangesAsync();

            // act
            var deletedRealEstate = await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);

            // assert
            var remainingImages = await dbContext.FileToDatabases
                .Where(x => x.RealEstateId == createdRealEstate.Id)
                .ToListAsync();

            Assert.NotNull(deletedRealEstate);
            Assert.Empty(remainingImages);
        }

        [Theory]
        [InlineData(55.3, 2, "Tallinn", "Apartment")]
        [InlineData(120.0, 4, "Tartu", "House")]
        public async Task Should_CreateRealEstate_WithProvidedValues(double area, int roomnumber, string location, string buildingType)
        {
            //arrange
            var dto = new RealEstateDto
            {
                Area = area,
                RoomNumber = roomnumber,
                Location = location,
                BuildingType = buildingType
            };

            //act
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.NotNull(result);
            Assert.Equal(area, result.Area);
            Assert.Equal(roomnumber, result.RoomNumber);
            Assert.Equal(buildingType, result.BuildingType);
            Assert.InRange(result.RoomNumber, 1, 20);
        }

        [Theory]
        [InlineData(true)]  // Testib juhtu, kus objekt on andmebaasis olemas
        [InlineData(false)] // Testib juhtu, kus otsitakse olematu ID-ga objekti
        public async Task Should_ReturnRealEstate_WhenSearchById(bool objectExists)
        {
            //arrange
            Guid id;

            if (objectExists)
            {
                var created = await Svc<IRealEstateServices>().Create(
                    new RealEstateDto
                    {
                        Area = 75.0,
                        RoomNumber = 3,
                        Location = "Asd",
                        BuildingType = "House"
                    });

                id = (Guid)created.Id;
            }
            else
            {
                id = Guid.NewGuid();
            }

            //act
            var result = await Svc<IRealEstateServices>().DetailAsync(id);

            //assert
            if (objectExists)
            {
                Assert.NotNull(result);
                Assert.Equal(id, result.Id);
            }
            else
            {
                Assert.Null(result);
            }
        }






        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 150.0,
                Location = "Sample Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateDataWithGuid()
        {
            return new RealEstateDto
            {
                Id = Guid.Parse("bfb2060d-b6cf-454d-9721-9c7ea2240d79"),
                Area = 199.0,
                Location = "Guid Location",
                RoomNumber = 5,
                BuildingType = "Guid",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now
            };
        }

        private RealEstateDto MockRealEstateWithNullData()
        {
            return new RealEstateDto
            {
                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }


    }
}