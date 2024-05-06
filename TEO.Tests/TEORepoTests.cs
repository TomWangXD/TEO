//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using TEO.EFContexts;
//using TEO.EFModels;
//using TEO.Modules;
//using TEO.Modules.Repositories;
//using TEO.Tests.Mock;

//namespace TEORepositories;

//[TestClass]
//public class TEORepoTests
//{
//    private Mock<IDbContextFactory<TEOContext>> StubTEOContextFactory { get; set; } = null!;
//    private Mock<IConfiguration> StubConfig { get; set; } = null!;

//    [TestInitialize]
//    public void Init()
//    {
//        StubTEOContextFactory = new Mock<IDbContextFactory<TEOContext>>();
//        StubTEOContextFactory.Setup(f => f.CreateDbContext())
//         .Returns(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));
//        StubTEOContextFactory.Setup(f => f.CreateDbContextAsync(It.IsAny<CancellationToken>()))
//         .ReturnsAsync(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

//        TEOContext teoContext = StubTEOContextFactory.Object.CreateDbContext();
//        teoContext.TEOs.AddRange(CreateTEOData.PopulateTEOs());
//        teoContext.SaveChanges();

//        StubConfig = new Mock<IConfiguration>();

//    }

//    [TestCleanup]
//    public void Cleanup()
//    {
//        TEOContext teoContext = StubTEOContextFactory.Object.CreateDbContext();
//        teoContext.TEOs.RemoveRange(teoContext.TEOs.ToList());
//        teoContext.SaveChanges();


//    }

//    [TestMethod]
//    public async Task GetTest()
//    {
//        // Arrange	

//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);
//        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

//        // Act
//        TEOForm result = await repository.Get(testGuid);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual(testGuid, result.Gkey);
//    }

//    [TestMethod]
//    public async Task GetAllTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);

//        // Act
//        List<TEOForm> result = await repository.GetAll();

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 5);
//    }

//    [TestMethod]
//    public async Task GetByTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);

//        // Act
//        TEOForm? result = await repository.GetBy(x => x.Comments == "TestComment");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("TestComment", result.Comments);
//    }

//    [TestMethod]
//    public async Task GetLimitedListByTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);

//        // Act
//        List<TEOForm> result = await repository.GetLimitedListBy(x => x.Id < 4, 2);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count == 2);
//    }

//    [TestMethod]
//    public async Task GetListByTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);

//        // Act
//        List<TEOForm> result = await repository.GetListBy(x => x.Id < 4);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 2);
//    }

//    [TestMethod]
//    public async Task CreateTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);
//        Guid testGuid = Guid.NewGuid();
//        TEOForm record = CreateTEOData.CreateTEO(99, testGuid, "Check custom comment");

//        // Act
//        TEOForm createdRecord = await repository.Create(record);
//        TEOForm result = await repository.Get(testGuid);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual(record, createdRecord);
//        Assert.AreEqual("Check custom comment", result.Comments);
//    }

//    [TestMethod]
//    public async Task DeleteTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);
//        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

//        // Act
//        List<TEOForm> before = await repository.GetListBy(x => x.Gkey == testGuid);
//        await repository.Delete(testGuid);
//        List<TEOForm> after = await repository.GetListBy(x => x.Gkey == testGuid);

//        // Assert
//        Assert.AreNotEqual(before, after);
//        Assert.IsTrue(before.Count > after.Count);
//    }

//    [TestMethod]
//    public async Task UpdateTest()
//    {
//        // Arrange
//        ExpireTeo cTEO = new ExpireTeo(StubTEOContextFactory.Object);
//        TEORepository repository = new(StubTEOContextFactory.Object, StubConfig.Object, cTEO);
//        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

//        // Act
//        TEOForm record = await repository.Get(testGuid);
//        string? originalComments = record.Comments;

//        record.Comments = "Changed comments";
//        TEOForm createdRecord = await repository.Update(record);
//        TEOForm result = await repository.Get(testGuid);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreNotEqual(originalComments, createdRecord.Comments);
//        Assert.AreEqual("Changed comments", result.Comments);
//    }
//}
