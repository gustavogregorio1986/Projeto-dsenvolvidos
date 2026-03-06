using System.Drawing;

var pt = (X: 1, Y: 2);

var slope = (double)pt.Y / (double)pt.X;
Console.WriteLine($"A line from the origin to the point {pt} has a slope of {slope}.");

var subscript = (A: 0, B: 0);
subscript = pt;
Console.WriteLine(subscript);

var namedData = (Name: "Morning observation", Temp: 17, Wind: 4);
var person = (FirstName: "", LastName: "");
var order = (Product: "guitar picks", style: "triangle", quantity: 500, UnitPrice: 0.10m);

Console.WriteLine(namedData);
Console.WriteLine(person);
Console.WriteLine(order);

Point pt3 = new Point(1, 1);
var pt4 = pt3 with { Y = 10 };
Console.WriteLine($"The two points are {pt3} and {pt4}");

static double Slope(Point p)
{
    if (p.X == 0)
        throw new DivideByZeroException("Não é possível calcular a inclinação quando X = 0.");

    return (double)p.Y / p.X;
}

var slopeResult = Slope(pt4);
Console.WriteLine($"The slope is {slopeResult}");


