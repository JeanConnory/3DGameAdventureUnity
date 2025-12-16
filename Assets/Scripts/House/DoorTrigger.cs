using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    public string houseSceneName;

    private bool isPlayerNearby;

    public string targetSpawnId;

    public FadeController fadePrefab;

    private void Update()
    {
        if(isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            LoadHouseScene();
            isPlayerNearby = false;
        }
    }

    //é chamado uma vez ao enconstar no colisor
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    //é chamado uma vez ao sair do colisor
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }

    void LoadHouseScene()
    {
        StartCoroutine(FadeScene());
    }

    IEnumerator FadeScene()
    {
        FadeController fade = Instantiate(fadePrefab);
        fade.fadeIn = false;
        Destroy(fade, 2f);
        yield return new WaitForSeconds(1f);
        SpawnManager.spawnId = targetSpawnId;
        SceneManager.LoadScene(houseSceneName);
    }

}
