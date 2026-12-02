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
            string phraseSecret;
            Console.WriteLine("Texte porteur (ce que l'on verra) :");
            texteporteur = Console.ReadLine();
            Console.WriteLine("Message secret à cacher (A-Z et espace) :");
            textecacher = Console.ReadLine();
            textecacher = Morse.bibliotequemorse(textecacher);


            foreach (char caracter in textecacher)
            {
                switch (caracter)
                {
                    case '.': phraseSecret += "\u200B "; break;
                    case '-': phraseSecret += "\u200C "; break;

                }


            }

        }




        static void decoder()
        {

        }
















    }
}
