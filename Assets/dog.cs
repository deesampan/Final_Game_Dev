using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dog : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z <= -16)
        {
            Destroy(gameObject);
        }   
    }
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.transform.name);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "dog_cw(Clone)") { return; }
        Destroy(other.gameObject);
    }
}
