using UnityEngine.SceneManagement;

// Sahne adları tek yerde dursun; adı değişirse sadece burası değişir.
public static class GameScenes
{
    private const string Menu = "MainMenu";
    private const string Shop = "SampleScene";

    public static void LoadMenu() { SceneManager.LoadScene(Menu); }
    public static void LoadShop() { SceneManager.LoadScene(Shop); }
}
