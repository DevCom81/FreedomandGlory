using UnityEngine;

public class CameraManager : SystemManager
{
    public Camera Camera;
    public GameObject AnchorCamera;

    public override void Initialize(SystemGameManager gameManager)
    {
        base.Initialize(gameManager);

        Camera.transform.parent = AnchorCamera.transform;
    }
}
