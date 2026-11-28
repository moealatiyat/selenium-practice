using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

IWebDriver driver = new ChromeDriver();

driver.Manage().Window.Maximize();
driver.Navigate().GoToUrl("https://demowebshop.tricentis.com/");


driver.FindElement(By.LinkText("Register")).Click();

Thread.Sleep(3000);

IList<IWebElement> genderButtons = driver.FindElements(By.Name("Gender"));
genderButtons[1].Click();

System.Console.WriteLine(genderButtons[1].Selected);

driver.FindElement(By.LinkText("Log in")).Click();

Thread.Sleep(3000);

IWebElement rememberMe = driver.FindElement(By.Id("RememberMe"));

if (!rememberMe.Selected)
{
    rememberMe.Click();
}

Thread.Sleep(2000);

System.Console.WriteLine(rememberMe.Selected);

driver.Quit();





