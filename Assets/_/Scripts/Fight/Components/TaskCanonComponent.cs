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

    private ZoneComponent[] _enemyZones;
    
    
    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.TaskCompleted += Fire;
        _initialRotation.y = _horizontalPivot.localEulerAngles.y;
        _initialRotation.x = _verticalPivot.localEulerAngles.x;

        _enemyZones = gameManager.GetManager<BoatsManager>().ZonesEnemy;
    }

    public void Fire(Task task)
    {
        Vector3 boxHalfExtents = new Vector3(0.05f, 10f, 0.5f);
        Vector3 boxCenter = _horizontalPivot.position;
        Vector3 direction = _horizontalPivot.forward;

        RaycastHit hit;
        ZoneComponent shootingZone = null;

        if (Physics.BoxCast(boxCenter, boxHalfExtents, direction, out hit, _horizontalPivot.rotation, 100f))
        {
            shootingZone = _enemyZones.FirstOrDefault(e => e.ZoneCollider == hit.collider);
        }
        
        if (!shootingZone)
        {
            return;
        }
        
        BoatOponent.DecreaseHitPoints(SystemGameManager.GameData.DammageCanonTask);
        
        shootingZone.Zone.Impact(SystemGameManager.GameData.DataIncidents);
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
        float targetY = 0;
        float targetX = 0;
        if (ShootDirection.y >= 0)
        {
            targetY = Mathf.Lerp(_initialRotation.y, _initialRotation.y + MaxRotation.y, Mathf.Abs(ShootDirection.y) / 1);
        }
        else
        {
            targetY = Mathf.Lerp(_initialRotation.y, _initialRotation.y + MinRotation.y, Mathf.Abs(ShootDirection.y) / 1);
        }
        
        if (ShootDirection.x >= 0)
        {
            targetX = Mathf.Lerp(_initialRotation.x, _initialRotation.x + MaxRotation.x, Mathf.Abs(ShootDirection.x) / 1);
        }
        else
        {
            targetX = Mathf.Lerp(_initialRotation.x, _initialRotation.x + MinRotation.x, Mathf.Abs(ShootDirection.x) / 1);
        }
        
        _horizontalPivot.localEulerAngles = Vector3.up * targetY;
        _verticalPivot.localEulerAngles = Vector3.right * targetX;
    }
}