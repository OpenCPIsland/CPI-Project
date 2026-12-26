#if !UNITY_6000_5_OR_NEWER

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FMODUnityResonance")]

namespace Unity.Scripting.LifecycleManagement
{
    [System.AttributeUsage(
        System.AttributeTargets.Class | System.AttributeTargets.Struct |
        System.AttributeTargets.Property | System.AttributeTargets.Field |
        System.AttributeTargets.Event, AllowMultiple = true)]
    internal sealed class AutoStaticsCleanupAttribute : System.Attribute { }
    // https://docs.unity.com/en-us/engine/7000.0/script-reference/unity/scripting/lifecyclemanagement/autostaticscleanupattribute

    [System.AttributeUsage(
        System.AttributeTargets.Class | System.AttributeTargets.Struct |
        System.AttributeTargets.Property | System.AttributeTargets.Field |
        System.AttributeTargets.Event, AllowMultiple = false)]
    internal sealed class NoAutoStaticsCleanupAttribute : System.Attribute { }
    // https://docs.unity.com/en-us/engine/7000.0/script-reference/unity/scripting/lifecyclemanagement/noautostaticscleanupattribute
}
#endif