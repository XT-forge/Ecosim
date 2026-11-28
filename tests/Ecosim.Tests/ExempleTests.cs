namespace Ecosim.Tests;

/// <summary>
/// Exemple de classe de tests, à garder comme modèle puis à supprimer
/// quand les premiers vrais tests seront écrits (étape E9, ou avant).
/// </summary>
public class ExempleTests
{
    /// <summary>
    /// Un test suit toujours le même plan en trois temps :
    /// Préparer (Arrange), Agir (Act), Vérifier (Assert).
    /// </summary>
    [Fact]
    public void Addition_DeuxNombres_RenvoieLeurSomme()
    {
        // Préparer : les données de départ.
        int a = 2;
        int b = 3;

        // Agir : l'opération qu'on veut tester.
        int resultat = a + b;

        // Vérifier : le résultat attendu.
        Assert.Equal(5, resultat);
    }
}
