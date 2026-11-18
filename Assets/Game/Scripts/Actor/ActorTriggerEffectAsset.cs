using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ActorTrigger/ActorTriggerEffectAsset", fileName = "ActorTriggerEffectAsset")]
public class ActorTriggerEffectAsset : ScriptableObject
{
    public ActorTriggerEffect[] effects;
    public ActorTriggerCameraFOV[] fovs;
}
