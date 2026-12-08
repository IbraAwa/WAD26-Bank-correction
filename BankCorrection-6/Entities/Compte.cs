namespace BankCorrection.Entities;

internal abstract class Compte
{
    public string Numero { get; set; }

    public decimal Solde { get; protected set; }

    public Personne Titulaire { get; set; }


    // quand vous crée une méthode abstract dans le parent
    // l'enfant doit obligatoirement le définir aussi
    protected abstract decimal CalculInteret();

    public void Depot(decimal montant)
    {
        if(montant < 0)
        {
            throw new Exception("le montant que vous voulez déposer est négatif ce qui est interdit");
        }

        Solde += montant;
    }

    // virtual 
    // permet la redéfinition des méthode dans les classes enfant
    public virtual void Retrait(decimal montant)
    {
        if (montant < 0)
        {
            throw new Exception("le montant que vous voulez retiré est négatif ce qui est interdit");
        }

        // 500 
        // 500 => 250
        // car 500 - 250 = 250
        Solde -= montant;
    }

    public void AppliquerInteret()
    {
        Solde = CalculInteret();
    }
}
