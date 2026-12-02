namespace P_114_Couteau_Suisse
{
    /// <summary>
    /// Convertisseur des nombres entre différentes bases (décimal, binaire, octal)
    /// </summary>
    class Bases
    {
        /// <summary>
        /// Affiche le menu du convertisseur de bases et lance la conversion choisie
        /// </summary>
        public static void ConvertBases()
        {
            Console.Clear();
            Console.WriteLine("=== Convertisseur de bases ===");
            Console.WriteLine("1. Décimal > Binaire"); // fait
            Console.WriteLine("2. Binaire > Décimal"); // fait
            Console.WriteLine("3. Binaire > Octal");
            Console.WriteLine("4. Octal > Binaire");
            Console.WriteLine("5. Décimal > Octal");
            Console.WriteLine("6. Octal > Décimal");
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
                            ConvertDeciToBin();
                            estValide = false;
                            break;
                        //Option 2 : binaire vers décimal
                        case 2:
                            ConvertBinToDeci();
                            estValide = false;
                            break;
                        //Option 3 : binaire vers octal
                        case 3:
                            ConvertBinToOct();
                            estValide = false;
                            break;
                        //Option 4 : octal vers binaire
                        case 4:
                            ConvertOctToBin();
                            estValide = false;
                            break;
                        //Option 5 : décimal vers octal
                        case 5:
                            ConvertDeciToOct();
                            estValide = false;
                            break;
                        //Option 6 : octal vers décimal
                        case 6:
                            ConvertOctToDeci();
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

        /// <summary>
        /// Demande un nombre décimal à l'utilisateur, le convertit en binaire et affiche le résultat
        /// </summary>
        static void ConvertDeciToBin()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre décimal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                string binaire = "";
                if (ok)
                {
                    //0 donne directement 0 en binaire
                    if (number == 0)
                    {
                        binaire = "0";
                    }

                    //Divise par 2 jusqu'à arriver à 0 et ajoute chaque reste devant le résultat
                    while (number > 0)
                    {
                        int reste = number % 2;
                        binaire = reste + binaire;
                        number = number / 2;

                    }
                    //Affiche le nombre converti en binaire
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + binaire); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
                //Ce n'est pas un nombre : affiche une erreur en rouge
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Décimal"); Console.ResetColor();


                }
            } while (ok);
        }

        /// <summary>
        /// Demande un nombre binaire à l'utilisateur, le convertit en décimal et affiche le résultat
        /// </summary>
        static void ConvertBinToDeci()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre Binaire : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                int resultat = 0;
                int puissance = 1;
                int chiffre;
                //Copie du nombre pour le vérifier sans modifier l'original
                int test = number;

                //Vérifie chiffre par chiffre qu'il n'y a que des 0 et des 1
                while (test > 0)
                {
                    if (test % 10 > 1)
                    {
                        ok = false;
                    }
                    test = test / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!ok)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Binaire"); Console.ResetColor();
                }
                else
                {
                    //Multiplie chaque chiffre par sa puissance de 2 (1, 2, 4, 8...) en partant de la droite et additionne le tout
                    while (number > 0)
                    {
                        chiffre = number % 10;
                        resultat = resultat + chiffre * puissance;
                        puissance = puissance * 2;
                        number = number / 10;
                    }
                    //Affiche le nombre converti en décimal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + resultat); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
            } while (ok);
        }

        /// <summary>
        /// Demande un nombre binaire à l'utilisateur, le convertit en octal et affiche le résultat
        /// </summary>
        static void ConvertBinToOct()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre Binaire : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                int resultat = 0;
                int puissance = 1;
                int chiffre;
                //Copie du nombre pour le vérifier sans modifier l'original
                int test = number;
                int decimalTemp = 0;

                //Vérifie chiffre par chiffre qu'il n'y a que des 0 et des 1
                while (test > 0)
                {
                    if (test % 10 > 1)
                    {
                        ok = false;
                    }
                    test = test / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!ok)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Binaire"); Console.ResetColor();
                }
                else
                {
                    //Étape 1 : convertit le binaire en décimal (stocké dans decimalTemp)
                    while (number > 0)
                    {
                        chiffre = number % 10;
                        decimalTemp = decimalTemp + chiffre * puissance;
                        puissance = puissance * 2;
                        number = number / 10;
                    }

                    //Étape 2 : convertit le décimal en octal en divisant par 8, chaque reste est placé à sa position grâce aux puissances de 10
                    puissance = 1;
                    while (decimalTemp > 0)
                    {
                        chiffre = decimalTemp % 8;
                        resultat = resultat + chiffre * puissance;
                        puissance = puissance * 10;
                        decimalTemp = decimalTemp / 8;
                    }
                    //Affiche le nombre converti en octal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + resultat); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
            } while (ok);
        }

        /// <summary>
        /// Demande un nombre octal à l'utilisateur, le convertit en binaire et affiche le résultat
        /// </summary>
        static void ConvertOctToBin()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre Octal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                int resultat = 0;
                int puissance = 1;
                int chiffre;
                //Copie du nombre pour le vérifier sans modifier l'original
                int test = number;
                int decimalTemp = 0;

                //Vérifie chiffre par chiffre qu'il n'y a que des chiffres de 0 à 7
                while (test > 0)
                {
                    if (test % 10 > 7)
                    {
                        ok = false;
                    }
                    test = test / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!ok)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Octal"); Console.ResetColor();
                }
                else
                {
                    //Étape 1 : convertit l'octal en décimal (stocké dans decimalTemp)
                    while (number > 0)
                    {
                        chiffre = number % 10;
                        decimalTemp = decimalTemp + chiffre * puissance;
                        puissance = puissance * 8;
                        number = number / 10;
                    }

                    //Étape 2 : convertit le décimal en binaire en divisant par 2, chaque reste est placé à sa position grâce aux puissances de 10
                    puissance = 1;
                    while (decimalTemp > 0)
                    {
                        chiffre = decimalTemp % 2;
                        resultat = resultat + chiffre * puissance;
                        puissance = puissance * 10;
                        decimalTemp = decimalTemp / 2;
                    }
                    //Affiche le nombre converti en binaire
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + resultat); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
            } while (ok);
        }

        /// <summary>
        /// Demande un nombre décimal à l'utilisateur, le convertit en octal et affiche le résultat
        /// </summary>
        static void ConvertDeciToOct()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre Décimal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                int resultat = 0;
                int puissance = 1;
                int chiffre;
                int test = number;

                //Ce n'est pas un nombre : affiche une erreur en rouge
                if (!ok)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Décimal"); Console.ResetColor();
                }
                else
                {
                    //Divise par 8 jusqu'à arriver à 0, chaque reste est placé à sa position grâce aux puissances de 10
                    while (number > 0)
                    {
                        chiffre = number % 8;
                        resultat = resultat + chiffre * puissance;
                        puissance = puissance * 10;
                        number = number / 8;
                    }
                    //Affiche le nombre converti en octal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + resultat); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
            } while (ok);
        }

        /// <summary>
        /// Demande un nombre octal à l'utilisateur, le convertit en décimal et affiche le résultat
        /// </summary>
        static void ConvertOctToDeci()
        {
            int number;
            bool ok;
            do
            {

                Console.Write("Entrez un nombre Octal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                ok = int.TryParse(Console.ReadLine(), out number);
                int resultat = 0;
                int puissance = 1;
                int chiffre;
                //Copie du nombre pour le vérifier sans modifier l'original
                int test = number;

                //Vérifie chiffre par chiffre qu'il n'y a que des chiffres de 0 à 7
                while (test > 0)
                {
                    if (test % 10 > 7)
                    {
                        ok = false;
                    }
                    test = test / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!ok)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur de nombre Octal"); Console.ResetColor();
                }
                else
                {
                    //Multiplie chaque chiffre par sa puissance de 8 (1, 8, 64...) en partant de la droite et additionne le tout
                    while (number > 0)
                    {
                        chiffre = number % 10;
                        resultat = resultat + chiffre * puissance;
                        puissance = puissance * 8;
                        number = number / 10;
                    }
                    //Affiche le nombre converti en décimal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("Résultat : " + resultat); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    ok = false;
                }
            } while (ok);
        }













    }
}
