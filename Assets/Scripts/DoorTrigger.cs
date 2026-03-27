using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 지금은 같은 씬 다시 로드 (나중에 다음 방 씬으로 교체)
            SceneManager.LoadScene("GameScene");
        }
    }
}   