using System.IO;

namespace POMApproach.Config
{
    public class TestSettings
    {
        public string[] Args { get; set; }
        public string ApplicationURL { get; set; }
        public bool Headless { get; set; }
        public bool DevTools { get; set; }
        public int slowMo { get; set; }
        public float Timeout { get; set; }
        public DriverType driverType { get; set; }
    }

    public enum DriverType
    {
        Chromium,
        chrome,
        Firefox,
        Webkit,
        edge
    }
}