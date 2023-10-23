using Indium.Common.DataTransferObjects;
using Indium.Infor.EFModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TEO.DataTransferObjects;
using TEO.EFModels;

namespace TEO.Tests.Mock
{
    internal class CreateSampleData
    {
        public LoginModel CreateSampleLogin()
        {
            LoginModel AdInfo = new LoginModel();
            AdInfo.AccountName = "aName";
            AdInfo.DisplayName = "Another Name";
            AdInfo.Email = "aName@indium.com";
            AdInfo.Groups = new List<string>();
            AdInfo.Groups.Add("Domain Users");
            return AdInfo;
        }
    }
}
