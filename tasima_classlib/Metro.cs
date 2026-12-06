using System;
using System.Collections.Generic;
using System.Text;

namespace tasima_classlib
{
    public class Metro : tasima_interface
    {
        public string Guzergah_No { get; set; }
        public int bakiye { get; set; }
        public int YolcuSayisi { get; set; }
        public int Kapasite { get; set; }

        //fonksiyonlar
        public int BakiyeSorgula() { return bakiye; }
        public int KapasiteSorgula() {return Kapasite;}
        public int UcretTahsilEt() { bakiye += 40; return bakiye; }
        public string YolcuAl()
        {
            if (YolcuSayisi < this.Kapasite) { YolcuSayisi++; return "Y"; }

            else return "N";
        }
    }
}
