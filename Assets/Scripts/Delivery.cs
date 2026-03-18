using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] float timeTillDestroy = 1f;
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Package") && !hasPackage) // ! = hasPackage == false
        {
            Debug.Log("E esse pacotão ai?");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject);
        }
        
        if (collision.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("INTREGUI!");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
            Destroy(collision.gameObject,timeTillDestroy);
        }
    }
}
