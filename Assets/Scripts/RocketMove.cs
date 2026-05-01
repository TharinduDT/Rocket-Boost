using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class RocketMove : MonoBehaviour
{
    private Rigidbody _rBody;
    private AudioSource _audioSource;

    [SerializeField] private AudioClip _mainEngineSFX;
    [SerializeField] private AudioClip _deathSFX;
    [SerializeField] private AudioClip _winSFX;

    [SerializeField] private float _force;
    [SerializeField] private float _rotationSpeed;

    enum State { ALIVE, DYING, TRANSCENDING }
    private State _state = State.ALIVE;


    private void Awake()
    {
        _rBody = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (_state == State.ALIVE)
        {
            ApplyThrust();
            ApplyRotation();
        }
    }

    private void ApplyRotation()
    {
        _rBody.freezeRotation = true; // take manual control of rotation

        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(Vector3.forward * _rotationSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.back * _rotationSpeed * Time.deltaTime);
        }

        _rBody.freezeRotation = false; // resume physics control of rotation
    }

    private void ApplyThrust()


    {


        if (Input.GetKey(KeyCode.W))
        {
            _rBody.AddRelativeForce(Vector3.up * _force);

            if (_state == State.ALIVE && !_audioSource.isPlaying)
            {
                _audioSource.PlayOneShot(_mainEngineSFX);
            }

        }
        else
        {
            _audioSource.Stop();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // if (collision.gameObject.tag == "Friendly")
        // {
        //    print("This thing is friendly");
        // }
        // else if(collision.gameObject.tag == "Finish")
        // {
        //     print("This thing is the finish line");
        //     //go to next level
        // }
        // else
        // {
        //     Debug.Log("You have collided with an obstacle");
        // }

        if (_state != State.ALIVE) { return; }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                print("This thing is friendly");
                break;
            case "Finish":
                _state = State.TRANSCENDING;
                _audioSource.PlayOneShot(_winSFX);
                Invoke("LoadNextLevel", 1f);
                //go to next level
                break;
            default:
                _state = State.DYING;
                _audioSource.PlayOneShot(_deathSFX);
                Invoke("ResetLevel", 2f);
                break;
        }

    }//collision detection

    private void ResetLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

