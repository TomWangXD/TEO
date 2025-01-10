using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using TEO.EFContexts;
using TEO.EFModels;
using TEO.Modules.Repositories;
using TEO.Tests.Mock;

//namespace TEO.Tests
//{
//    class TEOUserVisibilityExceptionRepoTest
//    {
//    }
//}


namespace TEORepositories;

[TestClass]
public class TEOUserVisibilityExceptionRepoTest
{
    private Mock<IDbContextFactory<TEOContext>> StubTEOContextFactory { get; set; } = null!;

    [TestInitialize]
    public void Init()
    {
        StubTEOContextFactory = new Mock<IDbContextFactory<TEOContext>>();
        StubTEOContextFactory.Setup(f => f.CreateDbContext())
         .Returns(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

        TEOContext teoContext = StubTEOContextFactory.Object.CreateDbContext();
        teoContext.TEOUserVisibilityExceptions.AddRange(CreateTEOData.PopulateTEOUserVisibilityException());
        teoContext.SaveChanges();
    }
  
    [TestMethod]
    public async Task GetSitesCodeFromUserAccountTest()
    {
        // Arrange
        TEOUserVisibilityExceptionRepository repository = new(StubTEOContextFactory.Object);

        // Act
        List<string> resultExceptionUsersExist = (await repository.GetSitesCodeFromUserAccount(x => x.UserAccount == "User#1")).Select(y => y.SiteCode).ToList();
        List<string> resultNotExceptionUsers = (await repository.GetSitesCodeFromUserAccount(x => x.UserAccount == "User#2")).Select(y => y.SiteCode).ToList();

        //bool isTEOUserVisibilityExceptionUsers = false;
        //if (result.Contains("BPD") && result.Contains("ECD"))
        //{
        //}   Site#
        // Assert
        Assert.IsNotNull(resultExceptionUsersExist);
        Assert.IsTrue(resultExceptionUsersExist.Contains("Site#1") && resultExceptionUsersExist.Contains("Site#2"));

        Assert.IsNotNull(resultNotExceptionUsers);
        Assert.IsFalse(resultNotExceptionUsers.Contains("Site#1") && resultNotExceptionUsers.Contains("Site#2"));

    }
     
}



