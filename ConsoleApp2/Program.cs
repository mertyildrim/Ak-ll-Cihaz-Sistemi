using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AkilliLamba salonLambasi=new AkilliLamba();
            AkilliKlima yatakOdasiKlimasi = new AkilliKlima();
            UzaktanKumanda kumanda = new UzaktanKumanda();
            kumanda.CihaziCalistir(salonLambasi);
            kumanda.CihaziCalistir(yatakOdasiKlimasi);
            Console.WriteLine("\n--- Özel Yetenek Testi ---");
            yatakOdasiKlimasi.SicaklikAyarla(22);

            Console.ReadLine();

        }
        public interface IAkilliCihaz
        {
            void Ac();
            void Kapa();

        }
        public interface ISicaklikAyarlanabilir
        {
            void SicaklikAyarla(int derece);

        }
        public class AkilliLamba : IAkilliCihaz
        {
            public void Ac()
            {
                Console.WriteLine("[Lamba] Işıklar açıldı. Oda aydınlık.");
            }
            public void Kapa()
            {
                Console.WriteLine("[Lamba] Işıklar kapatıldı. Oda karanlık.");
            }
        }
        public class AkilliKlima : IAkilliCihaz, ISicaklikAyarlanabilir
        {
            public void Ac()
            {
             Console.WriteLine("[Klima] Klima çalışmaya başladı.");
            }
            public void Kapa()
            {
             Console.WriteLine("[Klima] Klima kapatıldı.");
            }
            public void SicaklikAyarla(int derece)
            {
                Console.WriteLine($"[Klima] Sıcaklık {derece} dereceye ayarlandı.");
            }
        }
        public class UzaktanKumanda
        {
            public void CihaziCalistir(IAkilliCihaz cihaz)
            {
                Console.WriteLine("\n--- Kumandadan Sinyal Gönderildi ---");
                cihaz.Ac();
                cihaz.Kapa();
            }
            

        }
    }
}
