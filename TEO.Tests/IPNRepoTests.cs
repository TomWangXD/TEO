//using Indium.Infor.EFContexts;
//using Indium.Infor.EFModels;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using TEO.Modules.Repositories;
//using TEO.Tests.Mock;

//namespace ReadOnlyRepositories;

//[TestClass]
//public class IPNRepoTests
//{
//    private Mock<IDbContextFactory<IND_APPContext>> StubIND_APPContextFactory { get; set; } = null!;

//    [TestInitialize]
//    public void Init()
//    {
//        StubIND_APPContextFactory = new Mock<IDbContextFactory<IND_APPContext>>();
//        StubIND_APPContextFactory.Setup(f => f.CreateDbContext())
//         .Returns(() => new IND_APPContext(new DbContextOptionsBuilder<IND_APPContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

//        IND_APPContext inforContext = StubIND_APPContextFactory.Object.CreateDbContext();
//        inforContext.ItemGlbls.AddRange(CreateInforData.PopulateItems());
//        inforContext.SaveChanges();
//    }

//    [TestCleanup]
//    public void Cleanup()
//    {
//        IND_APPContext inforContext = StubIND_APPContextFactory.Object.CreateDbContext();
//        inforContext.ItemGlbls.RemoveRange(inforContext.ItemGlbls.ToList());
//        inforContext.SaveChanges();
//    }

//    [TestMethod]
//    public async Task GetTest()
//    {
//        // Arrange
//        IPNRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        ItemGlbl? result = await repository.Get("PASTE-1");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("PASTE-1", result.Item);
//    }

//    [TestMethod]
//    [ExpectedException(typeof(NotImplementedException))]
//    public async Task GetAllTest()
//    {
//        // Arrange
//        IPNRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        await repository.GetAll();
//    }

//    [TestMethod]
//    public async Task GetByTest()
//    {
//        // Arrange
//        IPNRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        ItemGlbl? result = await repository.GetBy(x => x.UM == "K");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("K", result.UM);
//    }

//    [TestMethod]
//    public async Task GetLimitedListByTest()
//    {
//        // Arrange
//        IPNRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        List<ItemGlbl> result = await repository.GetLimitedListBy(x => x.UM == "K", 2);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count == 2);
//    }

//    [TestMethod]
//    public async Task GetListByTest()
//    {
//        // Arrange
//        IPNRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        List<ItemGlbl> result = await repository.GetListBy(x => x.UM == "K");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 2);
//    }
//}
