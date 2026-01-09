Console.WriteLine("Welcom to Islam's Carpet Cleaning Service");
Console.WriteLine("-------------------------------------------");
const int smallCarpet = 25;
const int largeCarpet = 35;
double taxRate = .06;

Console.WriteLine($"Price per small Carpet:  {smallCarpet}$");
Console.WriteLine($"Price per Large Carpet:  {largeCarpet}$ \n");

Console.Write("Enter Number Of SmallCarpet :");
int numOfSmallcarpet = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Number Of LargeCarpet :");
int numOfLargecarpet = Convert.ToInt32(Console.ReadLine());

int cost = (numOfSmallcarpet * smallCarpet) + (numOfLargecarpet * largeCarpet);
double tax = taxRate * cost;
double total = cost + tax;

Console.WriteLine($"\nNumber of small carpets:  {numOfSmallcarpet}");
Console.WriteLine($"Number of large carpets:  {numOfLargecarpet}");
Console.WriteLine($"Cost = {cost}$");
Console.WriteLine($"Tax = {tax}$");
Console.WriteLine("=======================================");
Console.WriteLine($"Total Estimate = {total}$");
Console.WriteLine("This estimate is valid for 30 days.");