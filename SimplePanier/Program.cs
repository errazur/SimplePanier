// prix 
Console.Write("Prix unitaire du produit (€) : ");
double prixUnitaire = Convert.ToDouble(Console.ReadLine());

// quantité
Console.Write("Quantité : ");
int quantite = Convert.ToInt32(Console.ReadLine());

double total = prixUnitaire * quantite;

Console.WriteLine($"Le prix total du panier est : {Math.Round(total, 2)} €");