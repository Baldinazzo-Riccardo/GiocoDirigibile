using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Sole → avanza di 1 tappa

//Vento → avanza di 2 tappe

//Tempesta → torna indietro di 3 tappe

//Ghiaccio → il giocatore salta il turno successivo

//Fulmine → nessun effetto

namespace GiocoDirigibile
{
    public class MessaggioEventArgs : EventArgs
    {
        public string mes { get; set; }
        public MessaggioEventArgs(string m)
        {
            mes = m;
        }
    }
    internal class Gestore
    {
        Player player1 = new Player();
        Player player2 = new Player();

        bool isPlayer1Turn = true;
        bool turnoFermo1 = false;
        bool turnoFermo2 = false;
        bool On = true;

        public event EventHandler<MessaggioEventArgs>? Messaggio;
        Random random = new Random(Environment.TickCount);

        public Gestore()
        {
            
        }

        public void InizioGame()
        {
            int move;
            while (On)
            {
                if (isPlayer1Turn)
                {
                    if (turnoFermo1)
                    {
                        Messaggio?.Invoke(this, new MessaggioEventArgs("Giocatore 1 salta il turno"));
                        Messaggio?.Invoke(this, new MessaggioEventArgs($"------------------------------------------------------"));

                        turnoFermo1 = false;
                        isPlayer1Turn = false;
                        continue;
                    }
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Turno del Giocatore 1"));
                    move = TiroDadi();
                    player1.Spostamento(move);
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"Spostamento del giocatore 1 di {move}"));
                    player1.Spostamento(GetEffettoCarta(PescaCarta()));

                    if (player1.ControlloWin())
                    {
                        Messaggio?.Invoke(this, new MessaggioEventArgs("Giocatore 1 ha vinto!"));
                        On = false;
                        return;
                    }
                    isPlayer1Turn = false;
                    player1.CheckFinale();
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"Giocatore 1 si trova su posizione {player1.posizione}"));
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"------------------------------------------------------"));
                }
                else
                {
                    if(turnoFermo2)
                    {
                        Messaggio?.Invoke(this, new MessaggioEventArgs("Giocatore 2 salta il turno"));
                        Messaggio?.Invoke(this, new MessaggioEventArgs($"------------------------------------------------------"));

                        turnoFermo2 = false;
                        isPlayer1Turn = true;
                        continue;
                    }
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Turno del Giocatore 2"));
                    move = TiroDadi();
                    player2.Spostamento(move);
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"Spostamento del giocatore 2 di {move}"));
                    player2.Spostamento(GetEffettoCarta(PescaCarta()));

                    if (player2.ControlloWin())
                    {
                        Messaggio?.Invoke(this, new MessaggioEventArgs("Giocatore 2 ha vinto!"));
                        On = false;
                        return;
                    }
                    isPlayer1Turn = true;
                    player2.CheckFinale();
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"Giocatore 2 si trova su posizione {player2.posizione}"));
                    Messaggio?.Invoke(this, new MessaggioEventArgs($"------------------------------------------------------"));
                }
            }
        }

        private int TiroDadi()
        {
            return random.Next(1, 7);
        }

        private char PescaCarta()
        {
            int carta = random.Next(1, 6);
            switch (carta)
            {
                case 1:
                    return 'S'; // Sole
                case 2:
                    return 'V'; // Vento
                case 3:
                    return 'T'; // Tempesta
                case 4:
                    return 'G'; // Ghiaccio
                case 5:
                    return 'F'; // Fulmine
                default:
                    return ' ';
            }
        }

        private int GetEffettoCarta(char carta)
        {
            switch (carta)
            {
                case 'S':
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Sole: Avanza di 1 tappa"));
                    return 1;
                case 'V':
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Vento: Avanza di 2 tappe"));
                    return 2;
                case 'T':
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Tempesta: Torna indietro di 3 tappe"));
                    return -3;
                case 'G':
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Ghiaccio: Salta il turno successivo"));
                    if(isPlayer1Turn)
                        turnoFermo1 = true;
                    else
                        turnoFermo2 = true;
                    return 0;
                case 'F':
                    Messaggio?.Invoke(this, new MessaggioEventArgs("Fulmine: Nessun effetto"));
                    return 0;
                default:
                    return 0;
            }
        }


    }
}
