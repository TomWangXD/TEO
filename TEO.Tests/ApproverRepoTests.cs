//using Microsoft.EntityFrameworkCore;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using TEO.EFContexts;
//using TEO.EFModels;
//using TEO.Modules.Repositories;
//using TEO.Tests.Mock;

//namespace TEORepositories;

//[TestClass]
//public class ApproverRepoTests
//{
//    private Mock<IDbContextFactory<TEOContext>> StubTEOContextFactory { get; set; } = null!;

//    [TestInitialize]
//    public void Init()
//    {
//        StubTEOContextFactory = new Mock<IDbContextFactory<TEOContext>>();
//        StubTEOContextFactory.Setup(f => f.CreateDbContext())
//         .Returns(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

//        TEOContext teoContext = StubTEOContextFactory.Object.CreateDbContext();
//        teoContext.Approvers.AddRange(CreateTEOData.PopulateApprovers());
//        teoContext.SaveChanges();
//    }

//    [TestCleanup]
//    public void Cleanup()
//    {
//        TEOContext teoContext = StubTEOContextFactory.Object.CreateDbContext();
//        teoContext.Approvers.RemoveRange(teoContext.Approvers.ToList());
//        teoContext.SaveChanges();
//    }

//    [TestMethod]
//    public async Task GetTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        Approver result = await repository.Get(1);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual("Step#1", result.ApprovalStep);
//    }

//    [TestMethod]
//    public async Task GetAllTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        List<Approver> result = await repository.GetAll();

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 5);
//    }

//    [TestMethod]
//    public async Task GetByTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        Approver? result = await repository.GetBy(x => x.SiteId == 5);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual(5, result.SiteId);
//    }

//    [TestMethod]
//    public async Task GetLimitedListByTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        List<Approver> result = await repository.GetLimitedListBy(x => x.Id < 4, 2);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count == 2);
//    }

//    [TestMethod]
//    public async Task GetListByTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        List<Approver> result = await repository.GetListBy(x => x.Id < 4);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.IsTrue(result.Count > 2);
//    }

//    [TestMethod]
//    public async Task CreateTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);
//        Guid testGuid = Guid.NewGuid();
//        Approver record = CreateTEOData.CreateApprover(99);

//        // Act
//        Approver createdRecord = await repository.Create(record);
//        Approver result = await repository.Get(99);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreEqual(record, createdRecord);
//        Assert.AreEqual("Step#99", result.ApprovalStep);
//    }

//    [TestMethod]
//    public async Task DeleteTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        List<Approver> before = await repository.GetListBy(x => x.Id == 1);
//        await repository.Delete(1);
//        List<Approver> after = await repository.GetListBy(x => x.Id == 1);

//        // Assert
//        Assert.AreNotEqual(before, after);
//        Assert.IsTrue(before.Count > after.Count);
//    }

//    [TestMethod]
//    public async Task UpdateTest()
//    {
//        // Arrange
//        ApproverRepository repository = new(StubTEOContextFactory.Object);

//        // Act
//        Approver record = await repository.Get(1);
//        bool originalDeletedFlag = record.IsDeleted;

//        record.IsDeleted = !originalDeletedFlag;
//        Approver createdRecord = await repository.Update(record);
//        Approver result = await repository.Get(1);

//        // Assert
//        Assert.IsNotNull(result);
//        Assert.AreNotEqual(originalDeletedFlag, createdRecord.IsDeleted);
//        Assert.AreEqual(!originalDeletedFlag, result.IsDeleted);
//    }
//}
