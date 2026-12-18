using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public CarStats stats;

    [Header("Wheel colliders (the physics)")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel meshes (the visuals, optional)")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Other")]
    public bool isPlayer = true;
    public Vector3 centerOfMass = new Vector3(0f, -0.5f, 0f); 
    public float frontGrip = 1.5f;              
    public float normalRearGrip = 1.5f;
    public float driftRearGrip = 0.7f;
    public float brakeStrength = 0.4f;         
    public float gripAssist = 4f;                
    public float downforce = 0.1f;               
    public float gripRecoveryTime = 0.25f;      
    public float yawStability = 2.5f;            
    public float tractionSlipLimit = 0.4f;       
    public float tractionMinTorque = 0.3f;       
    public float highSpeedSteerFactor = 0.4f;    

    [Header("Hills")]
    public float hillAssist = 2f;               
    public float hillTorqueBoost = 10f;          

    // Inputs. The player script fills them, or the AI script fills them.
    [System.NonSerialized] public float throttleInput;   
    [System.NonSerialized] public float steerInput;     
    [System.NonSerialized] public float handbrakeInput;  
    [System.NonSerialized] public bool nitroInput;
    [System.NonSerialized] public bool canDrive = true;  
    [System.NonSerialized] public float maxSpeedMultiplier = 1f; 

    public float DriftAmount { get; private set; }      
    public float SpeedKmh => rb.linearVelocity.magnitude * 3.6f;

    Rigidbody rb;
    NitroSystem nitro;
    float gripBlend = 1f;  

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        nitro = GetComponent<NitroSystem>();
        rb.centerOfMass = centerOfMass;
        SetGrip(frontLeft, frontRight, frontGrip);
    }

    void Update()
    {
        if (isPlayer)
        {
            throttleInput = Input.GetAxis("Vertical");
            steerInput = Input.GetAxis("Horizontal");
            handbrakeInput = Input.GetKey(KeyCode.Space) ? 1f : 0f;
            nitroInput = Input.GetKey(KeyCode.LeftShift);
            if (Input.GetKeyDown(KeyCode.R)) ResetCar();
        }
        UpdateWheelMesh(frontLeft, frontLeftMesh);
        UpdateWheelMesh(frontRight, frontRightMesh);
        UpdateWheelMesh(rearLeft, rearLeftMesh);
        UpdateWheelMesh(rearRight, rearRightMesh);
    }

    void FixedUpdate()
    {
        if (!canDrive)
        {
            throttleInput = 0f;
            steerInput = 0f;
            handbrakeInput = 1f;
            nitroInput = false;
        }

        bool grounded = frontLeft.isGrounded || frontRight.isGrounded || rearLeft.isGrounded || rearRight.isGrounded;
        bool handbrake = handbrakeInput > 0.5f;

        bool boosting = nitro != null && nitro.UpdateNitro(nitroInput, Time.fixedDeltaTime);

        float speed = rb.linearVelocity.magnitude;
        float maxSpeed = (stats.maxSpeed + (boosting ? stats.nitroMaxSpeedBonus : 0f)) * maxSpeedMultiplier;

        float torque = 0f;
        if (speed < maxSpeed)
        {
            torque = throttleInput * stats.motorTorque;
            if (boosting) torque *= stats.nitroTorqueMultiplier;
        }

        if (boosting && speed < maxSpeed)
            rb.AddForce(transform.forward * stats.nitroExtraAcceleration, ForceMode.Acceleration);


        float uphill = Mathf.Max(0f, Vector3.Dot(transform.forward, Vector3.up)); 
        if (grounded && !handbrake && throttleInput > 0.1f && uphill > 0.02f && speed < maxSpeed)
        {
            torque *= 1f + uphill * hillTorqueBoost;
            rb.AddForce(transform.forward * (Physics.gravity.magnitude * uphill * hillAssist * throttleInput), ForceMode.Acceleration);
        }

        // 4) Brakes
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float brake = 0f;
        if (throttleInput < -0.1f && forwardSpeed > 1f)
        {
            brake = stats.brakeTorque * brakeStrength * Mathf.Clamp01(-throttleInput);   
            torque = 0f;
        }
        else if (Mathf.Abs(throttleInput) < 0.05f)
        {
            brake = 300f;               
        }

       
        WheelHit leftHit, rightHit;
        float wheelSpin = 0f;
        if (rearLeft.GetGroundHit(out leftHit)) wheelSpin = Mathf.Max(wheelSpin, Mathf.Abs(leftHit.forwardSlip));
        if (rearRight.GetGroundHit(out rightHit)) wheelSpin = Mathf.Max(wheelSpin, Mathf.Abs(rightHit.forwardSlip));
        float tractionFactor = Mathf.Lerp(1f, tractionMinTorque, Mathf.InverseLerp(tractionSlipLimit, tractionSlipLimit + 0.3f, wheelSpin));
        tractionFactor = Mathf.Lerp(tractionFactor, 1f, Mathf.Clamp01(uphill * 5f)); 
        if (!handbrake) torque *= tractionFactor;

        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        float rearBrake = brake + handbrakeInput * stats.brakeTorque;
        rearLeft.brakeTorque = rearBrake;
        rearRight.brakeTorque = rearBrake;

        float speedRatio = Mathf.Clamp01(speed / stats.maxSpeed);
        float steerLimit = Mathf.Lerp(1f, highSpeedSteerFactor, speedRatio);
        float steer = steerInput * stats.maxSteerAngle * steerLimit;
        frontLeft.steerAngle = steer;
        frontRight.steerAngle = steer;

        SetRearGrip(handbrake ? driftRearGrip : normalRearGrip);
        MeasureDrift();

        gripBlend = Mathf.MoveTowards(gripBlend, handbrake ? 0f : 1f, Time.fixedDeltaTime / Mathf.Max(0.01f, gripRecoveryTime));

        if (grounded && speed > 1f)
        {
            Vector3 sideways = Vector3.Project(rb.linearVelocity, transform.right);
            rb.AddForce(-sideways * gripAssist * gripBlend, ForceMode.Acceleration);

            rb.AddForce(-transform.up * downforce * speed, ForceMode.Acceleration);

            float wheelBase = Mathf.Max(1f, Vector3.Distance(frontLeft.transform.position, rearLeft.transform.position));
            float wantedYaw = forwardSpeed * Mathf.Tan(steer * Mathf.Deg2Rad) / wheelBase;
            float yawError = rb.angularVelocity.y - wantedYaw;
            rb.AddTorque(Vector3.up * (-yawError * yawStability * gripBlend), ForceMode.Acceleration);
        }
    }

    void SetRearGrip(float stiffness)
    {
        SetGrip(rearLeft, rearRight, stiffness);
    }

    void SetGrip(WheelCollider left, WheelCollider right, float stiffness)
    {
        WheelFrictionCurve f = left.sidewaysFriction;
        f.stiffness = stiffness;
        left.sidewaysFriction = f;
        right.sidewaysFriction = f;
    }

    void MeasureDrift()
    {
        WheelHit hit;
        if (handbrakeInput > 0.5f && rearLeft.GetGroundHit(out hit) && SpeedKmh > 20f)
            DriftAmount = Mathf.Clamp01(Mathf.Abs(hit.sidewaysSlip) * 2f);
        else
            DriftAmount = 0f;
    }

    void UpdateWheelMesh(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        float forwardSpeed = Mathf.Max(0f, Vector3.Dot(rb.linearVelocity, transform.forward));
        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
        rb.linearVelocity = rotation * Vector3.forward * forwardSpeed;
        rb.angularVelocity = Vector3.zero;
        Physics.SyncTransforms();
    }

    public void ResetCar()
    {
        Vector3 position = transform.position;
        Quaternion rotation = transform.rotation;

        bool onRoad = RaceManager.Instance != null &&
                      RaceManager.Instance.GetRoadPoint(transform.position, out position, out rotation);
        if (!onRoad)
        {
            position = transform.position + Vector3.up * 1.5f;
            rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
    }
}