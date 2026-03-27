using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public GameObject door;
    private bool roomCleared = false;

    void Start()
    {
        door.SetActive(false); // 시작 시 문 닫힘
    }

    void Update()
    {
        if (roomCleared) return;

        // 적이 전부 죽었는지 체크
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
        {
            roomCleared = true;
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        door.SetActive(true);
        SkillUI.instance.ShowSkills();
        Debug.Log("Open the Door!");
    }
}
