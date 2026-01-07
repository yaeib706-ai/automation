using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Pages
{
    public class HomePage : BasePage
    {
        private readonly string url = "http://localhost:4200/home";
        public HomePage(IWebDriver driver) : base(driver) { }


        public void GoTo() => Driver.Navigate().GoToUrl(url);
    }
}
