using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorytmyZPowrotami.Algorytmy
{
    class ProblemOśmiuHetmanów
    {
        // Największy skok w czasie wykonania następuje przy przejściu z n = 29 na n = 30
        // Szacowana złożoność: O(n!)
        const int n = 29;
        const int d = (2 * n) - 1; 
        int[] pionki = new int[n]; // pozycja w kolumnie (x[i] = j  to i-ta kolumna i j-ty wiersz)
        bool[] a = new bool[n]; // brak hetmana w wierszy
        bool[] b = new bool[d]; // brak hetmana na jednej przekątnej 
        bool[] c = new bool[d]; // brak hetmana na drugiej przekątnej
        bool q = false;


        private void Próbuj8H(int i, ref bool q)
        {
            int j = -1;
            do
            {
                j++;
                q = false;
                try
                {
                    if (a[j] && ( b[i + j]) && c[i - j + n - 1])
                    {
                        pionki[i] = j;
                        a[j] = false;
                        b[i + j] = false;
                        c[i - j + n - 1] = false;
                        if (i < n - 1)
                        {
                            Próbuj8H(i + 1, ref q);
                            if (!q)
                            {
                                a[j] = true;
                                b[i + j] = true;
                                c[i - j + n - 1] = true;
                            }
                        }
                        else q = true;
                    }
                }
                catch (Exception e) 
                {
                    Console.WriteLine($"i = {i}, j = {j}");
                }
            } while (!q && (j!=n-1));
        }

        public void Hetmani()
        {
            Array.Fill(a, true);
            Array.Fill(b, true);
            Array.Fill(c, true);
            bool q = false;
            Próbuj8H(0, ref q);
            Console.WriteLine($"Rozwiązanie dla n = {n}");
            if (q) 
            {
                DrukujPlanszę();
            }
            else
            {
                Console.WriteLine("Nie znaleziono rozwiązania.");
            }
        }

        private void DrukujPlanszę()
        {
            int[,] plansza = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                plansza[i, pionki[i]] = 1;
            }
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                Console.Write("[ ");
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{plansza[i, j]} ");
                }
                Console.Write("]\n");
            }
        }
    }
}
