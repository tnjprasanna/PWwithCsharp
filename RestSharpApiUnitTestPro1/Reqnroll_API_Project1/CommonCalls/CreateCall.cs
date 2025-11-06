using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.CommonCalls
{
    internal class CreateCall
    {
        private static CommonPage _commonPage = UnityContainerFactory.GetContainer().Resolve<CommonPage>();

        //example
        public static void createCustomer(string fname, string lname, int dob)
        {
            string queryBody;

            Customer cus = new Customer();

            cus.fname = fname;
            cus.lname = lname;
            cus.dob = dob;

            queryBody = SimpleJson.SerializeObject(cus);

            _commonPage.APIResponse = CommonAPICall.APICall(Method.POST, "/createcustomer", queryBody);
        }
    }
}
