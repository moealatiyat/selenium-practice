using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System.Threading;

IWebDriver driver = new ChromeDriver();

driver.Manage().Window.Maximize();
driver.Navigate().GoToUrl("https://demowebshop.tricentis.com");

driver.FindElement(By.LinkText("Books")).Click();
Thread.Sleep(2000);
driver.FindElement(By.LinkText("Computing and Internet")).Click();
Thread.Sleep(2000);
driver.FindElement(By.Id("add-to-cart-button-13")).Click();
Thread.Sleep(2000);
driver.FindElement(By.LinkText("Shopping cart")).Click();
Thread.Sleep(2000);

IWebElement dropdown = driver.FindElement(By.Id("CountryId"));
SelectElement country=new SelectElement(dropdown);

country.SelectByText("Canada");
Thread.Sleep(1500);
country.SelectByIndex(3);
Thread.Sleep(1500);
country.SelectByValue("89");

System.Console.WriteLine(country.SelectedOption.Text);

driver.Quit();