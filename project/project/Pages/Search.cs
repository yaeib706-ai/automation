using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using project.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Pages
{
    public class SearchSolutionPage : BasePage
    {
        public SearchSolutionPage(IWebDriver driver) : base(driver) { }


        public void LeaveFieldWithTab(By by)
        {
            var element = WaitAndFind(by);
            element.SendKeys(Keys.Tab);
        }


        public void FillSubject(string subject)
        {
            if (string.IsNullOrWhiteSpace(subject))
                return;

            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            wait.Until(d => d.FindElement(By.Name("subject")).Displayed);

            var select = new SelectElement(Driver.FindElement(By.Name("subject")));

            wait.Until(d => select.Options.Count > 1);

            select.SelectByValue(subject.Trim());
        }




        public void FillGrade(string grade)
        {
            if (string.IsNullOrWhiteSpace(grade))
                return;

            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            wait.Until(d => d.FindElement(By.Name("grade")).Enabled);

            var select = new SelectElement(Driver.FindElement(By.Name("grade")));

            wait.Until(d => select.Options.Count > 1);

            select.SelectByValue(grade.Trim());

        }


        public void FillBook(string book)
        {
            if (string.IsNullOrWhiteSpace(book))
                return;

            WebDriverWait wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));

            wait.Until(d => d.FindElement(By.Name("book")).Enabled);

            var select = new SelectElement(Driver.FindElement(By.Name("book")));

            wait.Until(d => select.Options.Count > 1);

            select.SelectByText(book.Trim());
        }


        public void FillPage(string page)
        {
            if (!string.IsNullOrEmpty(page))
                Driver.FindElement(By.Name("page")).SendKeys(page);
        }

        public void FillExercise(string exercise)
        {
            if (!string.IsNullOrEmpty(exercise))
                Driver.FindElement(By.Name("exercise")).SendKeys(exercise);
        }

        public void FillSection(string section)
        {
            if (!string.IsNullOrEmpty(section))
                Driver.FindElement(By.Name("section")).SendKeys(section);
        }

        public void FillSubSection(string subSection)
        {
            if (!string.IsNullOrEmpty(subSection))
                Driver.FindElement(By.Name("subSection")).SendKeys(subSection);
        }

        public void Submit()
        {
            WaitAndFind(By.XPath("//button[text()='חיפוש פתרון']")).Click();
        }

    }

}