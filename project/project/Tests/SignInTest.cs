using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project.Data;
using project.Pages;
using project.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace project.Tests
{
    [TestClass]
    public class SignInTest : BaseTest

    {
        [TestMethod]
        public void signin()
        {
            List<SignInData> exclReaderList = new List<SignInData>();

            var reader = new Excl();
            DataTable dataTable = reader.ReadDataFromExcelFile(@"C:\Users\sbhtk\Desktop\פרויקט אוטומציה\signin.xlsx");

            var home = new HomePage(Driver);
            home.GoTo();
            Assert.IsTrue(Driver.Url.Contains("/home"));

            Thread.Sleep(5000);
            Driver.FindElement(By.XPath("//*[contains(@class,'login-btn')]")).Click();
            Thread.Sleep(5000);
            foreach (DataRow row in dataTable.Rows)
            {
                SignInData user = new SignInData
                {
                     Email = row["אימייל:"].ToString(),
                    Password = row["סיסמא:"].ToString()
                   
                   

                };
                exclReaderList.Add(user);
            }
            var signInPage = new SignIn(Driver);
            ;
            foreach (var user in exclReaderList)//מעבר על רשימת המשתמשים
            {
              signInPage.FillEmail(user.Email);
                signInPage.LeaveFieldWithTab(By.Name("email"));

                signInPage.FillPassword(user.Password);
                signInPage.LeaveFieldWithTab(By.Name("password"));


                By emailError = By.XPath("//input[@name='email']/ancestor::div[@class='form-group']//p[@class='error']");
                if (!user.Email.Contains("@") && signInPage.IsElementExists(emailError))
                {
                    Assert.AreEqual(" חובה להכניס אימייל תקין ", signInPage.GetEmailError());
                }


                By passwordError = By.XPath("//input[@name='password']/ancestor::div[@class='form-group']//p[@class='error']");
                if (user.Password.Length < 4 && signInPage.IsElementExists(passwordError))
                {
                    Assert.AreEqual("אימייל או סיסמה שגויים", signInPage.GetPasswordError()
                    );
                }

                signInPage.Submit();
                try
                {
                    WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(7));
                    wait.Until(driver => driver.SwitchTo().Alert());

                    var alert = Driver.SwitchTo().Alert();
                    Console.WriteLine(alert.Text);
                    var alertText= alert.Text;
                    Assert.IsTrue(
                                     alertText == "אימייל או סיסמה שגויים" || alertText == "התחברות הצליחה!");
                    alert.Accept();
                }
                catch (WebDriverTimeoutException)
                {

                }

                home.GoTo();
               
                Driver.FindElement(By.XPath("//button[@routerlink='/signin']")).Click();

            }
        }


    }
}
