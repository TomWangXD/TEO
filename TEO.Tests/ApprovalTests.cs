using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Moq;
using MudBlazor;

using Indium.Common.EFContexts;
using Indium.Common.Models;
using Indium.Common.Modules.ActionItems;
using Indium.Infor.EFContexts;

using TEO.EFContexts;
using TEO.EFModels;
using TEO.DataTransferObjects;
using TEO.Models;
using TEO.Modules;
using TEO.Modules.Repositories;
using TEO.Tests.Mock;
using System.Data;

namespace TEO.Tests;

[TestClass]
public class ApprovalTests
{
    private Mock<IDbContextFactory<TEOContext>> StubDocumentContextFactory { get; set; } = null!;
    private Mock<IDbContextFactory<CommonContext>> StubCommonContextFactory { get; set; } = null!;
    private Mock<IDbContextFactory<IND_APPContext>> StubInforContextFactory { get; set; } = null!;

    private Mock<IAuthorizationService> StubAuthorizationService { get; set; } = null!;
    private Mock<IConfiguration> StubConfiguration { get; set; } = null!;
    private Mock<IHttpContextAccessor> StubHttpContextAccessor { get; set; } = null!;
    private Mock<IHttpClientFactory> StubHttpClientFactory { get; set; } = null!;
    private Mock<ILogger> StubLogger { get; set; } = null!;
    private Mock<ILogger<User>> StubUserLogger { get; set; } = null!;
    private Mock<ILogger<TEOFormElsaLong>> StubElsaUserLogger { get; set; } = null!;
    private Mock<IJSRuntime> StubJSRuntime { get; set; } = null!;
    private Mock<ISnackbar> StubSnackbar { get; set; } = null!;

    private Mock<AuthenticationStateProvider> StubAuthenticationStateProvider { get; set; } = null!;
    private Mock<TEORepository> StubTEORepository { get; set; } = null!;
    private Mock<ExpireTeo> StubExpireTEO { get; set; } = null!;
    private Mock<EmployeeRepository> StubEmployeeRepository { get; set; } = null!;
    private Mock<ApproverRepository> StubApproverRepository { get; set; } = null!;
    private Mock<ApprovalRepository> StubApprovalRepository { get; set; } = null!;
    private Mock<SiteRepository> StubSiteRepository { get; set; } = null!;
    private Mock<TEOFormElsaLong> StubTEOFormElsaLong { get; set; } = null!;
    private Mock<NavigationManager> StubNavigationManager { get; set; } = null!;
    private Mock<User> StubUser { get; set; } = null!;

