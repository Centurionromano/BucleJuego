using UnityEngine;
using UnityEngine.SceneManagement;

public class Navegacion : MonoBehaviour
{
    public void IrANavegacion1(string Navegacion1)
    {
        SceneManager.LoadScene(Navegacion1);
    }

    public void IrANavegacion2(string Navegacion2)
    {
        SceneManager.LoadScene(Navegacion2);
    }

    public void IrASampleScene(string SampleScene)
    {
        SceneManager.LoadScene(SampleScene);
    }
}
