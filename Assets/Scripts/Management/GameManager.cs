using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Management
{
    public static class GameManager
    {
        public static void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        public static void FinishGame()
        {
#if UNITY_EDITOR
            // Останавливаем игру в режиме редактора
            EditorApplication.isPlaying = false;
#else
            // Закрываем приложение в собранной версии
            Application.Quit();
#endif
        }
    }
}
