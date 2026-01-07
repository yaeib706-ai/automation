using Microsoft.VisualStudio.TestTools.UnitTesting;
using project.Pages;
using project.Data;
using project.Pages;
using project.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project.Pages;
using project.Tests;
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
    public class SearchSolutionTest : BaseTest
    {
        [TestMethod]
        public void searchSolution()
        {
            var home = new HomePage(Driver);
            home.GoTo();
            Assert.IsTrue(Driver.Url.Contains("/home"));
            Thread.Sleep(5000);

            Driver.FindElement(By.CssSelector("a[routerlink='/search-solution']")).Click();
            Assert.IsTrue(Driver.Url.Contains("/search-solution"));
            // קריאה מהאקסל
            var reader = new Excl();
            DataTable dataTable = reader.ReadDataFromExcelFile(@"C:\Users\sbhtk\Desktop\פרויקט אוטומציה\search.xlsx");

            List<SearchData> usersList = new List<SearchData>();


            foreach (DataRow row in dataTable.Rows)
            {
                SearchData user = new SearchData

                {
                    Subject = row["מקצוע"].ToString(),
                    Grade = row["שכבה"].ToString(),
                    Book = row["ספר"].ToString(),
                    Page = row["עמוד"].ToString(),
                    Exercise = row["תרגיל"].ToString(),
                    Section = row["סעיף"].ToString(),
                    SubSection = row["תת סעיף"].ToString()
                };

                usersList.Add(user);
                Console.WriteLine($"SUBJECT FROM EXCEL: '{user.Subject}'");

            }

            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(By.Name("subject")).Displayed);
            // בשלב הזה רק בדקנו שהאקסל נקרא 


            var searchSolutionPage = new SearchSolutionPage(Driver);

            foreach (var user in usersList)//מעבר על רשימת המשתמשים
            {
                searchSolutionPage.FillSubject(user.Subject);
                searchSolutionPage.LeaveFieldWithTab(By.Name("subject"));

                //המתנה לשכבה
                wait.Until(d => d.FindElement(By.Name("grade")).Enabled);

                searchSolutionPage.FillGrade(user.Grade);
                searchSolutionPage.LeaveFieldWithTab(By.Name("grade"));


                wait.Until(d => d.FindElement(By.Name("book")).Enabled);

                searchSolutionPage.FillBook(user.Book);
                searchSolutionPage.LeaveFieldWithTab(By.Name("book"));

                searchSolutionPage.FillPage(user.Page);
                searchSolutionPage.LeaveFieldWithTab(By.Name("page"));

                searchSolutionPage.FillExercise(user.Exercise);
                searchSolutionPage.LeaveFieldWithTab(By.Name("exercise"));

                searchSolutionPage.FillSection(user.Section);
                searchSolutionPage.LeaveFieldWithTab(By.Name("section"));

                searchSolutionPage.FillSubSection(user.SubSection);
                searchSolutionPage.LeaveFieldWithTab(By.Name("subSection"));



                searchSolutionPage.Submit();

                try
                {
                    wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
                    wait.Until(driver => driver.SwitchTo().Alert());

                    var alert = Driver.SwitchTo().Alert();
                    Console.WriteLine(alert.Text); // אופציונלי
                    var alertText = alert.Text;
                    Assert.AreEqual("❗ חובה לבחור ספר, עמוד ותרגיל לחיפוש", alertText);
                    alert.Accept();
                } 


                catch (WebDriverTimeoutException)
                {
                    Assert.IsTrue(Driver.Url.Contains("/solution-results"));

                }


                home.GoTo();
                Driver.FindElement(By.CssSelector("a[routerlink='/search-solution']")).Click();

                wait.Until(d => d.FindElement(By.Name("subject")).Displayed);


            }
        }
    }
}