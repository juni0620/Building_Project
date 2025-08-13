using UnityEngine;

public class DoorSlide : MonoBehaviour
{
    public Transform door;                             // 움직일 문
    public Vector3 openOffset = new Vector3(-2f, 0f, 0f); // 왼쪽으로 열리는 거리
    public float speed = 2f;
    public float autoCloseDelay = 2f;                  // 플레이어 없을 때 자동 닫힘 대기 시간

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isPlayerNearby = false;
    private float timeSincePlayerLeft = 0f;

    void Start()
    {
        closedPosition = door.position;
        openPosition = closedPosition + openOffset;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Thief"))
        {
            isPlayerNearby = true;
            timeSincePlayerLeft = 0f; // 리셋
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Thief"))
        {
            isPlayerNearby = false;
            timeSincePlayerLeft = 0f; // 시간 측정 시작
        }
    }

    void Update()
    {
        // 플레이어가 근처에 없으면 시간 누적
        if (!isPlayerNearby)
        {
            timeSincePlayerLeft += Time.deltaTime;
        }

        // 조건: 플레이어가 없고, 일정 시간이 지나면 닫기
        if (!isPlayerNearby && timeSincePlayerLeft >= autoCloseDelay)
        {
            CloseDoor();
        }
        else if (isPlayerNearby)
        {
            OpenDoor();
        }
    }

    void OpenDoor()
    {
        door.position = Vector3.Lerp(door.position, openPosition, Time.deltaTime * speed);
    }

    void CloseDoor()
    {
        door.position = Vector3.Lerp(door.position, closedPosition, Time.deltaTime * speed);
    }
}
