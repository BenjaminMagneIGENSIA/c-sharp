using System.Diagnostics;
Console.WriteLine("Calcul de performance séquentiel");
var sw = Stopwatch.StartNew();
//Non éxécute 50 millions de calculs
for (int x = 0;x < 10; x++)
{
double sum = 1;
    for (int i = 0; i < 50_000_000; i++)
    {
        //cosinus
        sum += Math.Sin(i) + Math. Cos(i);
        //Racine carrée
        sum += Math.Sqrt(i);
        // Exp + Log
        sum += Math.Exp(i % 10) + Math. Log(i+ 1);
        //Puissances
        sum += Math.Pow(i % 100, 3);
        //Multiplication rule 
        sum *= 1.0000001;
    }
}
sw.Stop();
Console.WriteLine($"Temps de calcul séquentiel : {sw.ElapsedMilliseconds} ms");

Console.WriteLine("Calcul du performance en thread : ");
var swThr = Stopwatch.StartNew();                                                                
Parallel.For(0,10,thrNumber=>{
            double sum = 1;
                for (int i = 0; i < 50_000_000; i++)
                {
                    //cosinus
                    sum += Math.Sin(i) + Math. Cos(i);
                    //Racine carrée
                    sum += Math.Sqrt(i);
                    // Exp + Log
                    sum += Math.Exp(i % 10) + Math. Log(i+ 1);
                    //Puissances
                    sum += Math.Pow(i % 100, 3);
                    //Multiplication rule 
                    sum *= 1.0000001;
                }
        
    });
swThr.Stop();
Console.WriteLine($"Temps de calcul : {swThr.ElapsedMilliseconds} ms");