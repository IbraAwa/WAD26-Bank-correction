namespace BankCorrection.Entities;

internal class Epargne : Compte
{

    // suffisament parlant
    // pourquoi ?
    // car il y'a le DateTime
    public DateTime? DernierRetrait { get; private set; }

    // Propriété calculé
    // car on a une flèche
    // il y'a un getter automatiquement
    // par contre le set est automatiquement private aussi
    public decimal Taux => 0.045m;


    public override void Retrait(decimal montant)
    {
        decimal result = Solde - montant;

        if(result < 0)
        {
            throw new Exception("Le résultat de votre retrait est inférieur à 0 ce qui est interdit");
        }

        base.Retrait(montant);

        DernierRetrait = DateTime.UtcNow;

    }

    protected override decimal CalculInteret()
    {
        return Solde * Taux;
    }
}
