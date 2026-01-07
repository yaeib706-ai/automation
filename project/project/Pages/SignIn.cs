using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Pages
{
    public class SignIn : BasePage
    {
        public SignIn(IWebDriver driver) : base(driver) { }


        public void LeaveFieldWithTab(By by)
        {
            var element = WaitAndFind(by);
            element.SendKeys(Keys.Tab);
        }


      public void FillEmail(string email)
        {
            WaitAndFind(By.Name("email")).SendKeys(email);


        }
        public void FillPassword(string password)
        {
            WaitAndFind(By.Name("password")).SendKeys(password);
        }

      
       public void Submit()
        {
            WaitAndFind(By.XPath("//button[@type='submit']")).Click();
        }


        public string GetEmailError()
        {
            return WaitAndFind(
                By.XPath("//input[@name='email']/following-sibling::p[@class='error']")
            ).Text;
        }

        public string GetPasswordError()
        {
            return WaitAndFind(
                By.XPath("//input[@name='password']/following-sibling::p[@class='error']")
            ).Text;
        }

 







    }

}


