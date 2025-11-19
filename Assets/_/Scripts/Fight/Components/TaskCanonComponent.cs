using System.Linq;
using Fight;
using UnityEngine;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero;

    [field: SerializeField] public Vector2 MinRotation { get; private set; }
    [field: SerializeField] public Vector2 MaxRotation { get; private set; }
    private Vector2 _initialRotation;

    [SerializeField] private Transform _horizontalPivot;
    [SerializeField] private Transform _verticalPivot;
    [field: SerializeField] public Transform ShootingPoint { get; private set; }
    [field: SerializeField] public GameObject VFXFire { get; private set; }

    private ZoneComponent[] _enemyZones;

    public float ShootingSpeed => SystemGameManager.GameData.CanonBallInitSpeed;

    [SerializeField] private float _damage = 10f;
    public float FixedDamage => _damage;

    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Fight.Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.TaskCompleted += Fire;

        _initialRotation.y = _horizontalPivot.localEulerAngles.y;
        _initialRotation.x = _verticalPivot.localEulerAngles.x;
        float shootDirY = 2f * (_initialRotation.y - (_initialRotation.y + MinRotation.y)) / (MaxRotation.y - MinRotation.y) - 1f;
        float shootDirX = 2f * (_initialRotation.x - (_initialRotation.x + MinRotation.x)) / (MaxRotation.x - MinRotation.x) - 1f;
        ShootDirection = new Vector2(shootDirX, shootDirY);
        UpdateModelRotation();

        if (boat == gameManager.GameState.BoatPlayer)
            _enemyZones = gameManager.GetManager<BoatsManager>().BoatComponentPlayer.ZoneComponents;
        else
            _enemyZones = gameManager.GetManager<BoatsManager>().BoatComponentEnemy.ZoneComponents;

        if (VFXFire) VFXFire.SetActive(false);
    }

    public void Fire()
    {
        if (VFXFire) VFXFire.SetActive(false);

        var boatsManager = SystemGameManager.GetManager<BoatsManager>();
        Fight.Boat enemyBoat = BoatOponent;
        if (enemyBoat == null && boatsManager != null)
        {
            if (SystemGameManager.GameState.BoatPlayer != null && SystemGameManager.GameState.BoatEnnemy != null)
            {
                bool isPlayerSide = _enemyZones == boatsManager.BoatComponentEnemy.ZoneComponents;
                enemyBoat = isPlayerSide ? SystemGameManager.GameState.BoatPlayer : SystemGameManager.GameState.BoatEnnemy;
            }
        }

        if (enemyBoat == null)
        {
            Debug.LogWarning("[TaskCanonComponent] Aucun bateau adverse trouvé, aucun dégât appliqué.");
            return;
        }

        if (_enemyZones == null || _enemyZones.Length == 0)
        {
            Debug.LogWarning("[TaskCanonComponent] _enemyZones vide, dégâts tout de même appliqués.");
        }

        ZoneComponent shootingZone = null;

        if (_enemyZones != null && _enemyZones.Length > 0)
        {
            Vector3 boxHalfExtents = new Vector3(0.25f, 1.5f, 0.25f);
            Vector3 boxCenter = _horizontalPivot.position;
            Vector3 direction = _horizontalPivot.forward;
            float maxDistance = 200f;

            if (Physics.BoxCast(boxCenter, boxHalfExtents, direction, out var hit, _horizontalPivot.rotation, maxDistance))
            {
                shootingZone = _enemyZones.FirstOrDefault(e => e.ZoneCollider == hit.collider);
            }

            if (!shootingZone)
            {
                shootingZone = _enemyZones[Random.Range(0, _enemyZones.Length)];
            }
        }

        enemyBoat.DecreaseHitPoints(_damage);

        if (shootingZone && shootingZone.Zone != null)
        {
            shootingZone.Zone.Impact(SystemGameManager.GameData.DataIncidents);
        }

        if (VFXFire) VFXFire.SetActive(true);
    }

    public void OnShootDirectionHorizontalChanged(float value)
    {
        ShootDirection = new Vector2(ShootDirection.x, value);
        UpdateModelRotation();
    }

    public void OnShootDirectionVerticalChanged(float value)
    {
        ShootDirection = new Vector2(value, ShootDirection.y);
        UpdateModelRotation();
    }

    private void UpdateModelRotation()
    {
        float targetY = Mathf.LerpUnclamped(_initialRotation.y + MinRotation.y, _initialRotation.y + MaxRotation.y, (ShootDirection.y + 1f) / 2f);
        float targetX = Mathf.LerpUnclamped(_initialRotation.x + MinRotation.x, _initialRotation.x + MaxRotation.x, (ShootDirection.x + 1f) / 2f);

        _horizontalPivot.localEulerAngles = Vector3.up * targetY;
        _verticalPivot.localEulerAngles = Vector3.right * targetX;
    }
}