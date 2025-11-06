using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoapp2.API_Test
{
    
    public class TestGetEndPoint
    {
        
        public void TestUsingRestSharp()
        {
            var restClient = new RestClient("https://fakestoreapi.in");
            var restRequest = new RestRequest("/api/products/1",Method.Get);
            restRequest.AddHeader("Content-Type","application/json");
            restRequest.RequestFormat = DataFormat.Json;

          //  IRestResponse response = restClient.Execute(restRequest);


        }
    }
}
