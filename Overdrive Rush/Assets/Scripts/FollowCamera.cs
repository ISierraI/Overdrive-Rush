using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowCamera : MonoBehaviour
{
    public Transform target;                      
    public NitroSystem nitro;              
    public Vector3 offset = new Vector3(0f, 3f, -7f);
    public float followSpeed = 6f;
    public float lookSpeed = 8f;
    public float normalFov = 60f;
    public float nitroFov = 75f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 wantedPosition = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, wantedPosition, followSpeed * Time.deltaTime);

        Vector3 lookPoint = target.position + Vector3.up * 1.5f;
        Quaternion wantedRotation = Quaternion.LookRotation(lookPoint - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, wantedRotation, lookSpeed * Time.deltaTime);

        float wantedFov = (nitro != null && nitro.IsBoosting) ? nitroFov : normalFov;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, wantedFov, 5f * Time.deltaTime);
    }
}
