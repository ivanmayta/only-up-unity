using UnityEngine;
using UnityEngine.SceneManagement;
public class cambiarEscena : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public void cambiarEscenas(string nombre){
    
        SceneManager.LoadScene(nombre);
   }
   public void salir(){
        #if UNITY_WEBGL
        Application.ExternalEval("window.location.href = 'https://iverse.dev';");
        #else
        Application.Quit();
        #endif
   }
   //ir menu
   public void goMenu(){
       SceneManager.LoadScene("menu");
   }

   public void tryAgain()
    {
        // Obtiene el nombre de la escena actual
        string currentSceneName = SceneManager.GetActiveScene().name;

        // Recarga la escena actual
        SceneManager.LoadScene(currentSceneName);
    }
}
