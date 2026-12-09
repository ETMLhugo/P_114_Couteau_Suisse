namespace P_114_Couteau_Suisse
{
    class steganographie
    {
        public static void ConvertSteganographie()
        {
            Console.Clear();
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (extraire un message caché");
            Console.Write("Votre choix : ");
            int choix;
            bool estValide;
            do
            {
                //Vérifie que l'utilisateur a bien entré un nombre
                //Vérifie que l'utilisateur a bien entré un nombre
                estValide = int.TryParse(Console.ReadLine(), out choix);
                if (estValide)
                {
                    switch (choix)
                    {

                        //Option 1 : décimal vers binaire
                        case 1:
                            encoder();
                            estValide = false;
                            break;
                        //Option 2 : binaire vers décimal
                        case 2:
                            decoder();
                            estValide = false;
                            break;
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

        }


        static void encoder()
        {
            string texteporteur;
            string textecacher;
            string motcacher = "";
            bool valide = true;
            Console.WriteLine("Texte porteur (ce que l'on verra) :");


            do
            {
                texteporteur = Console.ReadLine();
                if (texteporteur == "")
                {

                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur cela ne peut pas etre vide."); Console.ResetColor();
                    valide = false;
                }
                else valide = true;

            }
            while (valide == false);


            Console.WriteLine("Message secret à cacher (A-Z et espace) :");

            do
            {
                valide = true;
                textecacher = Console.ReadLine();
                textecacher = textecacher.ToUpper();
                if (textecacher == "")
                {

                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur cela ne peut pas etre vide."); Console.ResetColor();
                    valide = false;
                }
                else
                {

                    foreach (char c in textecacher)
                    {
                        if (((c < 'A') || (c > 'Z')) && (c != ' '))
                        {
                            valide = false;
                        }

                    }

                    if (!valide)
                    {

                        Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("ERREUR."); Console.ResetColor();
                        return;
                    }


                    foreach (char caracter in textecacher)
                    {
                        string phraseSecret = "";
                        string lettre = caracter.ToString();
                        string morselettre;
                        morselettre = Morse.ConvertToMorse(lettre);

                        foreach (char morse in morselettre)
                        {
                            switch (morse)
                            {
                                case '.': phraseSecret += "\u200B"; break;
                                case '-': phraseSecret += "\u200C"; break;
                                case '/': phraseSecret += "\u2060"; break;
                            }

                        }

                        motcacher += phraseSecret + "\u200D";

                    }
                }
            }
            while (valide == false);

            if (texteporteur.Length < motcacher.Length)
            {

                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Le texte porteur est trop court pour cacher ce message."); Console.ResetColor();

            }
            else
            {
                string resulta = "";
                for (int i = 0; i < texteporteur.Length; i++)
                {
                    resulta += texteporteur[i];

                    if (i < motcacher.Length)
                    {
                        resulta += motcacher[i];
                    }


                }

                File.WriteAllText("stegano.txt", resulta);
                Console.WriteLine("Le texte avec stéganographie a été sauvegardé dans le fichier stegano.txt");




            }

        }

        static void decoder()
        {

        }

    }
}
