
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recording 
{
   public ReplayObject replayObject{ get; private set;}
   private Queue<ReplayData> originalQueue;
   private Queue<ReplayData> replayQueue;
   public Recording(Queue<ReplayData> recordingQueue)
    {
        this.originalQueue = new Queue<ReplayData>(recordingQueue);
        this.replayQueue = new Queue<ReplayData>(recordingQueue);
    }
    public void RestartFromBeginning()
    {
        this.replayQueue = new Queue<ReplayData>(originalQueue);
    }

    public bool PlayNextFrame()
    {
        if (replayObject == null || replayQueue.Count == 0)
        {
           
            return false;
            
        }
        
            ReplayData data = replayQueue.Dequeue();
            replayObject.SetDataForFrame(data);
        
        return true;
    }
    public void TriggerDeath()
{
    if (replayObject == null) return;

    Animator anim = replayObject.GetComponentInChildren<Animator>();
    if (anim != null)
    {
        anim.SetFloat("Speed", 0f);
        anim.SetTrigger("Dead");
    }
}
    public void InstantiateReplayObject(GameObject replayObjectPrefab)
    {
        Vector3 spawnPos = replayQueue.Count > 0 ? replayQueue.Peek().position : Vector3.zero;
        replayObject = Object.Instantiate(replayObjectPrefab, spawnPos,Quaternion.identity).GetComponent<ReplayObject>();
    }
    public void DestroyReplayObjectIfExists()
    {
        if (replayObject != null)
        {
            Object.Destroy(replayObject.gameObject);
        }
    }
}
