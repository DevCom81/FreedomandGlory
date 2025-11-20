namespace Fight
{
    using UnityEngine;

    public static class FightUtils
    {
        public static Vector3 GetParablePosition(float time, Vector3 startPos, Vector3 direction, float initSpeed, float gravity = 9.81f)
        {
            Vector3 initialVelocity = direction * initSpeed;

            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(initialVelocity, Vector3.up);
            float verticalVelocity = Vector3.Dot(initialVelocity, Vector3.up);

            Vector3 horizontalDisplacement = horizontalVelocity * time;
            float verticalDisplacement = verticalVelocity * time - 0.5f * gravity * time * time;

            return startPos + horizontalDisplacement + Vector3.up * verticalDisplacement;
        }

        public static Vector3 GetRandomPointInRadius(float radius)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Mathf.Sqrt(Random.Range(0f, 1f)) * radius;
            float x = Mathf.Cos(angle) * distance;
            float z = Mathf.Sin(angle) * distance;
            return new Vector3(x, 0f, z);
        }
    }
}