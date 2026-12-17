using UnityEngine;

public class legs : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public personaje logicaPersonaje;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay(Collider other){
        logicaPersonaje.canJump=true;
    }
    void OnTriggerExit(Collider other){
        logicaPersonaje.canJump = false;
    }
}
