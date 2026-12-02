using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            //#region Q1
            //// Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price(index 1).

            //double[] price = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(price[1]);
            //#endregion

            //#region Q2
            //// Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

            //int[,] shelfCopies = { {3,5 }, {1,4 } };
            //Console.WriteLine(shelfCopies[1, 0]);

            //#endregion

            //#region Q3
            //// Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main.
            //PrintWelcomeMessage();
            //#endregion

            //#region Q4
            //// Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code".
            //PrintBookTitle("Clean Code");
            //#endregion

            //#region Q5

            //// Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward. What do you expect to see, and why?

            //int pages = 400;

            //Console.WriteLine("before bonus pages: " + pages);
            //AddBonusPages(pages);
            //Console.WriteLine("After bonus pages: " + pages);

            //// this because the method passing the value of pages don't passing the variable  

            //#endregion

            //#region Q6

            ////Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?


            //double[] prices = { 25.5, 40.0 };
            //Console.WriteLine("Before discount: " + prices[0]);
            //ApplyDiscount(prices);
            //Console.WriteLine("After discount: " + prices[0]);

            ////because in reference type when aplly in the same object passin by reference and passing value give me the same result and in this case have two address in stack  refer same object in heap,

            //#endregion


            //#region Q7
            //// Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.Call it and print pages afterward. How is the result different from question 5 ?

            //int pages = 400;

            //Console.WriteLine("before bonus pages: " + pages);
            //AddBonusPages(ref pages);
            //Console.WriteLine("After bonus pages: " + pages);

            //// this because the method passing the reference of pages variable so it will change the value of pages variable in main method


            //#endregion

            //#region Q8

            ////Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward

            //double[] arr = { 25.5, 40.0 };
            //Console.WriteLine("Before replace: " + arr.Length);
            //ReplaceArray(ref arr);
            //Console.WriteLine("After replace: " + arr.Length);

            //#endregion

            //#region Q9

            //// Write a method bool TryGetPrice(string title, out double price) that returns true and sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it and print the price if found

            //if (TryGetPrice("Clean Codeeeee", out double price))
            //{
            //    Console.WriteLine("Price: " + price);
            //}
            //else
            //{
            //    Console.WriteLine("Price: " + price);
            //}
            //#endregion

            //#region Q10

            //// Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call it once with only a title, and once passing both a title and pages.

            //PrintBookInfo("Clean Code");
            //PrintBookInfo("Clean Code", 500);

            //#endregion

            //#region Q11
            //PrintBookInfo(pages: 600, title: "Clean Code");

            //#endregion

            #region Q12

            // Write a method PrintAllTitles(params string[] titles) that prints each title on its own line. Call it with three book titles.

            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Design Patterns");

            #endregion
        }

        public static void PrintAllTitles(params string[] titles) {

            foreach (string title in titles) {
                Console.WriteLine(title);
            }
        }

        //public static void PrintBookInfo(string title, int pages = 300) { 
        //  Console.WriteLine($"Book title: {title}, Pages: {pages}");
        //}

        //public static bool TryGetPrice(string title, out double price) { 
        //    if (title == "Clean Code") {
        //        price = 25.5;
        //        return true;
        //    } else {
        //        price = 0;
        //        return false;
        //    }
        //}

        //public static void ReplaceArray(ref double[] prices) {

        //    prices = new double[] { 10.0, 12.5, 15.0 };


        //}


        //public static void ApplyDiscount(double[] prices) {
        //    prices[0] -= 5;
        //}

        //public static int  AddBonusPages(int pages) {
        //    pages += 50;

        //    return pages;
        //}

        //public static int AddBonusPages(ref int pages)
        //{
        //    pages += 50;

        //    return pages;
        //}


        //public static void PrintBookTitle(string title) {
        //    Console.WriteLine("Book title: " + title);
        //}



        //public static void PrintWelcomeMessage() {
        //    Console.WriteLine("Welcome to the Library!");
        //}
    }
}

