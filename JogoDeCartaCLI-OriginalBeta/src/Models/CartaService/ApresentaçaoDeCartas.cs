using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartaCLI_OriginalBeta.src.Models.CartaService
{
    internal class ApresentacaoDeCartas
    {
        public List<Carta> ListaDeCartas { get; set; }
        public Array ArrayCartas;
        public Carta Carta;  

        public ApresentacaoDeCartas(Array x) 
        {
            ArrayCartas = x;
        }
        public ApresentacaoDeCartas(List<Carta> x) 
        {
            ListaDeCartas = x;
        }
        public ApresentacaoDeCartas(Carta x) 
        {
            Carta = x;
        }
        
        public ApresentacaoDeCartas()
        {
        }

        public void MostrarCarta(Carta carta)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"TITULO: {carta.Titulo}");
            Console.WriteLine($"DESCRIÇÃO: {carta.Descricao}");
            Console.WriteLine($"Tipo de Dano: {carta.TipoDeDano.ToString()}");
            Console.WriteLine($"Dano: {carta.Dano}");
            Console.ResetColor();
        }
        public void PrintarListaDeCartas()
        {
            int c = 1;
            foreach (Carta item in ListaDeCartas )
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{c}:\nTITULO:{item.Titulo}\nDESCRIÇÂO:{item.Descricao}\nDANO:{item.Dano}\nTipo De Carta:{item.TipoDeDano.ToString()}\n");
                c++;
            }
        }
        public void PrintarArrayDeCartas()
        {
            int c = 1;
            foreach (Carta item in ArrayCartas )
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{c}:\nTITULO:{item.Titulo}\nDESCRIÇÂO:{item.Descricao}\nDANO:{item.Dano}\nTipo De Carta:{item.TipoDeDano.ToString()}\n");
                c++;
            }
        }
        public override string ToString()
        {
            return $"Nome:{Carta.Titulo}\nDescrição:{Carta.Descricao}\nTipo de dano:{Carta.TipoDeDano}\nDano";
        }
    }
}
