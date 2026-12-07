using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

/// <summary>
/// Dipakai oleh panel Pause dan panel Game Over.
/// Hubungkan fungsi Restart() / LoadMenu() ke OnClick tombol.
/// </summary>
/// 
public class SceneButtons : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "MainMenu";

    public void Restart()
    {
        Time.timeScale = 1f; // wajib, karena game bisa sedang dalam kondisi pause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
