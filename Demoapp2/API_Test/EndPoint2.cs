using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoapp2.API_Test
{
    public class EndPoint2
    {
        [SetUp]
        public void Setup()
        {

        }
        [Test]
        public void Test()
        {
            var client = new RestClient(new RestClientOptions {
                BaseUrl = new Uri("https://fakestoreapi.in")
               // , RemoteCertificateValidationCallback = (_,_,_,_) => true
            });

            var request = new RestRequest("/api/products/1");

            var response = client.Execute(request);

            var jsonData = JsonConvert.DeserializeObject(response.Content) ;

            Console.WriteLine(jsonData);
            //Console.WriteLine(response.Content);



        }

    }
}
