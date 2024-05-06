//using Indium.Common.EFContexts;
//using Indium.Common.EFModels;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using TEO.Modules.Repositories;
//using TEO.Tests.Mock;

//namespace ReadOnlyRepositories;

//[TestClass]
//public class SiteRepoTests
//{
//    private Mock<IDbContextFactory<CommonContext>> StubCommonContextFactory { get; set; } = null!;

//    [TestInitialize]
//    public void Init()
//    {
//        StubCommonContextFactory = new Mock<IDbContextFactory<CommonContext>>();
//        StubCommonContextFactory.Setup(f => f.CreateDbContext())
//         .Returns(() => new CommonContext(new DbContextOptionsBuilder<CommonContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

//        CommonContext commonContext = StubCommonContextFactory.Object.CreateDbContext();
//        commonContext.CmSiteMasters.AddRange(CreateCommonData.PopulateSites());
//        commonContext.SaveChanges();
//    }

//    [TestCleanup]
//    public void Cleanup()
//    {
//        CommonContext commonContext = StubCommonContextFactory.Object.CreateDbContext();
//        commonContext.CmSiteMasters.RemoveRange(commonContext.CmSiteMasters.ToList());
//        commonContext.SaveChanges();
//    }

//    [TestMethod]
//    public async Task GetTest()
//    {
//        // Arrange
//        SiteRepository repository = new(StubCommonContextFactory.Object);

//        // Act
//        CmSiteMaster? result = await repository.Get(1);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("Site #1", result.SiteName);
//    }

//    [TestMethod]
//    public async Task GetAllTest()
//    {
//        // Arrange
//        SiteRepository repository = new(StubCommonContextFactory.Object);

//        // Act
//        List<CmSiteMaster> result = await repository.GetAll();

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 5);
//    }

//    [TestMethod]
//    public async Task GetByTest()
//    {
//        // Arrange
//        SiteRepository repository = new(StubCommonContextFactory.Object);

//        // Act
//        CmSiteMaster? result = await repository.GetBy(x => x.SiteCode == "SITE2");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("Site #2", result.SiteName);
//    }

//    [TestMethod]
//    public async Task GetLimitedListByTest()
//    {
//        // Arrange
//        SiteRepository repository = new(StubCommonContextFactory.Object);

//        // Act
//        List<CmSiteMaster> result = await repository.GetLimitedListBy(x => x.Id < 4, 2);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count == 2);
//    }

//    [TestMethod]
//    public async Task GetListByTest()
//    {
//        // Arrange
//        SiteRepository repository = new(StubCommonContextFactory.Object);

//        // Act
//        List<CmSiteMaster> result = await repository.GetListBy(x => x.Id < 4);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 2);
//    }
//}
