using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorytmyZPowrotami.Algorytmy
{
    class ProblemSkoczkaWarnsdorf
    {
        int[] a = [-2, -1, 1, 2, 2, 1, -1, -2];
        int[] b = [1, 2, 2, 1, -1, -2, -2, -1];
        int n;
        bool tylkoPierwsze;

        private int[][] kolejności =
        {
            new[] {1,2,3,4,5,6,7,8},
            new[] {2,1,3,4,5,6,7,8},
            new[] {3,1,2,4,5,6,7,8},
            new[] {1,3,2,4,5,6,7,8},
            new[] {2,3,1,4,5,6,7,8},
            new[] {3,2,1,4,5,6,7,8},
            new[] {4,2,1,3,5,6,7,8},
            new[] {2,4,1,3,5,6,7,8},
            new[] {1,4,2,3,5,6,7,8},
            new[] {4,1,2,3,5,6,7,8},
            new[] {2,1,4,3,5,6,7,8},
            new[] {1,2,4,3,5,6,7,8},
            new[] {1,3,4,2,5,6,7,8},
            new[] {3,1,4,2,5,6,7,8},
            new[] {4,1,3,2,5,6,7,8},
            new[] {1,4,3,2,5,6,7,8},
            new[] {3,4,1,2,5,6,7,8},
            new[] {4,3,1,2,5,6,7,8},
            new[] {4,3,2,1,5,6,7,8},
        };

        public ProblemSkoczkaWarnsdorf(int n)
        {
            this.n = n;
        }

        private int[,] Warnsdorf(int n, int[] kolejność)
        {
            int[,] h = new int[n, n];
            int[,] sąsiedzi = new int[n, n];

            // Wypełnienie sąsiedzi[,] stopniami
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    int stopień = 0;
                    for (int k = 0; k < 8; k++)
                    {
                        int p = kolejność[k]-1;
                        int u = i + a[p];
                        int v = j + b[p];

                        if (u >= 0 && u < n && v >= 0 && v < n)
                            stopień++;
                    }
                    sąsiedzi[i, j] = stopień;
                }
            }
            int x = 0, y = 0, krok = 1;
            h[x, y] = krok;

            // Szukanie ścieżki przez wybór kroków z najmniejszą liczbą "sąsiadów"
            while (true)
            {
                int min = 9; // Najmniejszy stopień w danym kroku (9 bo o jeden większe od maksimum)
                int bestX = -1, bestY = -1;

                for (int k = 0; k <  8; k++)
                {
                    int p = kolejność[k]-1;
                    int u = x + a[p];
                    int v = y + b[p];
                    if(u >= 0 && u < n 
                        && v >= 0 && v < n
                        && h[u,v] == 0)
                    {
                        sąsiedzi[u,v]--;

                        if (sąsiedzi[u,v] < min)
                        {
                            min = sąsiedzi[u, v];
                            bestX = u; 
                            bestY = v;
                        }
                    }
                }

                if (bestX == -1 || bestY == -1)
                    break;

                x = bestX; 
                y = bestY;
                krok++;
                h[x, y] = krok;
            }
            return krok == n * n ? h : null;
        }

        public void Skoczek()
        {
            int[,] wynik = null;
            int liczbaPermutacji = 0;
            Console.WriteLine($"rozwiązanie dla h = {n}x{n}:\n");
            foreach (int[] kolejność in kolejności)
            {
                liczbaPermutacji++;
                wynik = Warnsdorf(n, kolejność);
                if (wynik != null) break;
            }
            if (wynik != null)
            {
                DrukujMacierz(wynik);
                Console.WriteLine($"\n liczba permutacji: {liczbaPermutacji}");
            } 
            else 
            {
                Console.WriteLine($"Nie znaleziono rozwiązania dla h = {n}x{n}");
            }
        }

        private void DrukujMacierz(int[,] a)
        {
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                Console.Write("[ ");
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{a[i, j]}");
                    DynamicznaSpacja(a[i, j]);
                }
                Console.Write("]\n");
            }
        }

        private void DynamicznaSpacja(int i)
        {
            if(n < 10)
            {
                if(i < 10)
                    Console.Write("  ");
                else Console.Write(" ");
                return;
            }
            if (n < 100)
            {
                if (i < 10)
                    Console.Write("   ");
                else if (i < 100) Console.Write("  ");
                else Console.Write (" ");
                return;
            }
            if (n < 1000)
            {
                if (i < 10)
                    Console.Write("    ");
                else if (i < 100) Console.Write("   ");
                else if (i < 1000) Console.Write("  ");
                else Console.Write(" ");
                return;
            }
        }
    }
}
