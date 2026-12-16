namespace P_114_Couteau_Suisse
{

    // ETML - 2026 - P_114
    // Créateur Hugo Chevrette - CID2A
    // Couteau Suisse
    // ///////////////////////////////////////////////////




    /// <summary>
    /// Menu du Couteau Suisse et convertisseur de texte en code Morse
    /// </summary>
    class Morse
    {
        /// <summary>
        /// Affiche le menu principal du Couteau Suisse dans la console
        /// </summary>
        public void ShowMenu()
        {

            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Convertisseur de texte en code Morse");
            Console.WriteLine("2. Convertisseur des nombres entre différentes bases");
            Console.WriteLine("3. Stéganographie");
            Console.WriteLine("0. Quitter");
            Console.Write("Votre choix : ");
        }

        /// <summary>
        /// Lit le choix de l'utilisateur dans le menu et lance l'option choisie
        /// </summary>
        /// <returns>true si l'utilisateur veut quitter le programme, sinon false</returns>
        public bool ReadMenuChoice()
        {

            int choice;
            bool isValid;
            do
            {
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out choice);
                if (isValid)
                {
                    switch (choice)
                    {
                        //Option 1 : lance le convertisseur Morse
                        case 1:
                            ShowMorseConverter();
                            isValid = false;
                            break;
                        //Option 2 : lance le convertisseur de bases
                        case 2:
                            Bases.ConvertBases();
                            isValid = false;
                            break;
                        //Option 3 : lance la stéganographie
                        case 3:
                            Steganography.ShowSteganographyMenu();
                            isValid = false;
                            break;
                        //Option 0 : quitte le programme
                        case 0:
                            isValid = false;
                            return true;
                        //Nombre qui ne correspond à aucune option : on redemande
                        default:
                            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Choix invalide."); Console.ResetColor();
                            Console.Write("Votre choix : ");
                            isValid = true;
                            break;
                    }


                }
                //Ce n'est pas un nombre
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Choix invalide."); Console.ResetColor();
                    Console.Write("Votre choix : ");
                }
            } while (isValid);
            return false;
        }

        /// <summary>
        /// Demande un texte à l'utilisateur, le convertit en code Morse et affiche le résultat
        /// </summary>
        static void ShowMorseConverter()
        {
            Console.Clear();
            string text;
            Console.WriteLine("=== Convertisseur de texte en code Morse ===");
            Console.WriteLine("Entrez un mot ou une phrase (sans accents, lettres A-Z) :\r");
            text = Console.ReadLine();

            //Met tout le texte en majuscules pour accepter aussi les minuscules
            text = text.ToUpper();
            Console.WriteLine("\nRésultat en Morse : \r");
            string morseText = " ";
            morseText = ConvertToMorse(text);


            //Affiche le texte converti en Morse
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(morseText); Console.ResetColor();


        }


        /// <summary>
        /// Convertit un texte en code Morse
        /// </summary>
        /// <param name="text">Texte à convertir (en majuscules)</param>
        /// <returns>Le texte converti en Morse</returns>
        public static string ConvertToMorse(string text)
        {
            string morseText = " ";
            //Parcourt le texte caractère par caractère et ajoute son code Morse au résultat
            foreach (char character in text)
            {
                switch (character)
                {
                    //Lettres de A à Z
                    case 'A': morseText += ".- "; break;
                    case 'B': morseText += "-... "; break;
                    case 'C': morseText += "-.-. "; break;
                    case 'D': morseText += "-.. "; break;
                    case 'E': morseText += ". "; break;
                    case 'F': morseText += "..-. "; break;
                    case 'G': morseText += "--. "; break;
                    case 'H': morseText += ".... "; break;
                    case 'I': morseText += ".. "; break;
                    case 'J': morseText += ".--- "; break;
                    case 'K': morseText += "-.- "; break;
                    case 'L': morseText += ".-.. "; break;
                    case 'M': morseText += "-- "; break;
                    case 'N': morseText += "-. "; break;
                    case 'O': morseText += "--- "; break;
                    case 'P': morseText += ".--. "; break;
                    case 'Q': morseText += "--.- "; break;
                    case 'R': morseText += ".-. "; break;
                    case 'S': morseText += "... "; break;
                    case 'T': morseText += "- "; break;
                    case 'U': morseText += "..- "; break;
                    case 'V': morseText += "...- "; break;
                    case 'W': morseText += ".-- "; break;
                    case 'X': morseText += "-..- "; break;
                    case 'Y': morseText += "-.-- "; break;
                    case 'Z': morseText += "--.. "; break;
                    //Chiffres de 0 à 9
                    case '0': morseText += "----- "; break;
                    case '1': morseText += ".---- "; break;
                    case '2': morseText += "..--- "; break;
                    case '3': morseText += "...-- "; break;
                    case '4': morseText += "....- "; break;
                    case '5': morseText += "..... "; break;
                    case '6': morseText += "-.... "; break;
                    case '7': morseText += "--... "; break;
                    case '8': morseText += "---.. "; break;
                    case '9': morseText += "----. "; break;
                    //L'espace entre deux mots est représenté par /
                    case ' ': morseText += " / "; break;
                    //Caractère non pris en charge (accent, ponctuation...) : affiche une erreur en rouge
                    default: Console.ForegroundColor = ConsoleColor.Red; Console.Write("\nErreur : caractère non pris en charge "); Console.ResetColor(); break;
                }
            }
            return morseText;
        }


    }
}
