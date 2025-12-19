using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class ButtonListener1 : MonoBehaviour
{
    public void OnButtonClicked()
    {
        SceneManager.LoadScene("InputText");
    }
}