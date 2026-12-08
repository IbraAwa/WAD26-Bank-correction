namespace BankCorrection.Entities;

// je me pose la question
// est-ce que ma classe va être utilisé dans un autre projet ?
// SI OUI -> public
// SI NON -> internal
internal class Personne
{
    public string Nom { get; set; }

    public string Prenom { get; set; }

    // pas le De dans DateDeNaissance
    // car "de" est un mot de coordination 
    // donc apporte aucune information utile
    public DateTime DateNaissance { get; set;}
}
