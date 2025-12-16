using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public Transform spawnPoint;
    public bool assignCinemachineTarget;
    public string spawnId;
    public FadeController fadePrefab;

    private void Start()
    {
        if(SpawnManager.spawnId == spawnId)
        {
            FadeController fade = Instantiate(fadePrefab);
            fade.fadeIn = true;
            Destroy(fade, 2f);
            Player.Instance.GetComponent<CharacterController>().enabled = false;
            SpawnManager.spawnPosition = spawnPoint.position;
            Player.Instance.transform.position = SpawnManager.spawnPosition;
            Player.Instance.GetComponent<CharacterController>().enabled = true;

            if (assignCinemachineTarget)
            {
                CineMachineController.Instance.AssignPlayer();
            }
        }        
    }
}
