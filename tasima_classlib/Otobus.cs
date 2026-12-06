namespace tasima_classlib
{
    public class Otobus : tasima_interface
    {
        public int Kapasite { get; set; }
        public string Guzergah_No { get; set; }
        public int bakiye { get; set; }
        public int YolcuSayisi { get; set; } 

        //fonksiyonlar
        public int BakiyeSorgula() {return bakiye;}
        public int KapasiteSorgula() { return Kapasite; }
        public int UcretTahsilEt() { bakiye += 20; return bakiye; }

        public string YolcuAl()
        {
            if (YolcuSayisi < Kapasite) { YolcuSayisi++; return "Y"; }

            else return "N";
        }
    }
}
