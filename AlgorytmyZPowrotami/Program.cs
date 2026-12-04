using AlgorytmyZPowrotami.Algorytmy;

namespace AlgorytmyZPowrotami
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //ProblemSkoczka problemSkoczka = new ProblemSkoczka(true);
            //problemSkoczka.Skoczek();

            //ProblemOśmiuHetmanów problemOśmiuHetmanów = new ProblemOśmiuHetmanów();
            //problemOśmiuHetmanów.Hetmani();

            //ProblemHetmanówGradient phg = new ProblemHetmanówGradient();
            //phg.Hetmani();

            ProblemSkoczkaWarnsdorf wd = new ProblemSkoczkaWarnsdorf(28);
            wd.Skoczek();

        }

    }


}
