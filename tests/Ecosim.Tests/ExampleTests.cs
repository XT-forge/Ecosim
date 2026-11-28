namespace Ecosim.Tests;

/// <summary>
/// Exemple de classe de tests, à garder comme modèle puis à supprimer
/// quand les premiers vrais tests seront écrits (étape E9, ou avant).
/// </summary>
public class ExampleTests
{
    /// <summary>
    /// Un test suit toujours le même plan en trois temps :
    /// Préparer (Arrange), Agir (Act), Vérifier (Assert).
    /// Son nom suit le format Méthode_Situation_RésultatAttendu, en anglais.
    /// </summary>
    [Fact]
    public void Add_TwoNumbers_ReturnsTheirSum()
    {
        // Préparer : les données de départ.
        int first = 2;
        int second = 3;

        // Agir : l'opération qu'on veut tester.
        int result = first + second;

        // Vérifier : le résultat attendu.
        Assert.Equal(5, result);
    }
}
