using UnityEngine;

public class CarCameraController : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target; // 車子的 Transform
    public Vector3 offset = new Vector3(0, 3, -6); // 鏡頭相對於車的位置

    [Header("Mouse Settings")]
    public float sensitivity = 3f; // 滑鼠靈敏度
    public float rotationLimit = 70f; // 上下角度限制
    public float returnSpeed = 2f; // 自動回正速度

    private float currentYaw;
    private float currentPitch;
    private bool isDragging = false;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("CarCameraController: 沒有指定 target，請在 Inspector 指定車子。");
            return;
        }

        // 初始化角度對準車尾方向
        Vector3 dir = (transform.position - target.position).normalized;
        Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
        currentYaw = rot.eulerAngles.y;
        currentPitch = rot.eulerAngles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 滑鼠左鍵按下 / 放開檢測
        if (Input.GetMouseButtonDown(0))
            isDragging = true;
        if (Input.GetMouseButtonUp(0))
            isDragging = false;

        if (isDragging)
        {
            // 自由旋轉鏡頭
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            currentYaw += mouseX * sensitivity;
            currentPitch -= mouseY * sensitivity;
            currentPitch = Mathf.Clamp(currentPitch, -rotationLimit, rotationLimit);
        }
        else
        {
            //  自動回正鏡頭
            float targetYaw = target.eulerAngles.y; // 車子朝向
            currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, Time.deltaTime * returnSpeed);
            currentPitch = Mathf.Lerp(currentPitch, 10f, Time.deltaTime * returnSpeed); // 回到微微俯角
        }

        // 計算鏡頭位置與朝向
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
