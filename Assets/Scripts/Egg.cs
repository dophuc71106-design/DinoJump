using UnityEngine;

public class Egg : MonoBehaviour
{
    [SerializeField] private GameObject player;

    public void HideEggShowPlayer()
    {
        AudioManager.instance.PlayCrackClip();
        gameObject.SetActive(false);
        player.SetActive(true);
    }
}