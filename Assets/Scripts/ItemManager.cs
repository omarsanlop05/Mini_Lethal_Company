using UnityEngine;

public class ItemManager : MonoBehaviour
{
    private uint itemsCollected = 0;
    public GameObject VictoryCanvas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item"))
        {
            Destroy(other.gameObject);
            itemsCollected++;
        }

        if (itemsCollected == 5){
            
            VictoryCanvas.gameObject.SetActive(true);
        }
    }
}
