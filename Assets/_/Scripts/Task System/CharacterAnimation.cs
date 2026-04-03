using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    [field: SerializeField] public Animator Animator { get; private set; }
    private int _currentAnimationHash;
    private int _animationMovementHash = Animator.StringToHash("Movement");
    private int _animationCollectHash = Animator.StringToHash("Collect");
    private int _animationRepairHash = Animator.StringToHash("Repair");
    private int _animationWaterHash = Animator.StringToHash("Water");
    private int _animationCanonHash = Animator.StringToHash("ReloadingCanon");
    private int _animationPumpHash = Animator.StringToHash("Pump");
    private int _animationRudderHash = Animator.StringToHash("Rudder");
    private int _velocityHash = Animator.StringToHash("Velocity");
    public float Velocity = 0;
    public float Acceleration = 2;
    public float Deceleration = 2;
    public float MaxVelocity = 1;
    public bool ToWalk;
    public bool ToIdle;

    [Header("Instantiate Object")]
    [SerializeField] private GameObject waterBucket;

    private GameObject heldObject;

    void Update()
    {
        // ============================================================================================
        // MODIFICATION : Ajout de vérifications pour éviter les erreurs d'animation
        // ============================================================================================
        // UTILITÉ : Ces vérifications empêchent l'erreur "Parameter 'Hash X' does not exist" qui
        //           se produisait quand l'Animator Controller n'avait pas tous les paramètres requis.
        //           Cela rend le système plus robuste et évite les crashes si un Animator est
        //           mal configuré ou incomplet.
        // ============================================================================================
        if (Animator == null || !Animator.isActiveAndEnabled)
            return;
            
        if (ToWalk && Velocity < MaxVelocity)
        {
            Velocity += Time.deltaTime * Acceleration;
        }
        else if (ToIdle && Velocity > 0)
        {
            Velocity -= Time.deltaTime * Deceleration;
        }

        // Vérifie que le paramètre Velocity existe avant de le modifier
        if (Animator.parameters != null)
        {
            foreach (AnimatorControllerParameter param in Animator.parameters)
            {
                if (param.nameHash == _velocityHash)
                {
                    Animator.SetFloat(_velocityHash, Velocity);
                    break;
                }
            }
        }
    }

    public void PlayActionAnimation(ObjectAction action)
    {
        switch (action)
        {
            case ObjectAction.PickCannonball:
            case ObjectAction.PickPlank:
            case ObjectAction.PickWater:
                SwitchToTaskCollect();
                break;
            case ObjectAction.LoadCannon:
                SwitchToTaskCanon();
                break;
            case ObjectAction.RepairShip:
                SwitchToTaskRepair();
                break;
            case ObjectAction.ExtinguishFire:
                SwitchToTaskWater();
                break;
            case ObjectAction.PumpWater:
                SwitchToTaskPump();
                break;
            case ObjectAction.UseRudder:
                SwitchToTaskRudder();
                break;
            default:
                SwitchToIdle();
                break;
        }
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

    public void SwitchToTaskCanon(float speed = 1f)
    {
        ToWalk = false;
        ToIdle = false;
        
        Debug.Log(speed);
        SwitchToAnimation(_animationCanonHash, speed);
    }

    public void SwitchToTaskRepair(float speed = 1f)
    {
        ToWalk = false;
        ToIdle = false;

        SwitchToAnimation(_animationRepairHash, speed);
    }

    public void SwitchToTaskWater(float speed = 1f)
    {
        ToWalk = false;
        ToIdle = false;

        SwitchToAnimation(_animationWaterHash, speed);
    }

    public void SwitchToTaskPump(float speed = 1f)
    {
        ToWalk = false;
        ToIdle = false;

        SwitchToAnimation(_animationPumpHash, speed);
    }

    public void SwitchToTaskRudder(float speed = 1f)
    {
        ToWalk = false;
        ToIdle = false;

        SwitchToAnimation(_animationRudderHash, speed);
    }

    public void InstantiateWaterBucket()
    {
        if (waterBucket != null && heldObject == null)
        {
            heldObject = Instantiate(waterBucket, transform);
            heldObject.transform.localPosition = Vector3.zero;
            heldObject.transform.localRotation = Quaternion.identity;
        }
    }

    public void DestroyHeldObject()
    {
        if (heldObject != null)
        {
            Destroy(heldObject);
            heldObject = null;
        }
    }

    public void SwitchToAnimation(int animationHash, float speed = 1f)
    {
        // ============================================================================================
        // MODIFICATION : Ajout de protection contre les erreurs d'animation manquantes
        // ============================================================================================
        // UTILITÉ : Le try-catch empêche l'erreur "Parameter 'Hash X' does not exist" qui se
        //           produisait quand une animation n'existait pas dans l'Animator Controller.
        //           Si l'animation demandée n'existe pas, le système utilise l'animation "Movement"
        //           par défaut, permettant au jeu de continuer sans planter.
        // ============================================================================================
        if (Animator == null || !Animator.isActiveAndEnabled)
            return;
            
        if (_currentAnimationHash != animationHash && Animator.runtimeAnimatorController != null)
        {
            try
            {
                _currentAnimationHash = animationHash;
                Animator.CrossFadeInFixedTime(animationHash, .5f);
                Animator.speed = speed;
            }
            catch (System.Exception e)
            {
                // Si l'animation n'existe pas, on utilise l'animation Movement par défaut
                Debug.LogWarning($"Animation with hash {animationHash} not found in Animator Controller ({Animator.name}). Error: {e.Message}. Using Movement animation instead.");
                try
                {
                    Animator.CrossFadeInFixedTime(_animationMovementHash, .5f);
                    ToIdle = true;
                    ToWalk = false;
                }
                catch
                {
                    // Si même Movement n'existe pas, on ignore silencieusement
                }
            }
        }
    }
}
