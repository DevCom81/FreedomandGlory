using UnityEngine;

public class DebugDamageInput : MonoBehaviour
{
    [SerializeField] private int damageDealed = 50;

    private void Update()
    {
        if (BoatStateManager.Instance == null)
            return;


        if (Input.GetKey(KeyCode.Keypad1))
        {
            BoatStateManager.Instance.Damage(
                BoatSide.Player,
                Mathf.RoundToInt(damageDealed)
            );
        }

        if (Input.GetKey(KeyCode.Keypad2))
        {
            BoatStateManager.Instance.Damage(
                BoatSide.Enemy,
                Mathf.RoundToInt(damageDealed)
            );
        }
    }
}
