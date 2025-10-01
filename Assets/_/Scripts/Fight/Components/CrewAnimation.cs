using UnityEngine;

public class CrewAnimation : MonoBehaviour
{
    [field: SerializeField] public Animator Animator { get; private set; }
    private int _currentAnimationHash;
    private int _animationMovementHash = Animator.StringToHash("Movement");
    private int _animationCollectHash = Animator.StringToHash("Collect");
    private int _animationCanonHash = Animator.StringToHash("ReloadingCanon");
    private int _velocityHash = Animator.StringToHash("Velocity");
    public float Velocity = 0;
    public float Acceleration = 2;
    public float Deceleration = 2;
    public float MaxVelocity = 1;
    public bool ToWalk;
    public bool ToIdle;

    void Update()
    {
        if (ToWalk && Velocity < MaxVelocity)
        {
            Velocity += Time.deltaTime * Acceleration;
        }
        else if (ToIdle && Velocity > 0)
        {
            Velocity -= Time.deltaTime * Deceleration;
        }

        Animator.SetFloat(_velocityHash, Velocity);
    }

    public void SwitchToWalk()
    {
        ToWalk = true;
        ToIdle = false;
        SwitchToAnimation(_animationMovementHash);
    }

    public void SwitchToIdle()
    {
        ToWalk = false;
        ToIdle = true;
        SwitchToAnimation(_animationMovementHash);
    }

    public void SwitchToTaskCollect()
    {
        ToWalk = false;
        ToIdle = false;
        SwitchToAnimation(_animationCollectHash);
    }

    public void SwitchToTaskCanon()
    {
        ToWalk = false;
        ToIdle = false;
        
        SwitchToAnimation(_animationCanonHash);
    }

    public void SwitchToAnimation(int animationHash)
    {
        if (_currentAnimationHash != animationHash)
        {
            _currentAnimationHash = animationHash;
            Animator.CrossFadeInFixedTime(animationHash, .5f);
        }
    }
}