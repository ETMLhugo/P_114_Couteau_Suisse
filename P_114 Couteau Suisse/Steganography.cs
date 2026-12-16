namespace P_114_Couteau_Suisse
{

    // ETML - 2026 - P_114
    // Créateur Hugo Chevrette - CID2A
    // Couteau Suisse
    // ///////////////////////////////////////////////////



    /// <summary>
    /// Cache un message secret en Morse dans un texte porteur avec des caractères invisibles, et le retrouve
    /// </summary>
    class Steganography
    {
        //Caractères invisibles utilisés pour cacher le Morse dans le texte porteur
        const char MORSE_DOT = '\u200B';
        const char MORSE_DASH = '\u200C';
        const char LETTER_SEPARATOR = '\u200D';
        const char WORD_SEPARATOR = '\u2060';

        // Chemin complet vers le fichier stegano.txt dans le dossier Documents de l'utilisateur
        static readonly string OUTPUT_FILE = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "stegano.txt"
        );


        /// <summary>
        /// Affiche le menu de la stéganographie et lance l'option choisie
        /// </summary>
        public static void ShowSteganographyMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");
            Console.Write("Votre choix : ");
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

                        //Option 1 : cache un message dans un texte
                        case 1:
                            Encode();
                            isValid = false;
                            break;
                        //Option 2 : retrouve un message caché
                        case 2:
                            Decode();
                            isValid = false;
                            break;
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

        }


        /// <summary>
        /// Demande un texte porteur et un message secret, cache le message dans le texte et sauvegarde le résultat dans un fichier
        /// </summary>
        static void Encode()
        {
            string coverText;
            string secret;
            string hiddenMarkers = "";
            bool isValid = true;
            //Demande le texte porteur jusqu'à ce qu'il ne soit pas vide
            Console.WriteLine("Texte porteur (ce que l'on verra) :");


            do
            {
                coverText = Console.ReadLine();
                if (coverText == "")
                {

                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : le texte ne peut pas être vide."); Console.ResetColor();
                    isValid = false;
                }
                else isValid = true;

            }
            while (isValid == false);


            //Demande le message secret jusqu'à ce qu'il soit valide
            Console.WriteLine("Message secret à cacher (A-Z et espace) :");

            do
            {
                isValid = true;
                secret = Console.ReadLine();
                //Met le message en majuscules pour accepter aussi les minuscules
                secret = secret.ToUpper();
                if (secret == "")
                {

                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : le texte ne peut pas être vide."); Console.ResetColor();
                    isValid = false;
                }
                else
                {

                    //Vérifie que le message ne contient que des lettres A-Z et des espaces
                    foreach (char c in secret)
                    {
                        if (((c < 'A') || (c > 'Z')) && (c != ' '))
                        {
                            isValid = false;
                        }

                    }

                    if (!isValid)
                    {

                        Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : le message ne doit contenir que des lettres A-Z et des espaces."); Console.ResetColor();
                        return;
                    }


                    //Convertit chaque lettre en Morse, puis chaque point/tiret en caractère invisible
                    foreach (char character in secret)
                    {
                        string letterMarkers = "";
                        string letter = character.ToString();
                        string letterMorse;
                        letterMorse = Morse.ConvertToMorse(letter);

                        foreach (char symbol in letterMorse)
                        {
                            switch (symbol)
                            {
                                case '.': letterMarkers += MORSE_DOT; break;
                                case '-': letterMarkers += MORSE_DASH; break;
                                case '/': letterMarkers += WORD_SEPARATOR; break;
                            }

                        }

                        hiddenMarkers += letterMarkers + LETTER_SEPARATOR;

                    }
                }
            }
            while (isValid == false);


            // Ajoute tous les caractères invisibles dans le texte porteur
            string result = "";
            int markerIndex = 0;

            for (int i = 0; i < coverText.Length; i++)
            {
                // Ajoute le caractère visible
                result += coverText[i];

                // Calcule le nombre de caractères invisibles à ajouter
                int markersToInsert = ((i + 1) * hiddenMarkers.Length / coverText.Length)
                                    - (i * hiddenMarkers.Length / coverText.Length);

                // Ajoute les caractères invisibles correspondants
                for (int j = 0; j < markersToInsert; j++)
                {
                    result += hiddenMarkers[markerIndex];
                    markerIndex++;
                }
            }

            // Sauvegarde le texte avec le message caché
            File.WriteAllText(OUTPUT_FILE, result);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nLe texte avec stéganographie a été sauvegardé dans le fichier " + OUTPUT_FILE);
            Console.ResetColor();


        }

        /// <summary>
        /// Lit le fichier, retrouve les caractères invisibles et affiche le message caché
        /// </summary>
        static void Decode()
        {
            if (!File.Exists(OUTPUT_FILE))
            {

                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : le fichier " + OUTPUT_FILE + " est introuvable."); Console.ResetColor();
                return;

            }
            else
            {
                //Lit le texte qui contient le message caché
                string fileContent;
                fileContent = File.ReadAllText(OUTPUT_FILE);

                string letterMorse = "";
                string message = "";
                //Garde uniquement les caractères invisibles et reconstruit le message lettre par lettre
                foreach (char c in fileContent)
                {
                    switch (c)
                    {
                        case MORSE_DOT: letterMorse += "."; break;
                        case MORSE_DASH: letterMorse += "-"; break;
                        case LETTER_SEPARATOR: message += ConvertFromMorse(letterMorse); letterMorse = ""; break;
                        case WORD_SEPARATOR: message += " "; break;

                    }
                }

                //Aucun caractère invisible trouvé : le texte ne cache rien
                if (message.Length <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nCe texte ne contient aucun message caché."); Console.ResetColor();
                }
                else
                {


                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nVoici le message caché : " + message); Console.ResetColor();


                }


            }


        }

        /// <summary>
        /// Convertit le code Morse d'une lettre en lettre
        /// </summary>
        /// <param name="morseCode">Code Morse d'une seule lettre (ex. ".-")</param>
        /// <returns>La lettre correspondante, ou "" si le code est vide ou inconnu</returns>
        static string ConvertFromMorse(string morseCode)
        {
            //Table de correspondance Morse > lettre (inverse de ConvertToMorse)
            switch (morseCode)
            {
                case ".-": return "A";
                case "-...": return "B";
                case "-.-.": return "C";
                case "-..": return "D";
                case ".": return "E";
                case "..-.": return "F";
                case "--.": return "G";
                case "....": return "H";
                case "..": return "I";
                case ".---": return "J";
                case "-.-": return "K";
                case ".-..": return "L";
                case "--": return "M";
                case "-.": return "N";
                case "---": return "O";
                case ".--.": return "P";
                case "--.-": return "Q";
                case ".-.": return "R";
                case "...": return "S";
                case "-": return "T";
                case "..-": return "U";
                case "...-": return "V";
                case ".--": return "W";
                case "-..-": return "X";
                case "-.--": return "Y";
                case "--..": return "Z";
                default: return "";
            }


        }


    }
}
