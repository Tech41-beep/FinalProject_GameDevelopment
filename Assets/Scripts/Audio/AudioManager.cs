using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource sfxSource;
    public AudioClip correct, wrong, win, lose, click, hit;
    
    void Awake()
    {
        //use to keeps one AudioManager alive across scenes
        if (instance != null) { 
            Destroy(gameObject); 
            return; 
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable() => SceneManager.sceneLoaded += AddClicks;
    void OnDisable() => SceneManager.sceneLoaded -= AddClicks;

    void AddClicks(Scene scene, LoadSceneMode mode)
    {
        // Find every button, including hidden ones
        Button[] buttons = FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        // Give each button the click sound
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        PlaySound("click");
    }

  
    public static void PlaySound(string name)
    {
        if (instance == null) return;
        AudioClip clip = name switch
        {
            "correct" => instance.correct,
            "wrong" => instance.wrong,
            "win" => instance.win,
            "lose" => instance.lose,
            "click" => instance.click,
            "hit" => instance.hit,
            _ => null
        };
        
        if (name == "lose") instance.sfxSource.Stop();
        if (clip != null) instance.sfxSource.PlayOneShot(clip);
    }
}
