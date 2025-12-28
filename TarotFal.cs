using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TarotFalDönemSonuProjeSinif
{
    public class TarotFal:IFal
    {
        public string YorumGetir(string burc, string ad)
        {
            string yorum = "";
            return $"Sevgili {ad}, {yorum}";
        }

    
        public string YorumGetir(string dosyaAdi)
        {
            if (File.Exists(dosyaAdi))
            {
                return File.ReadAllText(dosyaAdi);
            }
            else
            {
                return "Fal dosyası bulunamadı.";
            }
        }
    
}
}
