using UnityEngine;
using System.Collections;

public class AnimEffectDebuger : MonoBehaviour
{
    Animator m_animator = null;
    // Use this for initialization
    void Start()
    {
        m_animator = gameObject.GetComponent<Animator>();
    }

    public string AnimName = "stand";
    public float AnimTime = 0;
    // Update is called once per frame
    void Update()
    {
    }

    void OnDrawGizmos()
    {
        if (m_animator == null)
        {
            m_animator = gameObject.GetComponent<Animator>();
        }

        if (m_animator != null)
        {
            m_animator.Play(AnimName, 0, AnimTime);
            m_animator.Update(0);
        }
    }
}
