using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD1.stepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly IReqnrollOutputHelper _outputHelper;

        public LoginStepDefinitions(IReqnrollOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Given("Launch the login page {string}")]
        public void GivenLaunchTheLoginPage(string url)
        {
            Console.WriteLine($"Launching the login page at {url}");
        }

        [When("provide the {string} and {string}")]
        public void WhenProvideTheAnd(string username, string password)
        {
            Console.WriteLine($"Providing username: {username} and password: {password}");  
        }

        [When("click on the login button")]
        public void WhenClickOnTheLoginButton()
        {
            Console.WriteLine("Clicking on the login button");
        }

        [Then("I should be redirected to the HomePage")]
        public void ThenIShouldBeRedirectedToTheHomePage()
        {
            Console.WriteLine("Redirected to the HomePage");
        }
    }
}
