namespace BankCorrection.Entities;

internal class Courant : Compte
{

    public decimal LigneCredit { 
        get;
        set
        {
            // Pas conseillé 
            // le dev ne sait pas qu'il a coder quelque chose de faux 
            // la règle n'est pas explicite car jamais dite
            // et si le if ou autre change
            // tout les endroits du code ou je rajoute une ligne de crédit positif
            // va crée une erreur invisible
            //if(field > 0)
            //{
            //    field = -value;
            //} else
            //{
            //    field = value;
            //}

            // Value => nouvel valeur
            // Field => Valeur d'avant la nouvel valeur
            if (value > 0)
            {
                throw new Exception("une ligne de crédit est négatif ou égale à 0");
            }

            field = value;
        }
    }

    // une ternaire
    // je regarde si le solde est plus grand que 0
    // si c'est le cas 3% sinon 9.75%
    public decimal Taux => Solde > 0 ? 0.03m : 0.0975m;


    public static decimal operator +(Courant courantA, Courant courantB)
    {
        decimal soldeA = courantA.Solde > 0 ? courantA.Solde : 0;
        decimal soldeB = courantB.Solde > 0 ? courantB.Solde : 0;

        return soldeA + soldeB;
    }

    public static decimal operator+(decimal total, Courant courant)
    {
        decimal solde = courant.Solde > 0 ? courant.Solde : 0;

        return total + solde;
    }



    // override
    // Reprend la logique de ma méthode dans ma classe parent
    // et permet de redéfinir une logique à la place ou par dessus
    public override void Retrait(decimal montant)
    {
        // 250 - 250
        decimal resultat = Solde - montant;

        // si le resultat du solde moin ce que je retire
        // est en dessosu de ma ligne de credit
        // je n'autorise pas le retrait
        if(resultat < LigneCredit)
        {
            throw new Exception
                ($"Votre retrait de {montant} dépasse votre ligne de Credit qui est de {LigneCredit}");
        }

        // base
        // permet de chercher les propriétés ou méthodes de notre parents
        base.Retrait(montant);
    }

    protected override decimal CalculInteret()
    {
        return Solde * Taux;
    }
}
