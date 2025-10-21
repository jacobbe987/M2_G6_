using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio7 : MonoBehaviour
{

    public int x, y;

    // Start is called before the first frame update
    void Start()
    {

        if (x > y)
        {
            Debug.Log("y =" + y);
        }
        else if (y > x)
        {
            Debug.Log("x =" + x);
        }
        else if (x == y)
        {
            Debug.Log("le variabili sono uguali");
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
