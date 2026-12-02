namespace P_114_Couteau_Suisse
{
    /// <summary>
    /// Menu du Couteau Suisse et convertisseur de texte en code Morse
    /// </summary>
    class Morse
    {
        /// <summary>
        /// Affiche le menu principal du Couteau Suisse dans la console
        /// </summary>
        public void Showmenu()
        {

            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Convertisseur de texte en code Morse");
            Console.WriteLine("2. Convertisseur des nombres entre différentes bases");
            Console.WriteLine("0. Quitter");
            Console.Write("Votre choix : ");
        }

        /// <summary>
        /// Lit le choix de l'utilisateur dans le menu et lance l'option choisie
        /// </summary>
        /// <returns>true si l'utilisateur veut quitter le programme, sinon false</returns>
        public bool ChoixMenu()
        {

            int choix;
            bool estValide;
            do
            {
                //Vérifie que l'utilisateur a bien entré un nombre
                estValide = int.TryParse(Console.ReadLine(), out choix);
                if (estValide)
                {
                    switch (choix)
                    {
                        //Option 1 : lance le convertisseur Morse
                        case 1:
                            ConvertToMorse();
                            estValide = false;
                            break;
                        //Option 2 : lance le convertisseur de bases
                        case 2:
                            Bases.ConvertBases();
                            estValide = false;
                            break;
                        //Option 0 : quitte le programme
                        case 0:
                            estValide = false;
                            return true;
                        //Nombre qui ne correspond à aucune option : on redemande
                        default:
                            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Choix invalide."); Console.ResetColor();
                            Console.Write("Votre choix : ");
                            estValide = true;
                            break;
                    }


                }
                //Ce n'est pas un nombre
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Choix invalide."); Console.ResetColor();
                    Console.Write("Votre choix : ");
                }
            } while (estValide);
            return false;
        }

        /// <summary>
        /// Demande un texte à l'utilisateur, le convertit en code Morse et affiche le résultat
        /// </summary>
        static void ConvertToMorse()
        {
            Console.Clear();
            string texteMorse;
            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.WriteLine("Entrez un mot ou une phrase (sans accents, lettres A-Z) :\r");
            texteMorse = Console.ReadLine();

            //Met tout le texte en majuscules pour accepter aussi les minuscules
            texteMorse = texteMorse.ToUpper();
            Console.WriteLine("Résultat en Morse : \r");
            string phraseMorse = " ";
            phraseMorse = bibliotequemorse(texteMorse);

            //Parcourt le texte caractère par caractère et ajoute son code Morse au résultat


            //Affiche le texte converti en Morse
            Console.WriteLine(phraseMorse);



        }


        public static string bibliotequemorse(string texte)
        {
            string phraseMorse = " ";
            foreach (char caracter in texte)
            {
                switch (caracter)
                {
                    //Lettres de A à Z
                    case 'A': phraseMorse += ".- "; break;
                    case 'B': phraseMorse += "-... "; break;
                    case 'C': phraseMorse += "-.-. "; break;
                    case 'D': phraseMorse += "-.. "; break;
                    case 'E': phraseMorse += ". "; break;
                    case 'F': phraseMorse += "..-. "; break;
                    case 'G': phraseMorse += "--. "; break;
                    case 'H': phraseMorse += ".... "; break;
                    case 'I': phraseMorse += ".. "; break;
                    case 'J': phraseMorse += ".--- "; break;
                    case 'K': phraseMorse += "-.- "; break;
                    case 'L': phraseMorse += ".-.. "; break;
                    case 'M': phraseMorse += "-- "; break;
                    case 'N': phraseMorse += "-. "; break;
                    case 'O': phraseMorse += "--- "; break;
                    case 'P': phraseMorse += ".--. "; break;
                    case 'Q': phraseMorse += "--.- "; break;
                    case 'R': phraseMorse += ".-. "; break;
                    case 'S': phraseMorse += "... "; break;
                    case 'T': phraseMorse += "- "; break;
                    case 'U': phraseMorse += "..- "; break;
                    case 'V': phraseMorse += "...- "; break;
                    case 'W': phraseMorse += ".-- "; break;
                    case 'X': phraseMorse += "-..- "; break;
                    case 'Y': phraseMorse += "-.-- "; break;
                    case 'Z': phraseMorse += "--.. "; break;
                    //Chiffres de 0 à 9
                    case '0': phraseMorse += "----- "; break;
                    case '1': phraseMorse += ".---- "; break;
                    case '2': phraseMorse += "..--- "; break;
                    case '3': phraseMorse += "...-- "; break;
                    case '4': phraseMorse += "....- "; break;
                    case '5': phraseMorse += "..... "; break;
                    case '6': phraseMorse += "-.... "; break;
                    case '7': phraseMorse += "--... "; break;
                    case '8': phraseMorse += "---.. "; break;
                    case '9': phraseMorse += "----. "; break;
                    //L'espace entre deux mots est représenté par /
                    case ' ': phraseMorse += " / "; break;
                    //Caractère non pris en charge (accent, ponctuation...) : affiche une erreur en rouge
                    default: Console.ForegroundColor = ConsoleColor.Red; Console.Write("Erreur : caractère non pris en charge "); Console.ResetColor(); break;
                }
            }
            return phraseMorse;
        }








    }
}
