using Indium.Common.DataTransferObjects;
using Indium.Common.EFContexts;
using Indium.Form.Modules;
using Indium.Infor.EFContexts;
using Indium.Infor.EFModels;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEO.DataTransferObjects;
using TEO.EFContexts;
using TEO.EFModels;
using TEO.Models;
using TEO.Modules;
using TEO.Pages;
using TEO.Tests.Mock;

namespace TEO.Tests.Tests
{
    [TestClass]
    public class FormActionTests
    {
        private FormState? MockFormState { get; set; }
        private IJSRuntime? StubJSRuntime { get; set; }
        private IConfiguration StubConfiguration { get; init; } = InitConfiguration();
        private ILogger? StubLogger { get; set; } = null;
        private Mock<IDbContextFactory<DocumentContext>> StubDocumentContextFactory { get; set; }
        private Mock<IDbContextFactory<CommonContext>> StubCommonContextFactory { get; set; }
        private Mock<IDbContextFactory<IND_APPContext>> StubIND_APPContextFactory { get; set; }
        private MudBlazor.ISnackbar MockSnackbar { get; init; } = new Mock<MudBlazor.ISnackbar>().Object;

        public static IConfiguration InitConfiguration() => new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        [TestInitialize]
        public void Init()
        {
            MockFormState = new FormState();
            StubJSRuntime = null;

            StubLogger = new Mock<ILogger>().Object;


            StubDocumentContextFactory = new Mock<IDbContextFactory<DocumentContext>>();
            StubDocumentContextFactory.Setup(f => f.CreateDbContext())
             .Returns(() => new DocumentContext(new DbContextOptionsBuilder<DocumentContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

            StubCommonContextFactory = new Mock<IDbContextFactory<CommonContext>>();
            StubCommonContextFactory.Setup(f => f.CreateDbContext())
             .Returns(() => new CommonContext(new DbContextOptionsBuilder<CommonContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));

            StubIND_APPContextFactory = new Mock<IDbContextFactory<IND_APPContext>>();
            StubIND_APPContextFactory.Setup(f => f.CreateDbContext())
             .Returns(() => new IND_APPContext(new DbContextOptionsBuilder<IND_APPContext>().UseInMemoryDatabase("InMemoryTest", b => b.EnableNullChecks(false)).Options));


        }

        [TestMethod]
        public void SampleTest()
        {
            // Arrange
            using var ctx = new Bunit.TestContext();
            var navigationManager = ctx.Services.GetService<NavigationManager>();

            MockFormState = new FormState();
            CreateSampleData CSD = new();
            MockFormState.Save("ADInfo", CSD.CreateSampleLogin());

            Functions fn = new(MockFormState, StubJSRuntime, navigationManager, StubConfiguration, StubLogger, StubDocumentContextFactory.Object, StubCommonContextFactory.Object, StubIND_APPContextFactory.Object, MockSnackbar);

            // Act
            //Do Something here

            // Assert
            Assert.IsTrue(false);
        }


    }
}
