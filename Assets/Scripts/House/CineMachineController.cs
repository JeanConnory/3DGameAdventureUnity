using Unity.Cinemachine;
using UnityEngine;

public class CineMachineController : MonoBehaviour
{
    private CinemachineCamera cam;
    public static CineMachineController Instance;

    private void Awake()
    {
        Instance = this;
        cam = GetComponent<CinemachineCamera>();
    }

    public void AssignPlayer()
    {
        cam.Follow = Player.Instance.transform;
    }
}
