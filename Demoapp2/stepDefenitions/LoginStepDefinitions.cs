using Allure.NUnit;
using Allure.NUnit.Attributes;
using Census.Classes;
using Demoapp2.Pages;

using System.Configuration;
using System.Security.Cryptography;


namespace Demoapp2.stepDefenitions
{
    [Binding]
    [AllureNUnit]
    [AllureFeature("Authentication")]
    [AllureSuite("Playwright Tests for Login Page")]

    public class LoginStepDefinitions
    {
        private LoginPage _loginPage;
        private readonly ScenarioContext _scenarioContext;

      
     
        //string adminUserName = ConfigurationManager.AppSettings["adminUserName"];
        //string adminPassword = ConfigurationManager.AppSettings["adminPassword"];
       

        public LoginStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;

           
        }

        private (string Username, string Password) GetCredentialsForRole(string role)
        {
            return role switch
            {
                //var encrptedPassword = EncryptionHelper.Encrypt("<password>", EncryptionHelper.CreateKey("abcd"));
                //var decrptedPassword = EncryptionHelper.Decrypt(encrptedPassword, EncryptionHelper.CreateKey("abcd"));

                
                "Admin" => ("tnjprasannav@gmail.com", "++XqjdwXekmJO9ewTmHYHw=="),
                "User" => ("tnjprasannav@gmail.com", "++XqjdwXekmJO9ewTmHYHw=="),
                _ => throw new ArgumentException("Invalid role"),
            };
        }

        [AllureFeature("Verify Role based Login")]
        [Given("Enter the valid role {string}")]
        public async Task GivenEnterTheValidRole(string role)
        {
            var credentials = GetCredentialsForRole(role);
            credentials.Password = EncryptionHelper.Decrypt(credentials.Password, EncryptionHelper.CreateKey("abcd"));

            Console.WriteLine(credentials.Username);
            Console.WriteLine(credentials.Password);
            _loginPage = new LoginPage(PlaywrightHooks.Page);

            await _loginPage.login(credentials.Username, credentials.Password);
        }

        [AllureFeature("Click Login button")]
        [When("click the loginbutton")]
        public void WhenClickTheLoginbutton()
        {
            _loginPage.clickLoginButton();
        }
        [AllureFeature("Home Page Display")]
        [Then("Home page should be display")]
        public void ThenHomePageShouldBeDisplay()
        {
            _loginPage.postLoginButtonClick();
        }
    }
}
