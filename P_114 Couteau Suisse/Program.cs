using P_114_Couteau_Suisse;

// ETML - 2026 - P_114
// Créateur Hugo Chevrette - CID2A
// Couteau Suisse
// ///////////////////////////////////////////////////


Morse morse = new Morse();
bool wantsToQuit = false;

//Affiche le menu en boucle jusqu'à ce que l'utilisateur choisisse de quitter
while (!wantsToQuit)
{
    Console.Clear();
    morse.ShowMenu();
    wantsToQuit = morse.ReadMenuChoice();

    //Met le programme en pause avant de réafficher le menu
    if (!wantsToQuit)
    {
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}

