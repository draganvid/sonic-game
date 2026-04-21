using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    public void SelectSonic()
    {
        PlayerPrefs.SetInt("Character", 0);
        SceneManager.LoadScene("GameScene");
    }
}
