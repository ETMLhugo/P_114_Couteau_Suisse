using P_114_Couteau_Suisse;

// ETML - 2026 - P_114
// Créateur Hugo Chevrette - CID2A
// Couteau Suisse
// ///////////////////////////////////////////////////


Morse morse = new Morse();
bool quitter = false;

//Affiche le menu en boucle jusqu'à ce que l'utilisateur choisisse de quitter
while (!quitter)
{
    Console.Clear();
    morse.Showmenu();
    quitter = morse.ChoixMenu();

    //Met le programme en pause avant de réafficher le menu
    if (!quitter)
    {
        Console.WriteLine("Appuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}


