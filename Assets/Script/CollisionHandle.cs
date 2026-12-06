using System.Net.Http.Headers;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandle : MonoBehaviour
{ 

     [Header("Audio Clip")]
     [SerializeField] private AudioClip sfxCrash;
     [SerializeField] private AudioClip sfxFinish;

     private AudioSource audioSource;

     [Header("Particals System")]
     [SerializeField] private ParticleSystem vfxExplosion;
     [SerializeField] private ParticleSystem vfxSuccess;

     [Header("Time Delay")]
     [SerializeField] private float delayTime = 2f;
     [SerializeField] private float finishDelayTime = 1f;

     bool isControllable = false;
     

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        //When press lkey next level load.
        if(Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("Load next Level");
            LoadNextLevel();
        }

        //When press ckey collision disable.
        if(Keyboard.current.cKey.wasPressedThisFrame)
        {
            isControllable = !isControllable;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {

        if(isControllable)
        {
            return;
        }
        switch(collision.gameObject.tag)
        {
            case "Friendly":
                 //Debug.Log("Friendly object :" + collision.gameObject.name);
                 break;

            case "Fuel":
                 Debug.Log("Fuel Object");
                 break;
            
            case "Finish":
                 //Debug.Log("Level Complete");
                 FinishSequence();
                 break;
            
            default:
                 //Debug.Log("Explode");
                 StartCrashSequence();
                 break;

        }
    }

    private void FinishSequence()
    {
        isControllable = true;
        vfxSuccess.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(sfxFinish);
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", finishDelayTime);
    }

    private void StartCrashSequence()
    {
        isControllable = true;
        vfxExplosion.Play();
        audioSource.PlayOneShot(sfxCrash);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delayTime);
    }

    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if(currentIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            nextIndex = 0;
        }

        SceneManager.LoadScene(nextIndex);
    }

    private void ReloadScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }

    /*
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            foreach(GameObject dropObject in dropObject)
            {
            dropObject.SetActive(true);
            }
        }
    }
    */

}
