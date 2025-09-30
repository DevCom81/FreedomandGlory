using System.Linq;
using Fight;
using UnityEngine;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero; //-1 to 1 on both axes

    [field: SerializeField] public Vector2 MinRotation { get; private set; }
    [field: SerializeField] public Vector2 MaxRotation { get; private set; }
    private Vector2 _initialRotation;

    [SerializeField] private Transform _horizontalPivot;
    [SerializeField] private Transform _verticalPivot;
    [field: SerializeField] public Transform ShootingPoint { get; private set; }
    [field: SerializeField] public GameObject VFXFire { get; private set; }

    private ZoneComponent[] _enemyZones;

    public float ShootingSpeed => SystemGameManager.GameData.CanonBallInitSpeed;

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
        VFXFire.SetActive(false);
    }

    public void Fire()
    {
        VFXFire.SetActive(false);
        Vector3 boxHalfExtents = new Vector3(0.05f, 10f, 0.5f);
        Vector3 boxCenter = _horizontalPivot.position;
        Vector3 direction = _horizontalPivot.forward;

        // RaycastHit hit;
        // ZoneComponent shootingZone = null;

        // if (Physics.BoxCast(boxCenter, boxHalfExtents, direction, out hit, _horizontalPivot.rotation, 100f))
        // {
        //     shootingZone = _enemyZones.FirstOrDefault(e => e.ZoneCollider == hit.collider);
        // }

        // if (!shootingZone)
        // {
        //     return;
        // }

        ZoneComponent shootingZone = _enemyZones[Random.Range(0, _enemyZones.Length)];

        BoatOponent.DecreaseHitPoints(SystemGameManager.GameData.DammageCanonTask);

        shootingZone.Zone.Impact(SystemGameManager.GameData.DataIncidents);
        VFXFire.SetActive(true);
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