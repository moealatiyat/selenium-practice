using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Json.Converters;
using OpenQA.Selenium.Chrome;
using System.Threading;

IWebDriver driver = new ChromeDriver();


driver.Manage().Window.Maximize();
driver.Navigate().GoToUrl("https://www.saucedemo.com/");
Thread.Sleep(3000);
IWebElement username = driver.FindElement(By.Id("user-name"));
username.SendKeys("standard_user");
IWebElement password = driver.FindElement(By.Name("password"));
password.SendKeys("secret_sauce");
IWebElement loginbutton = driver.FindElement(By.Id("login-button"));
loginbutton.Click();
Thread.Sleep(3000);

string currentUrl = driver.Url;

if (currentUrl.Contains("inventory"))
{
    System.Console.WriteLine("Test Pass, Password worked");
}
else
{
    System.Console.WriteLine("Test Failed");
}





