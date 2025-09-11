using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorChange : MonoBehaviour
{
    bool originalColor;

    // Start is called before the first frame update
    void Start()
    {
        originalColor = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (originalColor)
            {
                GetComponent<Renderer>().material.color = Color.red;
                originalColor = false;
            }
            else 
            {
                GetComponent<Renderer>().material.color = new Color(100, 125, 101);
                originalColor = true;
            }
        }
    }
}
