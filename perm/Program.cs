namespace perm
{
    class Program
    {
        public const int n = 4;
        static int[] w = [2, 1, 2, 1];
        static int s = ObliczIlośćLiczb();
        static int[] p = new int[s];
        static void Main(string[] args)
        {
            Console.WriteLine("Permutacje n = 4 z wektorem powtórzeń w[2,1,2,1]\n");
            Perm(0);

            int k = 2;

            Console.WriteLine($"\nWariacje bez powtórzeń V({n},{k})\n");
            WariacjeBezPowtórzeń(0,k, new int[k], new bool[n]);
            Console.WriteLine($"\nWariacje z powtórzeniami V({n},{k})\n");
            WariacjeZPowtórzeniami(0, k, new int[k]);
            Console.WriteLine($"\nKombinacje bez powtórzeń C({n},{k})\n");
            KombinacjeBezPowtórzeń(0, 0, k, new int[k]);
            Console.WriteLine($"\nKombinacje z powtórzeniami C({n},{k})\n");
            KombinacjeZPowtórzeniami(0, 0, k, new int[k]);





        }

        static void Perm(int k)
        {
            if (k < s)
            {
                for (int i = 0; i < n; i++)
                {
                    if (w[i] > 0)
                    {
                        w[i]--;
                        p[k] = i+1;
                        Perm(k+1);
                        w[i]++;
                    }
                }
            }
            else
            {
                Drukuj(p);
            }
        }

        static void WariacjeBezPowtórzeń(int poz, int k, int[] b, bool[] użyte)
        {
            if (poz == k)
            {
                Drukuj(b);
                return;
            }
            for (int i = 0; i < n; i++)
            {
                if (!użyte[i])
                {
                    użyte[i] = true;
                    b[poz] = i;
                    WariacjeBezPowtórzeń(poz + 1, k, b, użyte);
                    użyte[i] = false;
                }
            }
        }

        static void WariacjeZPowtórzeniami(int poz, int k, int[] b)
        {
            if (poz == k)
            {
                Drukuj(b);
                return;
            }
            for (int i = 0; i < n; i++)
            {
                b[poz] = i;
                WariacjeZPowtórzeniami(poz + 1, k, b);
            }
        }

        static void KombinacjeBezPowtórzeń(int poz, int start, int k, int[] b)
        {
            if (poz == k)
            {
                Drukuj(b);
                return;
            }
            for (int i = start; i <= n; i++)
            {
                b[poz] = i;
                KombinacjeBezPowtórzeń(poz + 1, i + 1, k, b);
            }
        }

        static void KombinacjeZPowtórzeniami(int poz, int start, int k, int[] bufor)
        {
            if (poz == k)
            {
                Drukuj(bufor);
                return;
            }
            for (int i = start; i < n; i++)
            {
                bufor[poz] = i;
                KombinacjeZPowtórzeniami(poz + 1, i, k, bufor);
            }
        }
        static void Drukuj(int[] permutacje)
        {
            Console.Write("\n[");
            foreach(int i in permutacje)
            {
                Console.Write($" {i}");
            }
            Console.Write(" ]\n");
        }
        static int ObliczIlośćLiczb()
        {
            int s = 0;
            for (int j = 0; j < n; j++)
            {
                s += w[j];
            }
            return s;
        }
    }
}
