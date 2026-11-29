using UnityEngine;

public class Clock : MonoBehaviour
{
    public float timeBonus = 3f; 

    private SpriteRenderer sr;
    private Collider2D col;
    private bool collected;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player"))
        {
            return;
        } 

        playerMovement pm = other.GetComponentInParent<playerMovement>();
        if (pm == null)
        {
            return;
        }

        if (pm.timer != null)
        {
            pm.timer.AddTime(timeBonus);
        }

        Recorder rec = pm.GetComponent<Recorder>();
        if (rec != null)
        {
            rec.AddCloneBonus(timeBonus);
        }

        collected = true;
        if (sr != null) 
        {
            sr.enabled = false;
        }
        if (col != null)
        {
            col.enabled = false;
        }
    }
}
