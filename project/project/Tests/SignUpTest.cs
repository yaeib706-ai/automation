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
    public class SignUpTest : BaseTest

    {
        [TestMethod]
        public void signup()
        {
            List<SignUpData> exclReaderList = new List<SignUpData>();

            var reader = new Excl();
            DataTable dataTable = reader.ReadDataFromExcelFile(@"C:\Users\sbhtk\Desktop\פרויקט אוטומציה\signup.xlsx");

             var home = new HomePage(Driver);
            home.GoTo();
            Thread.Sleep(5000);
            Driver.FindElement( By.XPath("//*[contains(@class,'signup-btn')]")).Click();
            Thread.Sleep(5000);
            foreach (DataRow row in dataTable.Rows)
            {
                SignUpData user = new SignUpData
                {
                    UserName = row["שם משתמש:"].ToString(),
                    Password = row["סיסמא:"].ToString(),
                    Email = row["אימייל:"].ToString(),
                    Image = row["תמונת פרופיל:"].ToString()

                };
                exclReaderList.Add(user);
            }
            var signUpPage = new SignUp(Driver);
            ;
            foreach (var user in exclReaderList)//מעבר על רשימת המשתמשים
            {
                signUpPage.FillUserName(user.UserName);
                signUpPage.LeaveFieldWithTab(By.Name("name"));

                signUpPage.FillPassword(user.Password);
                signUpPage.LeaveFieldWithTab(By.Name("password"));

                signUpPage.FillEmail(user.Email);
                signUpPage.LeaveFieldWithTab(By.Name("email"));

               
                signUpPage.UploadImage(user.Image);
                if (user.UserName.Length < 2)
                {
                    Assert.AreEqual("שם חייב להכיל לפחות 2 תווים", signUpPage.GetNameError());

                }
                if (user.Password.Length<4)
                {
                    Assert.AreEqual("סיסמה חייבת להכיל 4 תווים לפחות", signUpPage.GetPasswordError());

               }
                if (!user.Email.Contains("@"))
                {
                    Assert.AreEqual(
                        "אימייל לא תקין",
                        signUpPage.GetEmailError()
                    );
                }


                signUpPage.Submit();
                try
                {
                    WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(7));
                    wait.Until(driver => driver.SwitchTo().Alert());

                    var alert = Driver.SwitchTo().Alert();
                    Console.WriteLine(alert.Text); 
                    alert.Accept();
                }
                catch (WebDriverTimeoutException)
                {
                   
                }
                Thread.Sleep(5000);

                home.GoTo();
                Assert.IsTrue(Driver.Url.Contains("/home"));
                Thread.Sleep(5000);
                Driver.FindElement(By.XPath("//button[@routerlink='/signup']")).Click();

            }
        }


    }
}
