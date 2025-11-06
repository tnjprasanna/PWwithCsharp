using Reqnroll;

namespace BDD1.Hooks
{
    [Binding]
    public sealed class TestInitialize
    {

        [BeforeTestRun]
        public static void InitializeTest() => Console.WriteLine("This runs once before any tests are run.");

        [BeforeFeature]
        public static void BeforeFeature() => Console.WriteLine("This runs before each feature.");

        [BeforeScenario("@mytag")]
        public void BeforeScenarioWithTag() => Console.WriteLine("This runs before scenarios with the @mytag tag.");
        
        [AfterScenario]
        public void AfterScenario() => Console.WriteLine("This runs after each scenario.");

        [AfterFeature]
        public static void AfterFeature() => Console.WriteLine("This runs after each feature.");    

    }
}