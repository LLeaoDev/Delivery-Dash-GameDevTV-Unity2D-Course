using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 125f;
    [SerializeField] float currentSpeed = 6f;
    [SerializeField] float speedBoost = 9f;
    [SerializeField] float regularSpeed = 6f;
    [SerializeField] TMP_Text boostText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("SpeedBoost"))
        {
            currentSpeed = speedBoost;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D bump)
    {
        if(bump.collider.CompareTag("Enviroment Collision"))
        {
            currentSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float steer = 0f;
        float move = 0f;

        if (Keyboard.current.wKey.isPressed) // Go foward
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed) // Go Backward
        {
            move = -0.4f; //slower than forward
        }
        if (Keyboard.current.aKey.isPressed && (Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed)) // can only turn left if u going foward or backward
        {
            steer = 2f;
        }
        else if (Keyboard.current.dKey.isPressed && (Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed)) // ^^ right ^^ ^^ ^^ ^^
        {
            steer = -2f;
        }
        
        
        float moveAmount = move * currentSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);

    }
}
