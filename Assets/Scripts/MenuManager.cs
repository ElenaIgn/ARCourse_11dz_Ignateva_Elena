using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPanel;   // панель меню
    public GameObject hudPanel;    // панель HUD
    public GameObject player;      // игрок
    public GameObject coinsParent; // монеты
    public GameObject enemiesParent; // враги

    public void PlayGame()
    {
        // скрываем меню
        menuPanel.SetActive(false);

        // включаем игровой UI и объекты
        hudPanel.SetActive(true);
        player.SetActive(true);
        coinsParent.SetActive(true);
        enemiesParent.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}