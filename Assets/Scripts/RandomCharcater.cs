using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomCharcater : MonoBehaviour
{
    public Image charactersprite;
    public Sprite[] chsprites;
    // Start is called before the first frame update
    void Start()
    {
         charactersprite.sprite  = chsprites[Random.Range(0,chsprites.Length)];
    }

    
}
