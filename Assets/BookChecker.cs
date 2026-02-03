using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BookChecker : MonoBehaviour
{
    public GameObject text;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Key")
        {
            text.GetComponent<Text>().text = "Tam, kde sú všetci traja, no aj tam kde jeden chýba, vždy vysokého ber.";
        }
    }

    public void OnTriggerExit(Collider other)
    {
        text.GetComponent<Text>().text = "";
    }
}
