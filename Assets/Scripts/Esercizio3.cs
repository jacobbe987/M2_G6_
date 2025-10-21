using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio3 : MonoBehaviour
{

    public int num;
    // Start is called before the first frame update
    void Start()
    {
        int x = num / 2;

        if (x*2 == num)
        {
            Debug.Log("Pari");
        }

        else
        {
            Debug.Log("Dispari");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
