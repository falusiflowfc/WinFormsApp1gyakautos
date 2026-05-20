using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1gyakautos
{
    internal class Gyarto
    {
        public int GyartoID { get; set; }
        public string GyartoNev { get; set; }

        public Gyarto(int gyartoID, string gyartoNev)
        {
            GyartoID = gyartoID;
            GyartoNev = gyartoNev;
        }

        public override string ToString()
        {
            return $"{GyartoNev}";
        }
    }
}
