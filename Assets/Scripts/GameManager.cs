using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform initialSpawnPosition;

    public int coinScore;

    public static GameManager Instance;

    private void Awake()
    {
        Instance = this; //Criando a variavel globa do game manager
    }

    void Start()
    {
        if (Player.Instance != null)
        {
            Player.Instance.GetComponent<CharacterController>().enabled = false;
            Player.Instance.transform.position = initialSpawnPosition.position;
            Player.Instance.GetComponent<CharacterController>().enabled = true;
            Player.Instance.playerHUD.ActiveCanvas(true);
            Player.Instance.isPaused = false;
            CineMachineController.Instance.AssignPlayer();
        }
    }

    public void AddCoin()
    {
        coinScore++;
        Player.Instance.playerHUD.coinText.text = coinScore.ToString();
    }
}
