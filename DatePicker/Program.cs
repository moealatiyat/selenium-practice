using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

IWebDriver driver = new ChromeDriver();
driver.Manage().Window.Maximize();
driver.Navigate().GoToUrl("https://jqueryui.com/datepicker/");
IWebElement frame = driver.FindElement(By.XPath("//iframe[@class='demo-frame']"));
driver.SwitchTo().Frame(frame);

IWebElement datePicker = driver.FindElement(By.Id("datepicker"));
datePicker.Click();

IList<IWebElement> dates = driver.FindElements(By.XPath("//table[@class='ui-datepicker-calendar']//a"));
foreach(IWebElement date in dates)
{
    if (date.Text == "15")
    {
        date.Click();
        break;
    }

}
System.Console.WriteLine(datePicker.GetAttribute("value"));

Thread.Sleep(2000);

driver.Quit();
