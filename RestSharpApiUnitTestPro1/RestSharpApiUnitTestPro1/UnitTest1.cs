
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using RestSharp;
using System;
using System.Threading.Tasks;
using Assert = NUnit.Framework.Assert;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;

namespace RestSharpApiUnitTestPro1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void getData()
        {
            var client = new RestClient("http://localhost:3000");
            var request = new RestRequest("/Items/1", Method.Get);

           // var response = await client.ExecuteAsync(request);
            RestResponse<UserResponse> response = client.Execute<UserResponse>(request);

            var resp = response.Content;
            //Console.WriteLine(resp);

            JObject obs = JObject.Parse(resp);

            Assert.That(obs["cat"].ToString(), Is.EqualTo("phone"), "Category is not matched ");
        }

        [TestMethod]
        public void createData()
        {
            var client = new RestClient("http://localhost:3000");
            var request = new RestRequest("/Items", Method.Post);
           
            request.AddHeader("Content-TYpe", "application/json");

            var body = new {
                cat = "ThinkPad",
                name = "DV"

            };
            request.AddJsonBody(body);
            var response = client.Execute(request);

            // Check response
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content: {response.Content}");

            JObject postData = JObject.Parse(response.Content);
            Assert.That(postData["cat"].ToString(), Is.EqualTo("ThinkPad"), "Category is not matched ");
        }




        [TestMethod]
        public void updateData()
        {
            var client = new RestClient("http://localhost:3000");
            var request = new RestRequest("/Items/0ec0", Method.Put);

            request.AddHeader("Content-TYpe", "application/json");

            var updateUser = new
            {
                name = "DEVI"
            };
            request.AddJsonBody(updateUser);
            var response = client.Execute(request);

            // Check response
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content: {response.Content}");
        }

        [TestMethod]
        public void patchData()
        {
            var client = new RestClient("http://localhost:3000");
            var request = new RestRequest("/Items/0ec0", Method.Patch);

            request.AddHeader("Content-TYpe", "application/json");

            var patchData = new
            {
                email = "new.email@example.com"
            };
            request.AddJsonBody(patchData);
            var response = client.Execute(request);

            // Check response
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content: {response.Content}");
        }

        [TestMethod]
        public void deleteData()
        {
            var client = new RestClient("http://localhost:3000");
            var request = new RestRequest("/Items/f731", Method.Delete);

            request.AddHeader("Content-TYpe", "application/json");
            /*
            var patchData = new
            {
                email = "new.email@example.com"
            };
            request.AddJsonBody(patchData);
            */
            var response = client.Execute(request);

            // Check response
            Console.WriteLine($"Status: {response.StatusCode}");
            
        }
    }
}
