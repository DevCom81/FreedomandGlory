namespace Fight
{
    using UnityEngine;

    public static class Projectile
    {
        public static Vector3 GetPosition(float t, Vector3 startPos, Vector3 direction, float initSpeed, float gravity = 9.81f)
        {
            Vector3 v0 = direction * initSpeed;
            Vector3 v0_h = Vector3.ProjectOnPlane(v0, Vector3.up);
            float v0_v = Vector3.Dot(v0, Vector3.up);
            Vector3 dispH = v0_h * t;
            float dispV = v0_v * t - 0.5f * gravity * t * t;
            return startPos + dispH + Vector3.up * dispV;
        }
    }
}