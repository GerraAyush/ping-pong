using UnityEngine;
using UnityEngine.UI;

public class QuitHandle : MonoBehaviour
{
    public void Start() {
        GetComponent<Button>().onClick.AddListener(QuitGame);
    }

    private void QuitGame() {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
