using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // so that the game manager doesnt get destroyed during scene changes
    public static GameManager instance;
    // when the game starts --> when first scene is opened
    // state management
    public int ghostChances;
    public int humanChances;
    public int correct;
    public int complete;

    public string characterName;

    public int gameState;

    // so the game can tell whether or not you're talking to a ghost
    public bool ghost;

    public GameObject HR1;
    public GameObject HR2;
    public GameObject HR3;

    public GameObject Ghost1;
    public GameObject Ghost2;
    public GameObject Ghost3;

    public GameObject Sound1;
    public GameObject Sound2;
    public GameObject Sound3;

    public GameObject Lady;
    //public GameObject LadyHappy;
    //public GameObject LadyUpset;

    public GameObject Child;
    //public GameObject ChildHappy;
    //public GameObject ChildUpset;

    public GameObject Nerd;
    //public GameObject NerdHappy;
    //public GameObject NerdUpset;

    public GameObject Gentleman;
    //public GameObject GentlemanAngry;

    public GameObject BuffGuy;
    //public GameObject BuffGuyAngry;

    public GameObject Thespian;
    //public GameObject ThespianAngry;

    void OnEnable()
{
    SceneManager.sceneLoaded += OnSceneLoaded;
}

void OnDisable()
{
    SceneManager.sceneLoaded -= OnSceneLoaded;
}

// i didnt know this function existed omg
void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    if (scene.name == "Library")
    {
        FindGameObjects();
    }
}


// a method to make sure all the game objects are recognized 
void FindGameObjects()
    {
        // this shoudl fix the errors when changing scenes
            // you cannot assign things in one scene when the first one they dont exist in them
            // don't assign through the editor, assign manually
            Child = GameObject.FindWithTag("ChildChar");
            Lady = GameObject.FindWithTag("LadyChar");
            Nerd = GameObject.FindWithTag("NerdChar");
            Thespian = GameObject.FindWithTag("ThesChar");
            BuffGuy = GameObject.FindWithTag("BuffChar");
            Gentleman = GameObject.FindWithTag("GentChar");

            HR1 = GameObject.FindWithTag("HR1");
            HR2 = GameObject.FindWithTag("HR2");
            HR3 = GameObject.FindWithTag("HR3");

            Ghost1 = GameObject.FindWithTag("Ghost1");
            Ghost2 = GameObject.FindWithTag("Ghost2");
            Ghost3 = GameObject.FindWithTag("Ghost3");

            HR1.SetActive(false);
            HR2.SetActive(false);
            HR3.SetActive(false);

            Ghost1.SetActive(false);
            Ghost2.SetActive(false);
            Ghost3.SetActive(false);
          
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            
            
        }
        else
        {
            Destroy(gameObject); // Prevent duplication
        }

    }

    void Start()
    {
        ghost = false;
        ghostChances = 3;
        humanChances = 3;
        correct = 0;
        complete = 0;

        characterName = "";

        // state 0 is home screen
        gameState = 0;

        
        
        // state 1 is dialogue
        // state 2 is choices
        // state 3 is lose
        // state 4 is win
    }



    void FixedUpdate()
    {
        //Debug.Log(gameState);
    }
}
