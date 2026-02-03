using hw16;

static int SumDigits(int number)
{
    return Math.Abs(number).ToString().Sum(c => c - '0');
}
//Zad1
int[] numbers = { 121, 75, 81, 34, 99 };

var ascSort =
    from n in numbers
    orderby SumDigits(n)
    select n;

var descSort =
    from n in numbers
    orderby SumDigits(n) descending
    select n;

foreach (var n in ascSort)
    Console.WriteLine(n);

foreach (var n in descSort)
    Console.WriteLine(n);

//Zad2
string[] countries1 = { "Ukraine", "Poland", "Germany", "France" };
string[] countries2 = { "France", "Italy", "Germany", "Spain" };

var difference =
    from c in countries1
    where !(from c2 in countries2 select c2).Contains(c)
    select c;

var intersection =
    from c in countries1
    where (from c2 in countries2 select c2).Contains(c)
    select c;

var union =
    (from c in countries1 select c)
    .Concat(from c in countries2 select c)
    .Distinct();

var uniqueFirst =
    (from c in countries1 select c).Distinct();

foreach (var c in difference)
    Console.WriteLine(c);

foreach (var c in intersection)
    Console.WriteLine(c);

foreach (var c in union)
    Console.WriteLine(c);

foreach (var c in uniqueFirst)
    Console.WriteLine(c);

//Zad3
Device[] devices1 =
{
                new Device { Name = "Phone", Manufacturer = "Samsung", Price = 800 },
                new Device { Name = "TV", Manufacturer = "LG", Price = 1200 },
                new Device { Name = "Laptop", Manufacturer = "Dell", Price = 1500 }
            };

Device[] devices2 =
{
                new Device { Name = "Monitor", Manufacturer = "LG", Price = 400 },
                new Device { Name = "Tablet", Manufacturer = "Samsung", Price = 600 },
                new Device { Name = "Printer", Manufacturer = "HP", Price = 300 }
            };

var devDifference =
    from d in devices1
    where !(from d2 in devices2 select d2.Manufacturer).Contains(d.Manufacturer)
    select d;

var devIntersection =
    from d in devices1
    where (from d2 in devices2 select d2.Manufacturer).Contains(d.Manufacturer)
    select d;

var devUnion =
    (from d in devices1 select d)
    .Concat(from d in devices2 select d)
    .GroupBy(d => d.Manufacturer)
    .Select(g => g.First());

foreach (var d in devDifference)
    Console.WriteLine(d.Name);

foreach (var d in devIntersection)
    Console.WriteLine(d.Name);

foreach (var d in devUnion)
    Console.WriteLine(d.Name);