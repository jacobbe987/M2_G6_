using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio8 : MonoBehaviour
{

    public int votoN;

    // Start is called before the first frame update
    void Start()
    {
        if (votoN == 10)
        {
            Debug.Log("A+");
        }
        else if (votoN == 9)
        {
            Debug.Log("A");
        }
        else if (votoN == 8 || votoN == 7)
        {
            Debug.Log("B");
        }
        else if (votoN == 6)
        {
            Debug.Log("C");
        }
        else if (votoN == 5)
        {
            Debug.Log("D");
        }
        else if (0 >= votoN || votoN <= 4 )
        {
            Debug.Log("F");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
