using System;
using System.Collections.Generic;
using System.Text;

namespace tasima_classlib
{
    public interface tasima_interface
    {
        int Kapasite { get; set; }
        int YolcuSayisi { get; set; }
        string Guzergah_No { get; set; }
        int bakiye { get; set;  }
        int BakiyeSorgula();
        int KapasiteSorgula();
        string YolcuAl();
        int UcretTahsilEt();
    }
}
