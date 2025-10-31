// using System;
// using System.Transactions;
// using Gdk;
// using static System.Console;

// class Program1
// {
//     static void Main()
//     {
//         Time t = new Time(7, 4, true);
//         Time u = t + (5 * 60 + 2);
//         WriteLine(u);
//         Time v = u + 70;
//         WriteLine(v);
//         Time p = new Time(11, 59, true); // 11:59 PM
//         Time q = p + 1;                  // should be 12:00 AM
//         WriteLine(q); 
//         Time l = new Time(11, 59, false); // 11:59 AM
//         Time m = l + 1;                   // should be 12:00 PM
//         WriteLine(m);
                  

//     }
// }
// class Time
// {
//     int current;

//     public Time(int hours, int mins, bool isPM)
//     {
//         if (hours == 12) hours = 0;
//         current = hours * 60 + mins;
//         if (isPM) current += 12 * 60;
//         current %= 1440;
//     }

//     public override string ToString()
//     {
//         int currhours = current / 60;
//         if (currhours % 12 == 0) currhours = 12;
//         int currmin = current % 60;
//         bool currIsPM = current >= 720;
//         string period = currIsPM ? "PM" : "AM";
//         return $"{currhours}:{currmin:D2} {period}";
//     }

//     public static Time operator +(Time t, int n)
//     {
//         int newTime = (t.current + n) % 1440;
//         int newhours = newTime / 60;
//         if (newhours % 12 == 0) newhours = 12;
//         int newmin = newTime % 60;
//         bool newIsPM = newTime >= 720;
//         return new Time(newhours, newmin, newIsPM);
//     }
// }