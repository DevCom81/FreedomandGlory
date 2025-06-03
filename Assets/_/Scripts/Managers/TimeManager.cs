using System;
using UnityEngine;

public class TimeManager : SystemManager
{
    public event Action<float> OnTimeUpdated;
    public float CurrentTime { get; private set; }
    public bool Progressing { get; private set; }

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);
        StartTime();
    }

    public void StartTime()
    {
        CurrentTime = 0;
        Progressing = true;
    }

    public void Pause()
    {
        Progressing = false;
    }

    public void UnPause()
    {
        Progressing = true;
    }

    public void Update()
    {
        if (Progressing)
        {
            CurrentTime += Time.deltaTime;
            OnTimeUpdated?.Invoke(Time.deltaTime);
        }
    }
}
