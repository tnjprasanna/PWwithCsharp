using Microsoft.Playwright;

namespace BDD1
{
    public class ProductApiTest
    {
        [SetUp]
        public void Setup()
        {
        }

       
        public ProductApiTest(IPlaywrightDriver playwrightDriver)
        {

        }

        [Test]
        public async Task Test1()
        {
            await Task.Delay(1);
            Assert.Pass();
        }
    }
}