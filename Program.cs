namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Area deyə Method(lar) yaradılır.
            //1. Çevrənin sahəsi - S = p*r² (p=3)
            //2. Düzbucaqlının sahəsi - S = a*b
            //3. Düzbucaqlı paralelpipedin tam səthinin sahəsi - S=2(a*b+a*c+b*c)
            //4. Üçbucaqlının daxilinə çəkilmiş çevrənin sahəsi - S=p*r; p=(a+b+c)/2
            //        }
            {
                {
                    Console.WriteLine("Enter r (radius) : ");
                    int r = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter p (Perimeter) : ");
                    int p = int.Parse(Console.ReadLine());
                    Console.WriteLine(Area(p, r));
                    Console.WriteLine($"Area of circle is {Area(p,r)}");
                    Console.WriteLine();

                    Console.WriteLine("Enter length : ");
                    int a = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter widdth : ");
                    int b = int.Parse(Console.ReadLine());
                    Console.WriteLine(AreaOfRectangle(a, b));
                    Console.WriteLine($"Area of rectangle is {AreaOfRectangle(a,b)}");
                    Console.WriteLine();

                    Console.WriteLine("Enter x : ");
                    int x = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter y : ");
                    int y = int.Parse(Console.ReadLine());
                    Console.WriteLine("ENter z : ");
                    int z = int.Parse(Console.ReadLine());
                    Console.WriteLine(AreaOfRectanglePrism(x, y, z));
                    Console.WriteLine($"Area of Rectangle Prism is {AreaOfRectanglePrism(x,y,z)}");
                    Console.WriteLine();

                    Console.WriteLine("Enter a : ");
                    int a2 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter b : ");
                    int b2 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter c : ");
                    int c2 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter r (radius) : ");
                    int r2 = int.Parse(Console.ReadLine());
                    Console.WriteLine(AreaOfCircleInsideTheTriangle(a2, b2, c2, r2));
                    Console.WriteLine($"Area of Circle inside the triangle is {AreaOfCircleInsideTheTriangle(a2,b2,c2,r2)}");
                }
            }
        }

        public static int Area(int p, int r)
        {
            int S = p * r * r;
            return S;
        }
        public static int AreaOfRectangle(int a, int b)
        {
            int S = a * b;
            return S;
        }
        public static int AreaOfRectanglePrism(int a, int b, int c)
        {
            int S = 2 * (a * b + a * c + b * c);
            return S;
        }

        public static int AreaOfCircleInsideTheTriangle(int a, int b, int c, int r)
        {
            int p = (a + b + c) / 2;
            int S = p * r;
            return S;
        }
    }
}
