using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorytmyZPowrotami.Algorytmy
{
    class ProblemSkoczka
    {
        const int n = 5;
        int[,] h = new int[n, n];
        int[] a = [2, 1, -1, -2, -2, -1, 1, 2];
        int[] b = [1, 2, 2, 1, -1, -2, -2, -1];
        bool tylkoPierwsze;

        public ProblemSkoczka(bool tylkoPierwsze)
        {
            this.tylkoPierwsze = tylkoPierwsze;
        }

        private void Próbuj(int i, int x, int y, ref bool q)
        {
            int u, v, k;
            k = -1;
            do
            {
                k++;
                u = x + a[k];
                v = y + b[k];
                if ((u >= 0 && u < n)
                    && (0 <= v && v < n)
                    && (h[u, v] == 0))
                {
                    h[u, v] = i + 1;
                    if (i < (n * n) - 1)
                    {
                        Próbuj(i + 1, u, v, ref q);
                    }
                    else
                    {
                        DrukujMacierz(h);
                        q = true;
                    }
                    h[u, v] = 0;
                }
            } while (tylkoPierwsze ?
                !q && (k < 7) :
                k < 7);
        }

        public void Skoczek()
        {
            string rozwiązanie = tylkoPierwsze ?
                "Rozwiązanie" :
                "Rozwiązania";
            bool q = false;
            h[2, 2] = 1;
            Console.WriteLine($"{rozwiązanie} dla h = {n}x{n}:\n");
            Próbuj(1, 2, 2, ref q);
            if (!q)
            {
                Console.WriteLine($"Nie znaleziono rozwiązania dla h = {n}x{n}");
                return;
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
                    Console.Write($"{a[i, j]} ");
                }
                Console.Write("]\n");
            }
        }
    }
}
