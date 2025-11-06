using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reqnroll_API_Project1.Backend
{
    public class CommonAPICall
    {
        /// <summary>
        /// Executes the REST request
        /// </summary>
        /// <param name="method"> REST Call Type</param>
        public static IRestResponse APICall(Method method, string endPoint, string queryBody = "", bool hasPermission = true)
        {
            IRestClient client = new RestClient();
            IRestRequest request = new RestRequest(BaseURLs.URL + endPoint, Method.GET);

            //adding bearer token
            // request.AddHeader("Authorization", "");

            //adding queryBody
            if (!string.IsNullOrEmpty(queryBody))
                request.AddParameter("undefined", queryBody, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);
            return response;
        }
    }
}
