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
<<<<<<< Updated upstream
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
            
=======
        if (Animator == null) return;

>>>>>>> Stashed changes
        if (ToWalk && Velocity < MaxVelocity)
        {
            Velocity += Time.deltaTime * Acceleration;
        }
        else if (ToIdle && Velocity > 0)
        {
            Velocity -= Time.deltaTime * Deceleration;
        }

<<<<<<< Updated upstream
        // Vérifie que le paramètre Velocity existe avant de le modifier
=======
        // Only set the parameter if it exists in the animator controller
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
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
=======
        if (_currentAnimationHash != animationHash && Animator != null && Animator.runtimeAnimatorController != null)
>>>>>>> Stashed changes
        {
            try
            {
                _currentAnimationHash = animationHash;
                Animator.CrossFadeInFixedTime(animationHash, .5f);
            }
            catch (System.Exception e)
            {
<<<<<<< Updated upstream
                // Si l'animation n'existe pas, on utilise l'animation Movement par défaut
                Debug.LogWarning($"Animation with hash {animationHash} not found in Animator Controller ({Animator.name}). Error: {e.Message}. Using Movement animation instead.");
                try
                {
                    Animator.CrossFadeInFixedTime(_animationMovementHash, .5f);
                }
                catch
                {
                    // Si même Movement n'existe pas, on ignore silencieusement
                }
=======
                Debug.LogWarning($"Failed to play animation with hash {animationHash} on {gameObject.name}. The animation state may not exist in the Animator Controller. Error: {e.Message}");
>>>>>>> Stashed changes
            }
        }
    }
}
