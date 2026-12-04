using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorytmyZPowrotami.Algorytmy
{
    class ProblemHetmanówGradient
    {
        const int n = 30000;
        const int d = (2 * n) - 1; // ilość przekątnych
        int[] pionki = new int[n]; // pozycja w kolumnie (pionki[i] = j  to i-ta kolumna i j-ty wiersz)
        int[] b = new int[d]; // ilośc hemtanów na przekątnej
        int[] c = new int[d]; // ilość hetmanów na drugiej przekątnej


        public ProblemHetmanówGradient()
        {
            PermutacjaHetmanów();
        }
        private void Próbuj8H()
        {
            int zamiany = 0;
            do
            {
                zamiany = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = i+1; j < n; j++)
                    {
                        if (JestAtakowany(i) || JestAtakowany(j))
                        {
                            if (ZamieńHetmanów(i, j)) zamiany++;
                            else ZamieńHetmanów(i, j); // jeśli nie zmiejsza ilości kolizji to zamieniamy spowrotem
                        }

                    }
                }
            } while (zamiany > 0 && Kolizje() != 0);
        }

        public void Hetmani()
        {
            Console.WriteLine("Początka permutacja:");
            if (n <= 100) DrukujPlanszę();
            Console.WriteLine("Ilość kolizji: " + Kolizje());
            int i = 0;
            while (true)
            {
                i++;
                Próbuj8H();
                if (Kolizje() == 0 || i > 100) break;
                PermutacjaHetmanów();
            
            }
            Console.WriteLine($"\n Końcowy rozkład:");
            if (n <= 100) DrukujPlanszę();
            Console.WriteLine("Ilość kolizji: " + Kolizje());
            Console.WriteLine("Ilość permutacji: " + i);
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

        private readonly Random rnd = new Random();
        private void PermutacjaHetmanów()
        {
            for (int i = 0; i < n; i++)
            {
                pionki[i] = i;

            }
            for (int i = n - 1; i > 0; i--)
            {
                int temp = pionki[i];
                int j = rnd.Next(0, i+1);
                pionki[i] = pionki[j];
                pionki[j] = temp;
            }
            // po wylosowaniu permutacji zapisuje informacje o kolizjach na diagonalnych
            for (int i = 0; i < d; i++)
            {
                b[i] = 0;
                c[i] = 0;
            }
            for (int i = 0; i < n; i++)
            {
                UstawHetmana(i, pionki[i]);
            }
        }

        private void UstawHetmana(int kolumna, int wiersz)
        {
            pionki[kolumna] = wiersz;
            b[kolumna + wiersz]++;
            c[kolumna - wiersz + n - 1]++;
        }

        // Rozdzielenie obliczania wzrostu kolizji od "UstawHetmana", aby nie wykonywać niepotrzebnych operacji
        // podczas zapisywania permutacji
        private int WzrostKolizji(int kolumna, int wiersz)
        {
            int wzrost = 0;
            if (b[kolumna + wiersz] > 1) wzrost++;
            if (c[kolumna - wiersz + n - 1] > 1) wzrost++;
            return wzrost;
        }

        private int UsuńHetmana(int kolumna)
        {
            int redukcja = 0;
            b[kolumna + pionki[kolumna]]--;
            if (b[kolumna + pionki[kolumna]] > 0) redukcja++;
            c[kolumna - pionki[kolumna] + n - 1]--;
            if(c[kolumna - pionki[kolumna] + n - 1] > 0) redukcja++;
            return redukcja;
        }

        private bool ZamieńHetmanów(int h1, int h2)
        {
            int temp = pionki[h1];
            int wzrost = 0;
            int spadek = 0;
            spadek += UsuńHetmana(h1);
            UstawHetmana(h1, pionki[h2]);
            wzrost += WzrostKolizji(h1, pionki[h1]);
            spadek += UsuńHetmana(h2);
            UstawHetmana(h2, temp);
            wzrost += WzrostKolizji(h2, pionki[h2]);
            
            // jeśli delta wynosi mniej niż 0 to znaczy że liczba kolizji spadła
            return wzrost < spadek ;
        }

        private int Kolizje()
        {
            int suma = 0;
            for (int i = 0; i < d; i++)
            {
                suma += Math.Max(0, b[i] - 1);
                suma += Math.Max(0, c[i] - 1);
            }
            return suma;
        }

        private bool JestAtakowany(int kolumna)
        {
            int wiersz = pionki[kolumna];
            if ((b[kolumna + wiersz] == 1) && c[kolumna - wiersz + n - 1] == 1)
                return false;

            return true;
        }
    }
}
