using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIShake : MonoBehaviour {
    [SerializeField]
    private AnimationCurve shakeDamper = AnimationCurve.Linear(0.0f, 1.0f, 1.0f, 0.0f);
    [SerializeField]
    private Vector3 shakeIntensity;
    private Vector3 startPosition;
    private float shakeTime = 0.0f;
    private float leftShakeTime = -1.0f;

    /// <summary>
    /// Shake the camera.
    /// </summary>
    public void Shake(float shakeTime)
    {
        if (this.leftShakeTime <= 0.0f)
        {
            this.startPosition = this.transform.localPosition;
        }

        this.shakeTime = shakeTime;
        this.leftShakeTime = shakeTime;
    }

    private void Update()
    {
        if (this.leftShakeTime > 0.0f)
        {
            float timePercent = 1.0f - (this.leftShakeTime / this.shakeTime);

            var shakeResistance = this.shakeDamper.Evaluate(timePercent);

            float x = (Random.value * 2) - 1;
            float y = (Random.value * 2) - 1;
            x *= this.shakeIntensity.x * shakeResistance;
            y *= this.shakeIntensity.y * shakeResistance;

            switch ((int)System.Math.Ceiling((decimal)(Random.value * 4)))
            {
                case 1: 
                    this.transform.localPosition = this.startPosition + new Vector3(x, y, 0);
                    break;
                case 2: 
                    this.transform.localPosition = this.startPosition + new Vector3(x, -y, 0);
                    break;
                case 3: 
                    this.transform.localPosition = this.startPosition + new Vector3(-x, y, 0);
                    break;
                case 4: 
                    this.transform.localPosition = this.startPosition + new Vector3(-x, -y, 0);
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
