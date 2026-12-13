using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
[AddComponentMenu("NGUI/Interaction/Drag and Drop Root")]
public partial class UIDragDropRoot : MonoBehaviour
{
	public static Transform root;

	private void OnEnable()
	{
		root = base.transform;
	}

	private void OnDisable()
	{
		if (root == base.transform)
		{
			root = null;
		}
	}
}
