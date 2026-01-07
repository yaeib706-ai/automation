using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using project.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Tests
{
    [TestClass]
    //מחלקת בסיס לפתיחה/סגירה של דפדפן.
    public class BaseTest
    {
        protected IWebDriver Driver;

        [TestInitialize]
        public void Setup()
        {
            Driver = DriverFactory.CreateChromeDriver();
        }

        [TestCleanup]
        public void Cleanup()
        {
            Driver.Quit();
        }
    }
}
