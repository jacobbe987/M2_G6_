using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Esercizio2 : MonoBehaviour
{
    public int n1, n2, n3, n4;

    // Start is called before the first frame update
    void Start()
    {
        int somma = n1 + n2 + n3 + n4;
        int moltiplicazione = n1 * n2 * n3 * n4;
        int media = (n1 + n2 + n3 + n4)/4;

        Debug.Log("somma =" + somma);
        Debug.Log("moltiplicazione =" + moltiplicazione);
        Debug.Log("media =" + media);
    }


     // Update is called once per frame
    void Update()
    {
        
    }
}
