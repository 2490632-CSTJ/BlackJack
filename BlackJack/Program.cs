using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace BlackJack
{
    internal class Program
    {
        // Constantes
        const int VALEUR_ROI = 13;

        // Menu principal
        const string OPTION_JOUER_BLACKJACK = "1";
        const string OPTION_CHOISIR_NOMBRE_PAQUETS = "2";
        const string OPTION_MODIFIER_ARGENT = "3";
        const string OPTION_QUITTER = "q";

        // Choix Blackjack
        const string OPTION_TIRER_CARTES = "1";
        const string OPTION_DOUBLER_MISE = "2";
        const string OPTION_DIVISER_MISE = "3";
        const string OPTION_CHOISIR_MISE = "4";
        const string OPTION_MENU_PRINCIPAL = "m";

        static void Main(string[] args)
        {
            // Variables utilisées tout le long du programe, qui reste après le loop
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Permet d'afficher les logos (trèfles, carreau, etc...)
            string choixMenu = "";
            double argentTotal = 100;
            int nombrePaquets = 6;
            List<string> cartesAffichables = new List<string>();
            List<int> cartesMath = new List<int>();

            do
            {
                AfficherMenuPrincipal(argentTotal,nombrePaquets, out choixMenu);
                switch (choixMenu)
                {
                    case OPTION_JOUER_BLACKJACK:
                        AjouterCartesPaquets(nombrePaquets, out cartesAffichables, out cartesMath);
                        JouerBlackJack(argentTotal, cartesMath, cartesAffichables);
                        break;
                    case OPTION_CHOISIR_NOMBRE_PAQUETS:
                        nombrePaquets = ModifierNombrePaquets();
                        break;
                    case OPTION_MODIFIER_ARGENT:
                        argentTotal = ModifierArgent();
                        break;
                }
            } while (choixMenu != "q");

            Console.WriteLine("\nAppuyez sur entrée pour terminer le programme.");
            Console.ReadLine();
        }

        static void AfficherMenuPrincipal(double Banque,int nombrePaquets, out string choix)
        {
            Console.Clear();
            Console.WriteLine("************************************");
            Console.WriteLine("*              Casino              *");
            Console.WriteLine("************************************\n");
            Console.WriteLine($"Argent total: {Banque:0.00} $");
            Console.WriteLine($"Nombre de paquets de cartes: {nombrePaquets}\n");
            Console.WriteLine("1) Jouer au BlackJack\n");
            Console.WriteLine("2) Choisir le nombre de paquets");
            Console.WriteLine("3) Modifier son argent total\n");
            Console.WriteLine("q) Quitter le jeu\n");

            bool choixEstValide = false;
            do
            {
                Console.Write("Entrez votre choix: ");
                choix = Console.ReadLine();
                switch (choix)
                {
                    case OPTION_JOUER_BLACKJACK:
                    case OPTION_CHOISIR_NOMBRE_PAQUETS:
                    case OPTION_MODIFIER_ARGENT:
                    case OPTION_QUITTER:
                        choixEstValide = true;
                        break;
                    default:
                        Console.WriteLine("Erreur: choix invalide.");
                        break;
                }
            } while (!choixEstValide);



        }

        // Modifier l'argent total
        static double ModifierArgent()
        {
            double argent;
            bool argentEstValide;
            Console.Clear();
            do
            {
                Console.Write("Entrez la quantité d'argent voulu: ");
                argentEstValide = double.TryParse(Console.ReadLine(), out argent);
                if (!argentEstValide || argent < 0)
                    Console.WriteLine("Erreur: doit être un nombre supérieur à 0.");
            } while (!argentEstValide || argent < 0);
            argent = Math.Round(argent, 2);
            return argent;

        }

        // Modifier le nombre de paquets
        static int ModifierNombrePaquets()
        {
            int nombrePaquets = 0;
            bool nombrePaquetsEstValide;
            Console.Clear();
            do
            {
                Console.Write("Entrez le nombre de paquets voulu (défault: 6): ");
                nombrePaquetsEstValide = int.TryParse(Console.ReadLine(), out nombrePaquets);
                if (!nombrePaquetsEstValide || nombrePaquets < 0)
                    Console.WriteLine("Erreur: doit être un nombre supérieur à 0.");
            } while (!nombrePaquetsEstValide || nombrePaquets < 0);
            return nombrePaquets;
        }

        // Ajouter les cartes aux paquets
        static void AjouterCartesPaquets(int nombrePaquets, out List<string> cartesAffichable, out List<int> cartesNombres)
        {
            cartesAffichable = new List<string>();
            cartesNombres = new List<int>();

            for (int i = 0; i < nombrePaquets; i++)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int nombre = 1; nombre <= VALEUR_ROI; nombre++)
                    {
                        int nombreMath;
                        if (nombre > 10)
                            nombreMath = 10;
                        else
                            nombreMath = nombre;
                        cartesNombres.Add(nombreMath);
                        switch (k)
                        {
                            case 0:
                                cartesAffichable.Add($"{nombre}♣");
                                break;
                            case 1:
                                cartesAffichable.Add($"{nombre}♠");
                                break;
                            case 2:
                                cartesAffichable.Add($"{nombre}♥");
                                break;
                            case 3:
                                cartesAffichable.Add($"{nombre}♦");
                                break;
                        }
                    }
                }
            }
        }

        static private void JouerBlackJack(double argent, List<int> CartesNombre, List<string> cartesAffichable)
        {
            // Initialiser les variables utilisés
            double mise = 0;
            string choix = "";
            bool jeuEnCours = false;

            do
            {
                Console.Clear();
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("|      ♣ ♠    BlackJack    ♥ ♦      |");
                Console.WriteLine("-------------------------------------\n");

                Console.WriteLine("--- Main du Dealer ---\n");
                Console.WriteLine($"  \n");
                Console.WriteLine($"Total: ");
                Console.WriteLine();

                Console.WriteLine("--- Votre main ---\n");
                Console.WriteLine($"  \n");
                Console.WriteLine($"Total: ");
                Console.WriteLine();

                Console.WriteLine("---\n");
                Console.WriteLine($"Votre argent: {argent:0.00}$");
                Console.WriteLine($"Mise: {mise:0.00}$\n");
                Console.WriteLine("1) Tirer des cartes");
                Console.WriteLine("2) Doubler la mise");
                Console.WriteLine("3) Diviser la mise par 2");
                Console.WriteLine("4) Choisir la mise\n");
                Console.WriteLine("m) Menu principal\n");

                if (!jeuEnCours)
                {
                    bool choixEstValide = false;
                    do
                    {
                        Console.Write("Entrez votre choix: ");
                        choix = Console.ReadLine();
                        switch (choix)
                        {
                            case OPTION_TIRER_CARTES:
                            case OPTION_DOUBLER_MISE:
                            case OPTION_DIVISER_MISE:
                            case OPTION_CHOISIR_MISE:
                            case OPTION_MENU_PRINCIPAL:
                                choixEstValide = true;
                                break;
                            default:
                                Console.WriteLine("Erreur: choix invalide.");
                                break;
                        }
                    } while (!choixEstValide);
                }
                



            } while (choix != OPTION_MENU_PRINCIPAL);

        }

        // Fin du scope Program
    }
}
