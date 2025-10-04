using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnManager : MonoBehaviour
{
    public GameObject[] animals;
    public GameObject ball;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spawnball", 2, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
    }
    void spawnAnimal()
    {
        int animalIndex = Random.Range(0, animals.Length);
        Vector3 spawnpos = new Vector3(Random.Range(-10f, 10f), 0, 32);
        Instantiate(animals[animalIndex], spawnpos, animals[animalIndex].transform.rotation);
    }
    void spawnball()
    {
        Vector3 spawnpos = new Vector3(0.35f, 22, Random.Range(-8f, 21f));
        Instantiate(ball, spawnpos, ball.transform.rotation);
    }
}

