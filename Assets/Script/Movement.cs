using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;

    [Header("Particals System")]
     [SerializeField] private ParticleSystem vfxMainThrust;
     [SerializeField] private ParticleSystem vfxrightThrust;
     [SerializeField] private ParticleSystem vfxLeftThrust;


    [Header("Component Reference")]
     private Rigidbody rb;
     private AudioSource audioSource;

     [Header("Audio Clip")]
    [SerializeField] private AudioClip sfxThrush;

    [Header("Power Values")]
    [SerializeField] private float thrustPower;
    [SerializeField] private float rotationPower;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

    }

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }


    // Update is called once per frame
    private void FixedUpdate()
    {
        ProcessThrust();
    }

    private void Update()
    {
        ProcessRotation();
    }

    private void ProcessRotation()
    {
       float rotationvalue = rotation.ReadValue<float>();
       
       if(rotationvalue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationvalue * Vector3.forward * rotationPower * Time.deltaTime);
            rb.freezeRotation = false;
        }

        if(rotationvalue < 0)
        {
            if(!vfxLeftThrust.isPlaying)
               vfxLeftThrust.Play();

            vfxrightThrust.Stop();
        }

        else if(rotationvalue > 0)
        {
            if(!vfxrightThrust.isPlaying)
               vfxrightThrust.Play();
            
            vfxLeftThrust.Stop();
        }

        else
        {
            vfxLeftThrust.Stop();
            vfxrightThrust.Stop();
        }
        
    }

    private void ProcessThrust()
    {  

       if(thrust.IsPressed())
       {
           //Debug.Log("Space is Pressed");
           if(!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(sfxThrush);
            }

            if(!vfxMainThrust.isPlaying)
            {
                vfxMainThrust.Play();
            }
           rb.AddRelativeForce(Vector3.up * thrustPower * Time.deltaTime);
       }

       else
        {
            vfxMainThrust.Stop();
            audioSource.Stop();
        }
    }
}
