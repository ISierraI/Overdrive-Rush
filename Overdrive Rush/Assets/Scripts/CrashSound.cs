using UnityEngine;

public class CrashSound : MonoBehaviour
{
    public float minImpactSpeed = 8f;
    public float cooldown = 0.4f;

    float nextTime;

    void OnCollisionEnter(Collision collision)
    {
        if (Time.time < nextTime) return;

        float impact = collision.relativeVelocity.magnitude;
        if (impact < minImpactSpeed) return;

        Vector3 point = transform.position;
        if (collision.contactCount > 0)
        {
            ContactPoint contact = collision.GetContact(0);
            if (contact.normal.y > 0.7f) return;
            point = contact.point;
        }

        nextTime = Time.time + cooldown;
        float scale = Mathf.Clamp(impact / 20f, 0.3f, 1f);
        SoundEffects.PlayAt(SoundEffects.Sfx.Crash, point, scale);
    }
}