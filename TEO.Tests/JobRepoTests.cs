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
//public class JobRepoTests
//{
//    private Mock<IDbContextFactory<IND_APPContext>> StubIND_APPContextFactory { get; set; } = null!;

//    [TestInitialize]
//    public void Init()
//    {
//        StubIND_APPContextFactory = new Mock<IDbContextFactory<IND_APPContext>>();
//        StubIND_APPContextFactory.Setup(f => f.CreateDbContext())
//         .Returns(() => new IND_APPContext(new DbContextOptionsBuilder<IND_APPContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

//        IND_APPContext inforContext = StubIND_APPContextFactory.Object.CreateDbContext();
//        inforContext.JobMsts.AddRange(CreateInforData.PopulateJobs());
//        inforContext.SaveChanges();
//    }

//    [TestCleanup]
//    public void Cleanup()
//    {
//        IND_APPContext inforContext = StubIND_APPContextFactory.Object.CreateDbContext();
//        inforContext.JobMsts.RemoveRange(inforContext.JobMsts.ToList());
//        inforContext.SaveChanges();
//    }

//    [TestMethod]
//    public async Task GetTest()
//    {
//        // Arrange
//        JobRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        JobMst? result = await repository.Get("J1");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("J1", result.Job);
//    }

//    [TestMethod]
//    [ExpectedException(typeof(NotImplementedException))]
//    public async Task GetAllTest()
//    {
//        // Arrange
//        JobRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        await repository.GetAll();
//    }

//    [TestMethod]
//    public async Task GetByTest()
//    {
//        // Arrange
//        JobRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        JobMst? result = await repository.GetBy(x => x.SiteRef == "ECD");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("ECD", result.SiteRef);
//    }

//    [TestMethod]
//    public async Task GetLimitedListByTest()
//    {
//        // Arrange
//        JobRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        List<JobMst> result = await repository.GetLimitedListBy(x => x.SiteRef == "BPD", 2);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count == 2);
//    }

//    [TestMethod]
//    public async Task GetListByTest()
//    {
//        // Arrange
//        JobRepository repository = new(StubIND_APPContextFactory.Object);

//        // Act
//        List<JobMst> result = await repository.GetListBy(x => x.SiteRef == "BPD");

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 2);
//    }
//}
