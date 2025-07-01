using Fight;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero; //-1 to 1 on both axes
    
    [SerializeField] private Slider _verticalSlider;
    [SerializeField] private Slider _horizontalSlider;
    
    private Vector2 _initialRotation;
    [SerializeField] private Transform _yPivot;
    [SerializeField] private Transform _xPivot;
    
    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.OnTaskCompleted += Fire;
        _initialRotation.x = _xPivot.localEulerAngles.x;
        _initialRotation.y = _yPivot.localEulerAngles.y;
        _verticalSlider.onValueChanged.AddListener(OnShootDirectionYChanged);
        _horizontalSlider.onValueChanged.AddListener(OnShootDirectionXChanged);
    }

    public void Fire(Task task)
    {
        BoatOponent.DecreaseHitPoints(SystemGameManager.GameData.DammageCanonTask);
        Zone[] zones = BoatOponent.Zones;
        Zone zone = zones[Random.Range(0, zones.Length)];
        zone.Impact(SystemGameManager.GameData.DataIncidents);
    }
    
    public void OnShootDirectionYChanged(float value)
    {
        ShootDirection = new Vector2(ShootDirection.x, value);
    }
    
    public void OnShootDirectionXChanged(float value)
    {
        ShootDirection = new Vector2(value, ShootDirection.y);
    }
}