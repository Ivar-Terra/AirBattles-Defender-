using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerPos;

    private void Update()
    {
        transform.position = playerPos.position - new Vector3(0,0,10);
    }
}
