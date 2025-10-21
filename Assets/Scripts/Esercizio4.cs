using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio4 : MonoBehaviour
{
    public int StartingNumber;

    // Start is called before the first frame update
    void Start()
    {
        int SNsucc = StartingNumber + 1;
        int SNsucc2 = SNsucc + 1;


        Debug.Log("numero di partenza =" + StartingNumber);
        Debug.Log("numero +1 =" + SNsucc);
        Debug.Log("numero +2 =" + SNsucc2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
