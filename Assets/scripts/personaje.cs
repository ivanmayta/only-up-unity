using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class personaje : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float velMovimiento = 5.0f; 
    private float velRotacion = 200.0f; 
    private float ejeX, ejeY;


    public Animator anima;

    public Rigidbody rb;
    public float fuerzaSalto = 5;
    public bool canJump;
    public int bluePotionCounter = 0;
    public int redPotionCounter = 0;
    public int greenPotionCounter = 0;
    public int moneyPotionCounter = 0;
    public int cups = 0; 
    public Image barraCups; 
    public float goalCups ;
    AudioSource[] audioSources;

    //win logic
    [SerializeField] GameObject winPanel;   
    void Start()
    {
        anima = GetComponent<Animator>();
        canJump = false;
        bluePotionCounter = 0;
        redPotionCounter = 0;
        greenPotionCounter = 0;
        moneyPotionCounter = 0;

        audioSources = GetComponents<AudioSource>();

        // progreass vars
        goalCups = 0;
        barraCups.fillAmount = 0;
        Cursor.lockState = CursorLockMode.Confined;
    }

    // Update is called once per frame
    void Update()
    {


        ejeX = Input.GetAxis("Horizontal"); 
        ejeY = Input.GetAxis("Vertical"); 



        transform.Translate(ejeX * Time.deltaTime * velMovimiento, 0, ejeY * Time.deltaTime * velMovimiento);        
        transform.Rotate(0, ejeX * Time.deltaTime * velRotacion, 0);
        anima.SetFloat("paramX", ejeX);
        anima.SetFloat("paramY", ejeY);

        if(canJump){
            if(Input.GetKeyDown(KeyCode.Space)){
                anima.SetBool("upped", true);   
                rb.AddForce(new Vector3(0,fuerzaSalto,0), ForceMode.Impulse);

            }
            anima.SetBool("inFloor", true);
        }else{
            isFalling();
        };

        Vector3 cameraForward = Camera.main.transform.forward;

        // Ignorar la componente vertical (y) para que el personaje solo gire horizontalmente
        cameraForward.y = 0;

        // Normalizar el vector para asegurarse de que tenga una magnitud de 1
        cameraForward.Normalize();

        // Rotar el personaje para que mire en la dirección de la cámara
        if (cameraForward != Vector3.zero) // Evitar errores si la dirección es cero
        {
            transform.rotation = Quaternion.LookRotation(cameraForward);
        }
        
    }
        public void isFalling(){
            anima.SetBool("inFloor", false);
            anima.SetBool("upped", false);
        }
        void OnCollisionEnter(Collision collision){
            //increment the blue potion counter
            if(collision.gameObject.tag == "cups"){
                Destroy(collision.collider.gameObject);
                GetComponent<AudioSource>().Play();
                cups++;
                getCup(33.33f);
                Debug.Log("Cups " + cups);
                if (cups >= 3){
                    Debug.Log("You win");  // Cambiar a la escena de victoria
                    winPanel.SetActive(true);
                }
            }
            if(collision.gameObject.tag == "blue-botle"){
                Destroy(collision.collider.gameObject);
                GetComponent<AudioSource>().Play();
                bluePotionCounter++;
                Debug.Log("Blue potion counter: " + bluePotionCounter);
            }
            if(collision.gameObject.tag == "red-botle"){
                Destroy(collision.collider.gameObject);
                GetComponent<AudioSource>().Play();
                redPotionCounter++;
                Debug.Log("Red potion counter: " + redPotionCounter);
            }
            if(collision.gameObject.tag == "green-botle"){
                Destroy(collision.collider.gameObject);
                GetComponent<AudioSource>().Play();
                greenPotionCounter++;
                Debug.Log("Green potion counter: " + greenPotionCounter);
            }
            if(collision.gameObject.tag == "money"){
                Destroy(collision.collider.gameObject);
                // get audio named "six" 
                Debug.Log(GetComponent<AudioSource>().clip.name);
                audioSources[1].Play();
                moneyPotionCounter++;
                Debug.Log("Money" + moneyPotionCounter);
            }
        }

         public void getCup(float cup){
            goalCups += cup;
            barraCups.fillAmount = goalCups / 100;
            if(goalCups>=100){
                Debug.Log("You win");
            }
        }
        
}

