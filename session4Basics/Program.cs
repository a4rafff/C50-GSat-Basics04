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

            #region Q5

            // Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward. What do you expect to see, and why?

            int pages = 400;

            Console.WriteLine("before bonus pages: " + pages);
            AddBonusPages(pages);
            Console.WriteLine("After bonus pages: " + pages);

            // this because the method passing the value of pages don't passing the variable  

            #endregion
        }

        public static int  AddBonusPages(int pages) {
            pages += 50;
            
            return pages;
        }


        //public static void PrintBookTitle(string title) {
        //    Console.WriteLine("Book title: " + title);
        //}



        //public static void PrintWelcomeMessage() {
        //    Console.WriteLine("Welcome to the Library!");
        //}
    }
}

