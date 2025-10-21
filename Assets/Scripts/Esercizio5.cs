using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio5 : MonoBehaviour
{

    public int StartingNumber;

    // Start is called before the first frame update
    void Start()
    {
        int SNprec = StartingNumber - 1;
        int SNprec2 = SNprec - 1;

        Debug.Log("numero di partenza =" + StartingNumber);
        Debug.Log("numero -1 =" + SNprec);
        Debug.Log("numero -2 =" + SNprec2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
