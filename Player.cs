using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiocoDirigibile
{
    internal class Player
    {
        public int posizione { get; set; }
        public Player()
        {
            posizione = 0;
        }

        public void Spostamento(int tappe)
        {
            posizione += tappe;
            if(posizione < 0)
                posizione = 0;
        }


        public bool ControlloWin()
        {
            if(posizione == 20)
                return true;
            return false;
        }

        public void CheckFinale()
        {
            if(posizione > 20)
                Spostamento(-(posizione - 20));
        }

    }
}
