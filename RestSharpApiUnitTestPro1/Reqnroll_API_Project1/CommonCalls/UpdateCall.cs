using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.CommonCalls
{
    internal class UpdateCall
    {
        private static CommonPage _commonPage = UnityContainerFactory.GetContainer().Resolve<CommonPage>();

        //example
        public static void UpdateCustomer(int cusId, string fname, string lname, int DateOfBirth)
        {
            string queryBody;

            Customer cus = new Customer();

            cus.cusID = cusId;
            cus.fname = fname;
            cus.lname = lname;
            cus.dob = DateOfBirth;

            queryBody = SimpleJson.SerializeObject(cus);

            _commonPage.APIResponse = CommonAPICall.APICall(Method.PUT, "/customer/" + cusId, queryBody);
        }
    }
}
