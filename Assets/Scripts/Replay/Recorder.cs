
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recorder : MonoBehaviour
{
    
    [Header("Clone Lifetime")]
    //public int maxClones = 10;
    public float baseTime = 10f; // the main one
    public float TimeDifference = 0.25f;
    private float cloneBaseBonus = 0f; // 0.5 would look too bad maybe


    [Header("Prefab to instantiate")]
    [SerializeField] private GameObject replayObjectPrefab;
    public Timer timer;
    
    
    
 public Queue<ReplayData> recordingQueue { get; private set;}
 private List<Recording> recordings;
 private bool isDoingReplay = true;
 [Header("Turn settings")]
 public float deathAnimDuration = 0.6f;
public float turnDuration = 10f;
public float lifetimeStep = 0.5f;
public int maxRecordings = 10;

private bool isRecording = true;
private bool playbackStarted;
private readonly List<ActiveClone> activeClones = new List<ActiveClone>();

private class ActiveClone
{
    public Recording recording;
    public float lifetime;
    public float age;
    public bool dying;
    public float deathTimer;
}
 private void Awake()
    {
        recordingQueue = new Queue<ReplayData>();
        recordings = new List<Recording>();
    }
    public void AddCloneBonus(float seconds)
{
    cloneBaseBonus += seconds;
}
    private void Start()
    {
        GameManager.Instance.onGoalReached += OnGoalReached;
        GameManager.Instance.onRestartLevel += OnRestartLevel;
    }
    private void OnDestroy()
    {
        GameManager.Instance.onGoalReached -= OnGoalReached;
        GameManager.Instance.onRestartLevel -= OnRestartLevel;
    }
    
    private void OnGoalReached()
{
    isRecording = false;
    ArchiveTurn();
}
private void ClearActiveClones()
{
    foreach (ActiveClone c in activeClones)
        c.recording.DestroyReplayObjectIfExists();
    activeClones.Clear();
}

private void ArchiveTurn()
{
    if (recordingQueue.Count > 0)
    {
        recordings.Insert(0, new Recording(new Queue<ReplayData>(recordingQueue)));

        while (recordings.Count > maxRecordings)
            recordings.RemoveAt(recordings.Count - 1);
    }
    recordingQueue.Clear();
}

private void SpawnClones()
{
    for (int i = 0; i < recordings.Count; i++)
    {
        Recording rec = recordings[i];
        rec.InstantiateReplayObject(replayObjectPrefab);
        rec.RestartFromBeginning();

        activeClones.Add(new ActiveClone
        {
            recording = rec,
            lifetime = turnDuration + cloneBaseBonus - lifetimeStep * (i + 1)
        });
    }
}
    private void OnRestartLevel()
{
    recordingQueue.Clear();
    isRecording = true;
    playbackStarted = false;
    ClearActiveClones();
    SpawnClones();
}

    public void RecordReplayFrame(ReplayData data)
    {
        if (!isDoingReplay)
        {
            return;
        }
       recordingQueue.Enqueue(data);
    }
    private void StartReplay()
    {
        isDoingReplay = true;
        AddRecording();
        //Instantiate Object
        foreach(Recording recording in recordings)
        {
            recording.InstantiateReplayObject(replayObjectPrefab);
        }
        
        //TODO - INSTANTIATE AND CHANGE CAMERA TARGET 
    }
    private void RestartReplay()
    {
        isDoingReplay = true;
        foreach(Recording recording in recordings)
        {
            recording.RestartFromBeginning();
        }
        
        //TODO - restart queued data from beginning
    }
    public void Reset()
    {
        recordingQueue.Clear();
    ClearActiveClones();
    recordings.Clear();
    cloneBaseBonus = 0f;;
    }
    public void StartNewRecording()
    {
        AddRecording();
    }
    private void AddRecording()
    {
        recordings.Add(new Recording(recordingQueue));
        //reset current recording queue
        recordingQueue.Clear();
    }
    private void FixedUpdate()
    {
        bool turnRunning = timer == null || timer.isStarted;
    if (turnRunning) playbackStarted = true;
    if (!playbackStarted) return;

    for (int i = activeClones.Count - 1; i >= 0; i--)
    {
        ActiveClone c = activeClones[i];
        if (c.dying)
        {
            c.deathTimer += Time.fixedDeltaTime;
            if (c.deathTimer >= deathAnimDuration)
        {
            c.recording.DestroyReplayObjectIfExists();
            activeClones.RemoveAt(i);
        }
        continue;
        }
        

        c.age += Time.fixedDeltaTime;
    c.recording.PlayNextFrame();
    if (c.age >= c.lifetime)
    {
        c.dying = true;
        c.recording.TriggerDeath();
    }
    }

        
    }
    
}
