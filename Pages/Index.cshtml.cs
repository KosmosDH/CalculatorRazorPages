using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics.Eventing.Reader;

namespace CalculatorRazorPages.Pages;

public class IndexModel : PageModel
{
    public string? Result { get; private set; }
    public void OnGet(double? a, double? b, string? operation)
    {
        if ( a != null && b != null)
        {
            switch (operation)
            {
                case "+":
                    Result = $"{a}+{b} = {a + b}";
                    break;
                case "-":
                    Result = $"{a}-{b} = {a - b}";
                    break;
                case "*":
                    Result = $"{a}*{b} = {a * b}";
                    break;
                case "/":
                    if (b != 0)
                        Result = $"{a}/{b} = {a / b}";
                    else Result = "Infinite";
                    break;
                default:
                    Result = "Incorrect arithmetic operation";
                    break;

            }
        }
    }
}
