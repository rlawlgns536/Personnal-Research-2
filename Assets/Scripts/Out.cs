using UnityEngine;
using UnityEngine.SceneManagement;

public class Out : MonoBehaviour
{
    public void OnButtonClicked()
    {
        SceneManager.LoadScene("Village");
    }

}
