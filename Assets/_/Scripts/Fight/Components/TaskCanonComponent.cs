using Fight;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class TaskCanonComponent : TaskComponent
{
    public Vector2 ShootDirection { get; private set; } = Vector2.zero; //-1 to 1 on both axes
    
    [field: SerializeField] public Vector2 RotationAmount { get; private set; } = new(30f, 10f);
    private Vector2 _initialRotation;
    
    [SerializeField] private Transform _yPivot;
    [SerializeField] private Transform _xPivot;
    
    [SerializeField] private Slider _verticalSlider;
    [SerializeField] private Slider _horizontalSlider;
    
    
    public override void Initialize(Task task, Second second, SystemGameManager gameManager, Boat boat)
    {
        base.Initialize(task, second, gameManager, boat);
        task.OnTaskCompleted += Fire;
        _initialRotation.y = _yPivot.localEulerAngles.y;
        _initialRotation.x = _xPivot.localEulerAngles.x;
        _verticalSlider.onValueChanged.AddListener(OnShootDirectionXChanged);
        _horizontalSlider.onValueChanged.AddListener(OnShootDirectionYChanged);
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