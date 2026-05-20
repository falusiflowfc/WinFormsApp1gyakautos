using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1gyakautos
{
    internal class Valto
    {
        public int ValtoID { get; set; }
        public string ValtoNev { get; set; }
        public Valto(int valtoID, string valtoNev)
        {
            ValtoID = valtoID;
            ValtoNev = valtoNev;
        }

        public override string ToString()
        {
            return $"{ValtoNev}";
        }
    }
}
