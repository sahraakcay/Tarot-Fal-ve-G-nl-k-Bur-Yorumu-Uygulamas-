namespace TarotFalDönemSonuProjeSinif
{
    public class BurcYorumlari
    {
        
        private static Dictionary<string, string> yorumlar = new Dictionary<string, string>()
        {
        { "Koç", "Bugün enerjin yüksek, yeni başlangıçlar yapabilirsin." },
        { "Boğa", "Maddi konularda dikkatli olmalısın." },
        { "İkizler", "İletişim trafiğin artıyor." },
        { "Yengeç", "Duygusal bir gün seni bekliyor." },
        { "Aslan", "Özgüveninle dikkat çekeceksin." },
        { "Başak", "Detaylara takılmamaya çalış." },
        { "Terazi", "Kararsızlık yaşayabilirsin." },
        { "Akrep", "Sezgilerin çok güçlü." },
        { "Yay", "Yeni planlar yapabilirsin." },
        { "Oğlak", "Sorumlulukların artıyor." },
        { "Kova", "Yaratıcılığın ön planda." },
        { "Balık", "Duygusal dengeyi korumalısın." }
        };
        public string YorumGetir(string burc)
        {
            return yorumlar[burc];
        }
        public void YorumGuncelle(string burc, string yeniYorum)
        {
            yorumlar[burc] = yeniYorum;
        }
    }
}
