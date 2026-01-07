using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace project.Pages
{
    public class BasePage
    {
        protected IWebDriver Driver;   
        protected WebDriverWait Wait;
        protected BasePage(IWebDriver driver, int waitSeconds = 10)  //בנאי - תפקידו לאתחל את המשתנים, הוא לא מחזיר ערך
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(waitSeconds));
        }

        protected IWebElement WaitAndFind(By by) =>
            Wait.Until(ExpectedConditions.ElementIsVisible(by));

        protected void Click(By by) => WaitAndFind(by).Click();

        protected void Type(By by, string text)
        {
            var el = WaitAndFind(by);
            el.Clear();
            el.SendKeys(text);
        }
        public bool IsElementExists(By by)
        {
            try
            {
                Driver.FindElement(by);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
        public string GetTitle() => Driver.Title;
    
}

}
