using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Wheels Collider")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheels Mesh")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Car Settings")]
    public float motorForce = 15000f;    // 馬力
    public float brakeForce = 3000f;    // 煞車力度
    public float maxSteerAngle = 30f;   // 最大轉向角度

    [Header("Drive Mode")]
    public bool isFourWheelDrive = false;   // 預設後驅，按下切換變 4 驅

    [Header("Stability Settings")]
    public float antiRollForce = 8000f;     // 防傾桿力度
    public Vector3 centerOfMassOffset = new Vector3(0, -0.5f, 0); // 重心下移

    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;
    private bool isBraking;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //  降低車輛重心
        rb.centerOfMass = centerOfMassOffset;
    }

    void Update()
    {
        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();

        // 驅動模式切換 (按下 T 鍵)
        if (Input.GetKeyDown(KeyCode.T))
        {
            isFourWheelDrive = !isFourWheelDrive;
            Debug.Log("切換驅動模式: " + (isFourWheelDrive ? "四輪驅動 (4WD)" : "後輪驅動 (RWD)"));
        }
    }

    private void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal"); // A,D ← →
        verticalInput = Input.GetAxis("Vertical");     // W,S ↑ ↓
        isBraking = Input.GetKey(KeyCode.Space);       // 空白鍵煞車
    }

    private void HandleMotor()
    {
        float brakeTorque = isBraking ? brakeForce : 0f;

        frontLeftCollider.brakeTorque = brakeTorque;
        frontRightCollider.brakeTorque = brakeTorque;
        rearLeftCollider.brakeTorque = brakeTorque;
        rearRightCollider.brakeTorque = brakeTorque;
    }

    private void HandleSteering()
    {
        float steerAngle = horizontalInput * maxSteerAngle;
        frontLeftCollider.steerAngle = steerAngle;
        frontRightCollider.steerAngle = steerAngle;
    }

    private void UpdateWheels()
    {
        UpdateWheelPoseNoY(frontLeftCollider, frontLeftMesh);
        UpdateWheelPoseNoY(frontRightCollider, frontRightMesh);
        UpdateWheelPoseNoY(rearLeftCollider, rearLeftMesh);
        UpdateWheelPoseNoY(rearRightCollider, rearRightMesh);
    }

    private void UpdateWheelPoseNoY(WheelCollider collider, Transform wheelMesh)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        pos.y = wheelMesh.position.y;
        wheelMesh.position = pos;
        wheelMesh.rotation = rot;
    }

    private void FixedUpdate()
    {
        float motor = motorForce * verticalInput;
        float steering = maxSteerAngle * horizontalInput;

        // 轉向只給前輪
        frontLeftCollider.steerAngle = steering;
        frontRightCollider.steerAngle = steering;

        // 分配動力
        if (isFourWheelDrive)
        {
            frontLeftCollider.motorTorque = motor;
            frontRightCollider.motorTorque = motor;
            rearLeftCollider.motorTorque = motor;
            rearRightCollider.motorTorque = motor;
        }
        else
        {
            rearLeftCollider.motorTorque = motor;
            rearRightCollider.motorTorque = motor;
            frontLeftCollider.motorTorque = 0f;
            frontRightCollider.motorTorque = 0f;
        }

        // 防傾桿功能
        ApplyAntiRoll(frontLeftCollider, frontRightCollider);
        ApplyAntiRoll(rearLeftCollider, rearRightCollider);

        if (verticalInput > 0)
        {
            rb.AddForce(transform.forward * verticalInput * 800f);
        }

    }

    // -----------------------
    // Anti-Roll Bar 防傾桿
    // -----------------------
    private void ApplyAntiRoll(WheelCollider wheelL, WheelCollider wheelR)
    {
        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;

        bool groundedL = wheelL.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-wheelL.transform.InverseTransformPoint(hit.point).y - wheelL.radius) / wheelL.suspensionDistance;

        bool groundedR = wheelR.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-wheelR.transform.InverseTransformPoint(hit.point).y - wheelR.radius) / wheelR.suspensionDistance;

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (groundedL)
            rb.AddForceAtPosition(wheelL.transform.up * -antiRoll, wheelL.transform.position);
        if (groundedR)
            rb.AddForceAtPosition(wheelR.transform.up * antiRoll, wheelR.transform.position);
    }
}
