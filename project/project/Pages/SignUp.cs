using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Pages
{
   public class SignUp : BasePage
    {
        public SignUp(IWebDriver driver) : base(driver) { }


        public void LeaveFieldWithTab(By by)
        {
            var element = WaitAndFind(by);
            element.SendKeys(Keys.Tab);
        }


        public void FillUserName(string userName)
        {
            WaitAndFind(By.Name("name")).SendKeys(userName);
        }

        public void FillPassword(string password)
        {
            WaitAndFind(By.Name("password")).SendKeys(password);
        }

        public void FillEmail(string email)
        {
            WaitAndFind(By.Name("email")).SendKeys(email);
         

        }

        public void UploadImage(string imagePath)
        {
            WaitAndFind(By.Name("image")).SendKeys(imagePath);
        }

        public void Submit()
        {
            WaitAndFind(By.XPath("//button[@type='submit']")).Click();
        }


        public string GetNameError()
        {
            return WaitAndFind(
                By.XPath("//input[@name='name']/ancestor::div[@class='form-group']//p[@class='error']")
            ).Text;
        }

        public string GetPasswordError()
        {
            return WaitAndFind(
                By.XPath("//input[@name='password']/ancestor::div[@class='form-group']//p[@class='error']")
            ).Text;
        }

        public string GetEmailError()
        {
            return WaitAndFind(
                By.XPath("//input[@name='email']/ancestor::div[@class='form-group']//p[@class='error']")
            ).Text;
        }






    }

}


    