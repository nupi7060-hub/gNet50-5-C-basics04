using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Hello, World!");

#region Question 1
//Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
//the second price (index 1)
double[] prices = { 25.5, 40.0, 33.75 };
Console.WriteLine(prices[1]);
#endregion

#region Question 2
//Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
//shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0
int[,] shelfCopies =
{
    {3,5 },
    {1,4 }
};
Console.WriteLine(shelfCopies[1,0]);
#endregion

#region Question 3 
//Write a method called PrintWelcomeMessage that takes no parameters and prints
//"Welcome to the Library!".Call it from Main
static void PrintWelcomeMessage() 
{
    Console.WriteLine("Welcome to the Library!");
}
PrintWelcomeMessage();
#endregion

#region Question 4
//Write a method PrintBookTitle(string title) that prints "Book title: "
//+ title. Call it with"Clean Code".
static void PrintBookTitle(string title)
{
    Console.WriteLine("bookttitle" + title);
}
PrintBookTitle("Clean Code");
#endregion

#region Question 5
//Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
//int pages = 400; and print pages afterward. What do you expect to see, and why?
static void AddBonusPages(int pages)
{
    Console.WriteLine(pages + 50);
}
AddBonusPages(400);
#endregion

#region Question 6
//Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
//with double[] prices = { 25.5, 40.0 }
//; and print prices[0] afterward. What do you expect to
//see, and why?
double[]pricess = { 25.5, 40.0 };
ApplyDiscount(prices);
Console.WriteLine(prices[0]);
static void ApplyDiscount(double[] pricess)
{
    pricess[0] -= 5;
}
#endregion

#region Question 7
//Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
//Call it and print pages afterward. How is the result different from question 5?
int pages = 400;
AddBonusPagesByRef(ref pages);
Console.WriteLine(pages);
static void AddBonusPagesByRef(ref int pages)
{
    pages += 50;
}
#endregion

#region Question 8
//Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
//new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
//afterward.
double[] xprices = { 25.5, 40.0 };
static void ReplaceArray(ref double[] apricess)
{
    apricess = new double[] { 10.0, 12.5, 15.0 };
}
ReplaceArray(ref xprices);
Console.WriteLine(xprices.Length);
#endregion

#region Question 9
//Write a method bool TryGetPrice(string title, out double price) that returns true and sets
//price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0. Call it
//2
//and print the price if found
//Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
//it once with only a title, and once passing both a title and pages.
if (TryGetPrice("Clean Code", out double bookPrice))
{
    Console.WriteLine("Price: " + bookPrice);
}
else
{
    Console.WriteLine("Book not found");
}
static bool TryGetPrice(string title, out double price)
{
    if (title == "Clean Code")
    {
        price = 25.5;
        return true;
    }

    price = 0;
    return false;
}
#endregion

#region Question 11
//Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
//Call it with three book titles.
PrintAllTitles("Clean Code", "The Pragmatic Programmer", "pathon");
static void PrintAllTitles(params string[] titles)
{
    foreach (string title in titles)
    {
        Console.WriteLine(title);
    }
}
#endregion