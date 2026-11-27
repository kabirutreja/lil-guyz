
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Animator anim;
    // Start is called before the first frame update
    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("pr");
        anim.SetBool("Pressed",true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        anim.SetBool("Pressed",false);
    }
}