    [TestInitialize]
    public void Init()
    {
        CancellationToken cancellationToken = new();
        StubDocumentContextFactory = new Mock<IDbContextFactory<TEOContext>>();
        StubDocumentContextFactory.Setup(f => f.CreateDbContext())
            .Returns(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));
        StubDocumentContextFactory.Setup(f => f.CreateDbContextAsync(cancellationToken))
            .ReturnsAsync(() => new TEOContext(new DbContextOptionsBuilder<TEOContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

        StubCommonContextFactory = new Mock<IDbContextFactory<CommonContext>>();
        StubCommonContextFactory.Setup(f => f.CreateDbContext())
            .Returns(() => new CommonContext(new DbContextOptionsBuilder<CommonContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));
        StubCommonContextFactory.Setup(f => f.CreateDbContextAsync(cancellationToken))
            .ReturnsAsync(() => new CommonContext(new DbContextOptionsBuilder<CommonContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

        StubInforContextFactory = new Mock<IDbContextFactory<IND_APPContext>>();
        StubInforContextFactory.Setup(f => f.CreateDbContext())
            .Returns(() => new IND_APPContext(new DbContextOptionsBuilder<IND_APPContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

        StubHttpContextAccessor = new Mock<IHttpContextAccessor>();
        StubHttpContextAccessor.Setup(f => f.HttpContext).Returns(new DefaultHttpContext());

        StubAuthorizationService = new Mock<IAuthorizationService>();
        StubConfiguration = new Mock<IConfiguration>();
        StubHttpClientFactory = new Mock<IHttpClientFactory>();
        StubLogger = new Mock<ILogger>();
        StubUserLogger = new Mock<ILogger<User>>();
        StubElsaUserLogger = new Mock<ILogger<TEOFormElsaLong>>();
        StubJSRuntime = new Mock<IJSRuntime>();
        StubSnackbar = new Mock<ISnackbar>();

        StubAuthenticationStateProvider = new Mock<AuthenticationStateProvider>();
        StubNavigationManager = new Mock<NavigationManager>();

        StubUser = new Mock<User>(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object);
        StubExpireTEO = new Mock<ExpireTeo>(StubDocumentContextFactory.Object);
        StubTEORepository = new Mock<TEORepository>(StubDocumentContextFactory.Object, StubConfiguration.Object, StubExpireTEO.Object);
        StubApproverRepository = new Mock<ApproverRepository>(StubDocumentContextFactory.Object);
        StubApprovalRepository = new Mock<ApprovalRepository>(StubDocumentContextFactory.Object);
        StubSiteRepository = new Mock<SiteRepository>(StubCommonContextFactory.Object);
        StubEmployeeRepository = new Mock<EmployeeRepository>(StubCommonContextFactory.Object);
        StubTEOFormElsaLong = new Mock<TEOFormElsaLong>(StubElsaUserLogger.Object, StubCommonContextFactory.Object, StubConfiguration.Object, StubNavigationManager.Object);

        TEOContext teoContext = StubDocumentContextFactory.Object.CreateDbContext();

        // Populate TEO Forms
        List<TEOForm> teoForm = CreateTEOData.PopulateTEOs();
        teoContext.TEOs.AddRange(teoForm);
        teoContext.SaveChanges();

        // Populate Project Signatures
        List<Approver> approvers = CreateTEOData.PopulateApprovers();
        teoContext.Approvers.AddRange(approvers);
        teoContext.SaveChanges();
    }

    [TestCleanup()]
    public void Cleanup()
    {
        TEOContext teoContext = StubDocumentContextFactory.Object.CreateDbContext();
        teoContext.Approvers.RemoveRange(teoContext.Approvers.ToList());
        teoContext.SaveChanges();

        teoContext.TEOs.RemoveRange(teoContext.TEOs.ToList());
        teoContext.SaveChanges();
    }

    [TestMethod]
    public async Task AddNewApproversTest()
    {
        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

        TEOForm dataset = CreateTEOData.CreateTEO(1, testGuid);

        DocumentDataLayer documentDataLayer = new(StubTEORepository.Object, StubEmployeeRepository.Object, StubApproverRepository.Object, StubApprovalRepository.Object, StubSiteRepository.Object, StubConfiguration.Object, StubLogger.Object, StubTEOFormElsaLong.Object);
        List<Approval> approvals = await documentDataLayer.SetNewApprovals(dataset);

        Assert.AreEqual(dataset.RAndDSignatureNeeded, false);
        Assert.AreEqual(approvals.Count, 3);
        Assert.AreEqual(approvals[0].Step, "Engineering");
        Assert.AreEqual(approvals[1].Step, "Production");
        Assert.AreEqual(approvals[2].Step, "Quality");
    }

    [SupportedOSPlatform("windows")]
    [TestMethod]
    public async Task UpdateSingleApprovalTest()
    {
        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

        TEOForm dataset = CreateTEOData.CreateTEO(1, testGuid);
        User user = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
        {
            Employee = CreateTEOData.CreateUserObject()
        };

        DocumentDataLayer documentDataLayer = new(StubTEORepository.Object, StubEmployeeRepository.Object, StubApproverRepository.Object, StubApprovalRepository.Object, StubSiteRepository.Object, StubConfiguration.Object, StubLogger.Object, StubTEOFormElsaLong.Object);
        List<Approval> approvals = await documentDataLayer.SetNewApprovals(dataset);
        approvals = documentDataLayer.UpdateApproval(approvals, user, "Approved");

        Assert.AreEqual(approvals[0].Reaction, "Approved");
    }

    [SupportedOSPlatform("windows")]
    [TestMethod]
    public async Task UpdateDuplicateUserApprovalTest()
    {
        Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

        TEOForm dataset = CreateTEOData.CreateDuplicateUserTEO(1, testGuid);
        User user1 = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
        {
            Employee = CreateTEOData.CreateUserObject()
        };

        User user2 = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
        {
            Employee = CreateTEOData.CreateUserObject2()
        };

        DocumentDataLayer documentDataLayer = new(StubTEORepository.Object, StubEmployeeRepository.Object, StubApproverRepository.Object, StubApprovalRepository.Object, StubSiteRepository.Object, StubConfiguration.Object, StubLogger.Object, StubTEOFormElsaLong.Object);
        List<Approval> approvals = await documentDataLayer.SetNewApprovals(dataset);
        approvals = documentDataLayer.UpdateApproval(approvals, user1, "Approved");

        Assert.AreEqual(approvals[0].Reaction, "Approved");
        Assert.AreEqual(approvals[1].Reaction, "");
        Assert.AreEqual(approvals[2].Reaction, "");

        approvals = documentDataLayer.UpdateApproval(approvals, user2, "Approved");

        Assert.AreEqual(approvals[0].Reaction, "Approved");
        Assert.AreEqual(approvals[1].Reaction, "Approved");
        Assert.AreEqual(approvals[2].Reaction, "");

        approvals = documentDataLayer.UpdateApproval(approvals, user1, "Approved");
        Assert.AreEqual(approvals[0].Reaction, "Approved");
        Assert.AreEqual(approvals[1].Reaction, "Approved");
        Assert.AreEqual(approvals[2].Reaction, "Approved");
    }
	[SupportedOSPlatform("windows")]
	[TestMethod]
	public async Task ProductionUserCanApproveWhenBothOtherUsersRejectTest()
	{
		Guid testGuid = new("12345678-abcd-1234-abcd-012345678910");

		TEOForm dataset = CreateTEOData.CreateTEO(1,testGuid);
		User user1 = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
		{
			Employee = CreateTEOData.CreateUserObject()
		};

		User user2 = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
		{
			Employee = CreateTEOData.CreateUserObject2()
		};

		User user3 = new(StubAuthenticationStateProvider.Object, StubCommonContextFactory.Object, StubUserLogger.Object, StubAuthorizationService.Object, StubAuthenticationStateProvider.Object)
		{
			Employee = CreateTEOData.CreateUserObject3()
		};
		DocumentDataLayer documentDataLayer = new(StubTEORepository.Object, StubEmployeeRepository.Object, StubApproverRepository.Object, StubApprovalRepository.Object, StubSiteRepository.Object, StubConfiguration.Object, StubLogger.Object, StubTEOFormElsaLong.Object);
		List<Approval> approvals = await documentDataLayer.SetNewApprovals(dataset);

		approvals = documentDataLayer.UpdateApproval(approvals, user1, "Rejected");
	
		approvals = documentDataLayer.UpdateApproval(approvals, user3, "Rejected");

		dataset = CreateTEOData.CreateRejectedTEOWithApprovals(1, approvals, testGuid);

		Task<TEOForm> formData = documentDataLayer.Approve(dataset, user2, "Approved");
		Assert.AreEqual(formData.Result.Status, "Rejected");
        Assert.AreEqual(formData.Result.Approvals[0].Reaction, "Rejected");
		Assert.AreEqual(formData.Result.Approvals[1].Reaction, "Approved");
		Assert.AreEqual(formData.Result.Approvals[2].Reaction, "Rejected");
	}
}

