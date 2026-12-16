using UnityEngine;

public class FireDoorController : MonoBehaviour
{
    public DoorController door;
    public GameObject siren;
    public GameObject warningUI;
    public float warningTime = 8f;

    private bool warningShown = false;
    private bool isWarning = false;

    void Start()
    {
        warningUI.SetActive(false);
    }

    public void TryOpenDoor()
    {
        // 경고 문구가 표시되는 동안 클릭 무시
        if (isWarning)
            return;

        // 화재 발생 후 최초 클릭
        if (siren != null && siren.activeInHierarchy
            && !warningShown)
        {
            warningShown = true;
            isWarning = true;

            warningUI.SetActive(true);

            Invoke(nameof(HideWarning), warningTime);

            return;
        }

        // 경고가 끝났거나 평상시에는 문 개폐
        door.ToggleDoor();
    }

    void HideWarning()
    {
        warningUI.SetActive(false);
        isWarning = false;
    }
}