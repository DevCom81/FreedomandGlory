using System.Collections;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    [Header("References")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform target;

    [Header("Parametres tir")]
    public float muzzleSpeed = 25f;
    public int trajectorySteps = 40;
    public float trajectoryTimeStep = 0.05f;

    [Header("Projectile")]
    [SerializeField] private float impactRadius = 0.6f;
    [SerializeField] private float projectileLifetime = 10f;

    [Header("VFX")]
    [SerializeField] private GameObject muzzleVfxPrefab;
    [SerializeField] private float vfxAutoDestroy = 3f;

    private Coroutine _vfxDisableRoutine;

    private void Awake()
    {
        if (muzzleVfxPrefab != null && muzzleVfxPrefab.scene.IsValid())
        {
            muzzleVfxPrefab.SetActive(false);
        }
    }

    // Method to fire the cannon
    public void Fire()
    {
        Debug.Log("Tir du canon");

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = projectile.AddComponent<Rigidbody>();
        }

        Cannonball cannonball = projectile.GetComponent<Cannonball>();
        if (cannonball == null) cannonball = projectile.AddComponent<Cannonball>();
        cannonball.target = target;
        cannonball.hitRadius = impactRadius;
        cannonball.maxLifetime = projectileLifetime;

        Vector3 velocity;
        // Calculate the initial velocity needed to hit the target
        if (target != null)
        {
            if (!TryComputeBallisticVelocity(firePoint.position, target.position, muzzleSpeed, Physics.gravity.y, out velocity))
            {
                velocity = (firePoint.forward + Vector3.up * 0.1f).normalized * muzzleSpeed;
            }
        }
        else
        {
            velocity = (Quaternion.AngleAxis(45f, firePoint.right) * firePoint.forward).normalized * muzzleSpeed;
        }

        rb.velocity = velocity;

        PlayMuzzleVFX();
    }

    // Computes the initial velocity required to hit a target at a given position
    private bool TryComputeBallisticVelocity(Vector3 origin, Vector3 targetPos, float speed, float gravityY, out Vector3 result)
    {
        result = Vector3.zero;
        Vector3 diff = targetPos - origin;
        Vector3 diffXZ = new Vector3(diff.x, 0f, diff.z);
        float distXZ = diffXZ.magnitude;
        float height = diff.y;
        float g = -gravityY;

        if (distXZ < 0.01f)
            return false;

        float v2 = speed * speed;
        float insideSqrt = v2 * v2 - g * (g * distXZ * distXZ + 2f * height * v2);

        if (insideSqrt < 0f)
            return false;

        float sqrt = Mathf.Sqrt(insideSqrt);

        float tanTheta = (v2 - sqrt) / (g * distXZ);
        float theta = Mathf.Atan(tanTheta);

        float cos = Mathf.Cos(theta);
        float sin = Mathf.Sin(theta);

        Vector3 dirXZ = diffXZ.normalized;
        result = dirXZ * (speed * cos) + Vector3.up * (speed * sin);
        return true;
    }

    // Plays the muzzle VFX at the fire point
    private void PlayMuzzleVFX()
    {
        if (muzzleVfxPrefab == null || firePoint == null) return;

        // If the VFX prefab is already in the scene, reuse it
        if (muzzleVfxPrefab.scene.IsValid())
        {
            muzzleVfxPrefab.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);

            if (_vfxDisableRoutine != null) StopCoroutine(_vfxDisableRoutine);

            muzzleVfxPrefab.SetActive(true);

            var systems = muzzleVfxPrefab.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems)
            {
                ps.Clear(true);
                ps.Play(true);
            }

            _vfxDisableRoutine = StartCoroutine(DisableVfxAfter(vfxAutoDestroy));
        }
        else
        {
            // Instantiate a new VFX prefab
            var go = Instantiate(muzzleVfxPrefab, firePoint.position, firePoint.rotation, transform);
            var systems = go.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in systems) ps.Play(true);
            Destroy(go, vfxAutoDestroy);
        }
    }

    // Coroutine to disable the VFX after a delay
    private IEnumerator DisableVfxAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (muzzleVfxPrefab != null && muzzleVfxPrefab.scene.IsValid())
        {
            muzzleVfxPrefab.SetActive(false);
        }
        _vfxDisableRoutine = null;
    }
}
