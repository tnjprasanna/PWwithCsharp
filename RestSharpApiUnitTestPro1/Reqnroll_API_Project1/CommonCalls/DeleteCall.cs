using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.CommonCalls
{
    internal class DeleteCall
    {
        private static CommonPage _commonPage = UnityContainerFactory.GetContainer().Resolve<CommonPage>();

        //example
        public static void DeleteCustomer(int cusID)
        {
            _commonPage.APIResponse = CommonAPICall.APICall(Method.DELETE, "\\customer\\" + cusID + "\\delete");
        }
    }
}
