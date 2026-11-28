using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

IWebDriver driver= new ChromeDriver();

driver.Manage().Window.Maximize();
driver.Navigate().GoToUrl("https://www.saucedemo.com/");

IWebElement username =driver.FindElement(By.XPath("//input[@id='user-name']"));
username.SendKeys("wrong_user");

IWebElement password = driver.FindElement(By.XPath("//input[@id='password']"));
password.SendKeys("secret_sauce");

IWebElement loginbutton = driver.FindElement(By.XPath("//input[@id='login-button']"));
loginbutton.Click();

Thread.Sleep(3000);

string currenturl = driver.Url;

if (!(currenturl.Contains("inventory")))
{
    System.Console.WriteLine("Invalid login: Pass");
}
else
{
    System.Console.WriteLine("Invalid login: Fail");
}


for (int i = 0; i < 20; i++)
{
    username.SendKeys(Keys.Backspace);
}

for (int i = 0; i < 20; i++)
{
    password.SendKeys(Keys.Backspace);
}

Thread.Sleep(3000);

username.SendKeys("standard_user");
password.SendKeys("secret_sauce");
loginbutton.Click();

Thread.Sleep(2000);

currenturl=driver.Url;

if (currenturl.Contains("inventory"))
{
    System.Console.WriteLine("Valid login: Pass");
}
else
{
    System.Console.WriteLine("Valid login: Fail");
}

driver.Quit();



