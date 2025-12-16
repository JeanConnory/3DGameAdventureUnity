using UnityEngine;

public class BottleHealth : MonoBehaviour
{
    //public int recoveryAmount;
    public GameObject collectEffectPrefab;
    public ItemData itemData;
    public AudioClip itemCollectSfx;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject effect = Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 3f);
            //Player.Instance.playerHealth.RecoveryHP(recoveryAmount);
            Inventory.Instance.AddItem(itemData);
            AudioManager.Instance.PlaySFX(itemCollectSfx);
            Destroy(gameObject);
        }
    }
}
