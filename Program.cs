using System.Collections;
namespace ArrayCountDouplicate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            ArrayList arrlist1 = new ArrayList();
            for (int i = 0; i < 10; i++)
            {
                arrlist1.Add(rnd.Next(1, 10));
            }
            Console.WriteLine("arrlist1.Count: {0}", arrlist1.Count);
            int arrcount = arrlist1.Count;
            for (int i2 = 0; i2 < arrlist1.Count; i2++)
            {
                Console.WriteLine("arrlist1 value: {0}, i2 = index: {1}", arrlist1[arrcount - 1], i2);
                arrcount--;
            }
            arrcount = arrlist1.Count;
            Console.WriteLine("arrlist1.Count: {0}", arrlist1.Count);
            int cnt = 0;
            while (cnt < arrlist1.Count)
            {
                Console.WriteLine("arrlist1: {0}", arrlist1[cnt]);
                cnt++;
            }
            int cont = 0;
            int pos = 0;
            int sear = 1;
            int conv = 0;
            for (int i = 0; i <= arrlist1.Count; i++)
            {
                if (pos >= 10) { break; }
                if (Convert.ToInt32(arrlist1[pos]).Equals(sear))
                {
                    cont++;
                    conv = Convert.ToInt32(arrlist1[pos]);
                    Console.WriteLine("arrlist1: [pos]: {0} equals; counter: {1} ++", arrlist1[pos], cont);
                    Console.WriteLine("Same number: {0} conv: {1} sear: {2}", pos, conv, sear);
                }
                sear++;
                pos++;
            }
            Console.WriteLine("Same value.Content = {0} ", cont);
        }
    }
}
