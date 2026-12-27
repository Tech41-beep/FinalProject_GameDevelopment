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

        AudioListener.volume = PlayerPrefs.GetInt("Muted", 0) == 1 ? 0f : 1f;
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
            if (button.name == "SoundButton")
            {
                Transform t = button.transform;
                UpdateIcons(t);
                button.onClick.AddListener(() =>
                {
                    ToggleSound();
                    UpdateIcons(t);
                });
            }
        }
    }

    void ToggleSound()
    {
        bool mute = AudioListener.volume > 0f;

        AudioListener.volume = mute ? 0f : 1f;

        PlayerPrefs.SetInt("Muted", mute ? 1 : 0);

        PlayerPrefs.Save();
        Debug.Log("Sound clicked, volume = " + AudioListener.volume);
    }

    void UpdateIcons(Transform soundButton)
    {
        bool muted = AudioListener.volume == 0f;

        Transform on = soundButton.Find("IconOn");
        Transform off = soundButton.Find("IconOff");

        if (on != null) on.gameObject.SetActive(!muted);
        if (off != null) off.gameObject.SetActive(muted);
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
