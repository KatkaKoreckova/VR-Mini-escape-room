using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int PoisonsCombined { get; set; } = 0;

    void Start()
    {
        
    }

    void Update()
    {
        if (PoisonsCombined == 2)
        {
            SceneManager.LoadScene("Win");
        }
    }
}
