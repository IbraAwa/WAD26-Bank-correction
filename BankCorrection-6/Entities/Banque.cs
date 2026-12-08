namespace BankCorrection.Entities;

internal class Banque
{
    public string Nom { get; set; }


    // Ici je demande un dictionnary mais il n'est toujours pas crée
    // si je veux le crée directement
    //sinon si je ne met pas le new()
    //je devrais toujours faire Courants = new Dictionnary<string, int>
    public Dictionary<string, Compte> Comptes {get; set; } = new();

    // This est un mot clée
    // pour accéder à notre contexte actuel
    // notre context actuel c'est une Banque
    // donc this = Banque
    public Compte? this[string key]
    {
        get
        {
            Comptes.TryGetValue(key, out Compte? courant);
            return courant;
        }
    }

    // Elle sert à ajouté un compte courant à la banque
    // si un nouveau client crée son compte courant
    // il faut le rajouter dans notre dictionnaire de compte courant
    // en gros le rajouter à la banque
    public void Ajouter(Compte compte)
    {
        // comme on est à l'intérieur de notre classe
        // on utilise pas un nom de variable 
        // mais direct this = Banque
        //                       Banque[compte.Numero]
        Compte? compteTemp = this[compte.Numero];

        if(compteTemp is not null)
        {
            throw new Exception("Compte courant avec ce numéro de compte déjà existant");
        }

        // Pas dans ELSE  CAR le throw exception arrête le run du code
        //  Courants[compte.Numero] = compte
        Comptes.Add(compte.Numero, compte);
    }

    public void Supprimer(string numeroCompte)
    {
        Compte? compteCible = this[numeroCompte];
        if(compteCible is null)
        {
            throw new Exception("Le numéro de compte n'existe pas");
        }

        Comptes.Remove(numeroCompte);
    }

    public decimal AvoirDesComptes(Personne titulaire)
    {
        decimal soldeTotal = 0;

        foreach (Compte compteTemp in Comptes.Values)
        {
            // ! attention
            // je comapre deux objet complexe 
            // je veux que vous analysiez la réaction de C# par apport a ça
            // référence valeur ?...
            if(compteTemp.Titulaire == titulaire)
            {
                // soldeTotal = soldeTotal + courant.Solde
                // decimal += decimal + decimal
                // decimal  = decimal + courant  
                if(compteTemp is Courant courant)
                {
                    soldeTotal += courant;
                }
            }
        }

        return soldeTotal;
    }

}
