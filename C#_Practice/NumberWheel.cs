/*
class Program 
{

    static void Main()
    {
        int n = Convert.ToInt16(Console.ReadLine());
        printProbability(n);
    }

    static void printProbability(int n)
    {
        int totalCases = (int)Math.Pow(n + 1, 3); 
        int possibleCases = 0;
        if (n <= 3){
            Console.WriteLine($"1/{totalCases}");
        }
        else{
            for (int i=0; i<=n; ++i){
                for (int j=0; j<=n; ++j){
                    for (int k=0; k<=n; ++k){
                        if ((i + j + k) % 10 == 0){
                            possibleCases++;
                        }
                
            } 
            }
            }
            int divisor = GCD(possibleCases, totalCases);
            Console.WriteLine($"{possibleCases/divisor}/{totalCases/divisor}");
        }
    }
    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
}
*/