/*
using System;
using static System.Console;

class Program{
    static void Main(){
        Card c = new Card("AC");
        WriteLine($"rank = {c.rank}, suit = '{c.suit}'");
        Card c2 = new Card("10H");
        WriteLine($"rank = {c2.rank}, suit = '{c2.suit}'");
        Hand h = new Hand("AD 2S AC 4C 4D");
        Hand g = new Hand("7S 2C 7C 7H 8D");
        WriteLine(h.compare(g));
        Hand h2 = new Hand("AD 4C 3S 5C 6D");
        Hand g2 = new Hand("7D 9C 10H QH JH");
        WriteLine(h2.compare(g2));
        Hand h3 = new Hand("9H 9S 9D 9C KC");
        Hand g3 = new Hand("QH 2C QS QD QC");
        WriteLine(h3.compare(g3));
        Hand h4 = new Hand("7D 2D 7H 2H 3S");
        Hand g4 = new Hand("7C 7S 4D 5C KC");
        WriteLine(h4.compare(g4));


    }
}
*/



/*
class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle((2, 3), (8, 10));
        Rectangle s = new Rectangle((5, 5), (10, 7));
        Rectangle t = new Rectangle((2, 8), (3, 10));
        Rectangle u = new Rectangle((4, 6), (6, 8));

        Console.WriteLine(r.upperLeft());        // (2, 3)
        Console.WriteLine(r.lowerRight());       // (8, 10)
        Console.WriteLine(r.str());              // (2, 3) - (8, 10)
        Console.WriteLine(r.perimeter());        // 26
        Console.WriteLine(r.area());             // 42
        Console.WriteLine(r.contains(s));        // False
        Console.WriteLine(r.contains(t));        // True
        Console.WriteLine(s.contains(u));        // False
        Console.WriteLine(r.overlap(s));         // True
        Console.WriteLine(s.overlap(t));         // False
        Console.WriteLine(t.overlap(r));         // True
        Console.WriteLine(u.overlap(s));         // True
        Console.WriteLine(r.intersect(s).str()); // (5, 5) - (8, 7)
        Console.WriteLine(s.intersect(t).str()); // e.g. (5, 8) - (3, 7)
        Console.WriteLine(t.intersect(r).str()); // (2, 8) - (3, 10)
        Console.WriteLine(u.intersect(s).str()); // (5, 6) - (6, 7)
    }
}


static int Reverse(int x)
    {
        int sign = x < 0 ? -1 : 1;
        x = Math.Abs(x);
        int y = 0;

        while (x > 0)
        {
            if ((y > ((int.MaxValue - x % 10) / 10) && sign == 1) || (y > ((int.MaxValue - x % 10) / 10) + 1 && sign == -1))
            {
                return 0;
            }
                
            y = y * 10 + x % 10;
            x /= 10;
        }

        y *= sign;

        return y;

    }
*/
