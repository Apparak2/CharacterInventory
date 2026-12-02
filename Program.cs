namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = {"Arc", "Épée en diamant", "Lance-pierres", "Bouclier"};
        int[] itemQuantities = { 4, 1, 3, 6 };
        int[] itemValues = { 10, 500, 2, 6 };
        int totalNbItems = 0;
        int totalValueItems = 0;
        string mostExpensive = "";

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine($"Nom de l'item : {itemNames[i]} - Quantité dans l'inventaire : {itemQuantities[i]} - Valeur individuelle : {itemValues[i]}");
        }
        foreach(int nb in itemQuantities)
        {
            totalNbItems += nb;
        }
        foreach (int value in itemValues)
        {
            totalValueItems += value;
        }

        Console.WriteLine($"Nombre total d'items : {totalNbItems}, Valeur totale de l'équipement : {totalValueItems}");

        for(int j = 0; j<itemValues.Length; j++)
        {
            foreach(int value in itemValues)
            {
                if (itemValues[j] > value)
                {
                    mostExpensive = itemNames[j];
                    Console.WriteLine(value);
                }
            }
        }
        Console.WriteLine($"L'item le plus cher est : {mostExpensive}");
    }
}