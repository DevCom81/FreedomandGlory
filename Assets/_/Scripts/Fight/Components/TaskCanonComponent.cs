using System.Collections.Generic;
using System.Linq;
using Fight;
using UnityEngine;
using UnityEngine.UI;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero; //-1 to 1 on both axes
    
    [field: SerializeField] public Vector2 RotationAmount { get; private set; } = new(30f, 10f);
    private Vector2 _initialRotation;
    
    [SerializeField] private Transform _yPivot;
    [SerializeField] private Transform _xPivot;
    
    [SerializeField] private Slider _verticalSlider;
    [SerializeField] private Slider _horizontalSlider;

    private HashSet<ZoneComponent> _enemyZones = new();
    
    
    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.OnTaskCompleted += Fire;
        _initialRotation.y = _yPivot.localEulerAngles.y;
        _initialRotation.x = _xPivot.localEulerAngles.x;
        _verticalSlider.onValueChanged.AddListener(OnShootDirectionXChanged);
        _horizontalSlider.onValueChanged.AddListener(OnShootDirectionYChanged);
        
        foreach (var enemyZoneComponent in gameManager.GetManager<BoatsManager>().ZonesEnemy)
        {
            _enemyZones.Add(enemyZoneComponent);
        }
    }

    public void Fire(Task task)
    {
        Vector3 boxHalfExtents = new Vector3(0.05f, 10f, 0.5f);
        Vector3 boxCenter = _yPivot.position;
        Vector3 direction = _yPivot.forward;

        RaycastHit hit;
        ZoneComponent shootingZone = null;

        if (Physics.BoxCast(boxCenter, boxHalfExtents, direction, out hit, _yPivot.rotation, 100f))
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
    
    public void OnShootDirectionYChanged(float value)
    {
        ShootDirection = new Vector2(ShootDirection.x, value);
        UpdateModelRotation();
    }
    
    public void OnShootDirectionXChanged(float value)
    {
        ShootDirection = new Vector2(value, ShootDirection.y);
        UpdateModelRotation();
    }

    private void UpdateModelRotation()
    {
        _yPivot.localEulerAngles = Vector3.up * (_initialRotation.y + ShootDirection.y * RotationAmount.y);
        _xPivot.localEulerAngles = Vector3.right * (_initialRotation.x + ShootDirection.x * RotationAmount.x);
    }
}