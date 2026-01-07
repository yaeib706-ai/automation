using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Utilities
{
    public static class DriverFactory
    {
        public static IWebDriver CreateChromeDriver(bool headless = false)
        {
            var options = new ChromeOptions();


            if (headless) options.AddArgument("--headless=new"); 
            options.AddArgument("--start-maximized");
            return new ChromeDriver(options); 

        }

    }
}
