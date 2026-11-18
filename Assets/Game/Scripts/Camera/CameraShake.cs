//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using UnityEngine;

/// <summary>
/// Shake the camera.
/// </summary>
public sealed class CameraShake : MonoBehaviour
{
    private Vector3 startPosition;
    private float shakeTime = 0.0f;
    private float leftShakeTime = -1.0f;
    private Vector3 shakeIntensity;
    private AnimationCurve shakeDamper;

    /// <summary>
    /// Shake the camera.
    /// </summary>
    public void Shake(float shakeTime, Vector3 shakeIntensity, AnimationCurve damper)
    {
        if (this.leftShakeTime <= 0.0f)
        {
            this.startPosition = this.transform.localPosition;
        }

        this.shakeTime = shakeTime;
        this.leftShakeTime = shakeTime;
        this.shakeIntensity = shakeIntensity;
        this.shakeDamper = damper;
    }

    private void Update()
    {
        if (this.leftShakeTime > 0.0f)
        {
            float timePercent = 1.0f - (this.leftShakeTime / this.shakeTime);

            // Create a shake resistance based on the fraction of elapsed to total time.
            var shakeResistance = this.shakeDamper.Evaluate(timePercent);

            // Generate random x,y, and z values to shake the camera by.
            float x = (Random.value * 2) - 1;
            float y = (Random.value * 2) - 1;
            float z = (Random.value * 2) - 1;
            x *= this.shakeIntensity.x * shakeResistance;
            y *= this.shakeIntensity.y * shakeResistance;
            z *= this.shakeIntensity.z * shakeResistance;

            /**
             * Randomly shake the camera about relative to the current camera position.
             * Shaking is based on boolean logic by adding/subtracting to the current position.
             * 8 possible moves available
             */
            switch ((int)System.Math.Ceiling((decimal)(Random.value * 8)))
            {
            case 1: // 0 0 0, add all to current position
                this.transform.localPosition = this.startPosition + new Vector3(x, y, z);
                break;
            case 2: // 0 0 1, add x,y; subtract z
                this.transform.localPosition = this.startPosition + new Vector3(x, y, -z);
                break;
            case 3: // 0 1 0, add x,z; subtract y
                this.transform.localPosition = this.startPosition + new Vector3(x, -y, z);
                break;
            case 4: // 0 1 1, add x; subtract y,z
                this.transform.localPosition = this.startPosition + new Vector3(x, -y, -z);
                break;
            case 5: // 1 0 0, add y,z; subtract x
                this.transform.localPosition = this.startPosition + new Vector3(-x, y, z);
                break;
            case 6: // 1 0 1, add y; subtract x,z
                this.transform.localPosition = this.startPosition + new Vector3(-x, y, -z);
                break;
            case 7: // 1 1 0, add z; subtract x,y
                this.transform.localPosition = this.startPosition + new Vector3(-x, -y, z);
                break;
            case 8: // 1 1 1, subtract all from current position
                this.transform.localPosition = this.startPosition + new Vector3(-x, -y, -z);
                break;
            default: // ? ? ?, called for impossible moves; does nothing.
                break;
            }

            this.leftShakeTime -= Time.deltaTime;
            if (this.leftShakeTime <= 0.0f)
            {
                this.transform.localPosition = this.startPosition;
            }
        }
    }
}
