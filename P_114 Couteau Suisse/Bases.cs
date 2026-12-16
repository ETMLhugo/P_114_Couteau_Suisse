namespace P_114_Couteau_Suisse
{
    // ETML - 2026 - P_114
    // Créateur Hugo Chevrette - CID2A
    // Couteau Suisse
    // ///////////////////////////////////////////////////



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
            Console.WriteLine("1. Décimal > Binaire");
            Console.WriteLine("2. Binaire > Décimal");
            Console.WriteLine("3. Binaire > Octal");
            Console.WriteLine("4. Octal > Binaire");
            Console.WriteLine("5. Décimal > Octal");
            Console.WriteLine("6. Octal > Décimal");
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

                        //Option 1 : décimal vers binaire
                        case 1:
                            ConvertDecimalToBinary();
                            isValid = false;
                            break;
                        //Option 2 : binaire vers décimal
                        case 2:
                            ConvertBinaryToDecimal();
                            isValid = false;
                            break;
                        //Option 3 : binaire vers octal
                        case 3:
                            ConvertBinaryToOctal();
                            isValid = false;
                            break;
                        //Option 4 : octal vers binaire
                        case 4:
                            ConvertOctalToBinary();
                            isValid = false;
                            break;
                        //Option 5 : décimal vers octal
                        case 5:
                            ConvertDecimalToOctal();
                            isValid = false;
                            break;
                        //Option 6 : octal vers décimal
                        case 6:
                            ConvertOctalToDecimal();
                            isValid = false;
                            break;
                        //Nombre qui ne correspond à aucune option : on redemande
                        default:
                            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nChoix invalide."); Console.ResetColor();
                            Console.Write("\nVotre choix : ");
                            isValid = true;
                            break;
                    }


                }
                //Ce n'est pas un nombre
                else
                {

                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nChoix invalide."); Console.ResetColor();

                    Console.Write("\nVotre choix : ");
                }
            } while (isValid);

        }

        /// <summary>
        /// Demande un nombre décimal à l'utilisateur, le convertit en binaire et affiche le résultat
        /// </summary>
        static void ConvertDecimalToBinary()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre décimal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                string binary = "";
                if (isValid)
                {
                    //0 donne directement 0 en binaire
                    if (number == 0)
                    {
                        binary = "0";
                    }

                    //Divise par 2 jusqu'à arriver à 0 et ajoute chaque reste devant le résultat
                    while (number > 0)
                    {
                        int remainder = number % 2;
                        binary = remainder + binary;
                        number = number / 2;

                    }
                    //Affiche le nombre converti en binaire
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nRésultat : " + binary); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
                //Ce n'est pas un nombre : affiche une erreur en rouge
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : nombre décimal invalide."); Console.ResetColor();


                }
            } while (isValid);
        }

        /// <summary>
        /// Demande un nombre binaire à l'utilisateur, le convertit en décimal et affiche le résultat
        /// </summary>
        static void ConvertBinaryToDecimal()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre binaire : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                int result = 0;
                int power = 1;
                int digit;
                //Copie du nombre pour le vérifier sans modifier l'original
                int numberCopy = number;

                //Vérifie chiffre par chiffre qu'il n'y a que des 0 et des 1
                while (numberCopy > 0)
                {
                    if (numberCopy % 10 > 1)
                    {
                        isValid = false;
                    }
                    numberCopy = numberCopy / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : nombre binaire invalide (uniquement des 0 et des 1)."); Console.ResetColor();
                }
                else
                {
                    //Multiplie chaque chiffre par sa puissance de 2 (1, 2, 4, 8...) en partant de la droite et additionne le tout
                    while (number > 0)
                    {
                        digit = number % 10;
                        result = result + digit * power;
                        power = power * 2;
                        number = number / 10;
                    }
                    //Affiche le nombre converti en décimal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nRésultat : " + result); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
            } while (isValid);
        }

        /// <summary>
        /// Demande un nombre binaire à l'utilisateur, le convertit en octal et affiche le résultat
        /// </summary>
        static void ConvertBinaryToOctal()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre binaire : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                int result = 0;
                int power = 1;
                int digit;
                //Copie du nombre pour le vérifier sans modifier l'original
                int numberCopy = number;
                int decimalValue = 0;

                //Vérifie chiffre par chiffre qu'il n'y a que des 0 et des 1
                while (numberCopy > 0)
                {
                    if (numberCopy % 10 > 1)
                    {
                        isValid = false;
                    }
                    numberCopy = numberCopy / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : nombre binaire invalide (uniquement des 0 et des 1)."); Console.ResetColor();
                }
                else
                {
                    //Étape 1 : convertit le binaire en décimal (stocké dans decimalValue)
                    while (number > 0)
                    {
                        digit = number % 10;
                        decimalValue = decimalValue + digit * power;
                        power = power * 2;
                        number = number / 10;
                    }

                    //Étape 2 : convertit le décimal en octal en divisant par 8, chaque reste est placé à sa position grâce aux puissances de 10
                    power = 1;
                    while (decimalValue > 0)
                    {
                        digit = decimalValue % 8;
                        result = result + digit * power;
                        power = power * 10;
                        decimalValue = decimalValue / 8;
                    }
                    //Affiche le nombre converti en octal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(\n"\nRésultat : " + result); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
            } while (isValid);
        }

        /// <summary>
        /// Demande un nombre octal à l'utilisateur, le convertit en binaire et affiche le résultat
        /// </summary>
        static void ConvertOctalToBinary()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre octal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                int result = 0;
                int power = 1;
                int digit;
                //Copie du nombre pour le vérifier sans modifier l'original
                int numberCopy = number;
                int decimalValue = 0;

                //Vérifie chiffre par chiffre qu'il n'y a que des chiffres de 0 à 7
                while (numberCopy > 0)
                {
                    if (numberCopy % 10 > 7)
                    {
                        isValid = false;
                    }
                    numberCopy = numberCopy / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Erreur : nombre octal invalide (uniquement des chiffres de 0 à 7)."); Console.ResetColor();
                }
                else
                {
                    //Étape 1 : convertit l'octal en décimal (stocké dans decimalValue)
                    while (number > 0)
                    {
                        digit = number % 10;
                        decimalValue = decimalValue + digit * power;
                        power = power * 8;
                        number = number / 10;
                    }

                    //Étape 2 : convertit le décimal en binaire en divisant par 2, chaque reste est placé à sa position grâce aux puissances de 10
                    power = 1;
                    while (decimalValue > 0)
                    {
                        digit = decimalValue % 2;
                        result = result + digit * power;
                        power = power * 10;
                        decimalValue = decimalValue / 2;
                    }
                    //Affiche le nombre converti en binaire
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nRésultat : " + result); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
            } while (isValid);
        }

        /// <summary>
        /// Demande un nombre décimal à l'utilisateur, le convertit en octal et affiche le résultat
        /// </summary>
        static void ConvertDecimalToOctal()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre décimal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                int result = 0;
                int power = 1;
                int digit;

                //Ce n'est pas un nombre : affiche une erreur en rouge
                if (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : nombre décimal invalide."); Console.ResetColor();
                }
                else
                {
                    //Divise par 8 jusqu'à arriver à 0, chaque reste est placé à sa position grâce aux puissances de 10
                    while (number > 0)
                    {
                        digit = number % 8;
                        result = result + digit * power;
                        power = power * 10;
                        number = number / 8;
                    }
                    //Affiche le nombre converti en octal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nRésultat : " + result); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
            } while (isValid);
        }

        /// <summary>
        /// Demande un nombre octal à l'utilisateur, le convertit en décimal et affiche le résultat
        /// </summary>
        static void ConvertOctalToDecimal()
        {
            int number;
            bool isValid;
            do
            {

                Console.Write("Entrez un nombre octal : ");
                //Vérifie que l'utilisateur a bien entré un nombre
                isValid = int.TryParse(Console.ReadLine(), out number);
                int result = 0;
                int power = 1;
                int digit;
                //Copie du nombre pour le vérifier sans modifier l'original
                int numberCopy = number;

                //Vérifie chiffre par chiffre qu'il n'y a que des chiffres de 0 à 7
                while (numberCopy > 0)
                {
                    if (numberCopy % 10 > 7)
                    {
                        isValid = false;
                    }
                    numberCopy = numberCopy / 10;
                }

                //Le nombre n'est pas valide : affiche une erreur en rouge
                if (!isValid)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\nErreur : nombre octal invalide (uniquement des chiffres de 0 à 7)."); Console.ResetColor();
                }
                else
                {
                    //Multiplie chaque chiffre par sa puissance de 8 (1, 8, 64...) en partant de la droite et additionne le tout
                    while (number > 0)
                    {
                        digit = number % 10;
                        result = result + digit * power;
                        power = power * 8;
                        number = number / 10;
                    }
                    //Affiche le nombre converti en décimal
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\nRésultat : " + result); Console.ResetColor();
                    //Conversion terminée, on sort de la boucle
                    isValid = false;
                }
            } while (isValid);
        }


    }
}
