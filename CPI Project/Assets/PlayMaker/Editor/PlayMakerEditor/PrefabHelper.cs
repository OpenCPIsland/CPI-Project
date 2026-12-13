using UnityEditor;
using UnityEngine;

public static class PrefabHelper
{
	public static Object GetPrefabDefinition(this Object uo)
	{
		if (uo == null)
		{
			return null;
		}
		return PrefabUtility.GetCorrespondingObjectFromSource(uo);
	}

	public static bool IsPrefabInstance(this Object uo)
	{
		if (uo == null)
		{
			return false;
		}
		return uo.GetPrefabDefinition() != null;
	}

	public static bool IsPrefabDefinition(this Object uo)
	{
		if (uo == null)
		{
			return false;
		}
		if (uo.GetPrefabDefinition() == null)
		{
			return PrefabUtility.GetPrefabInstanceHandle(uo) != null;
		}
		return false;
	}

	public static bool IsConnectedPrefabInstance(this Object go)
	{
		if (go == null)
		{
			return false;
		}
		if (go.IsPrefabInstance())
		{
			return PrefabUtility.GetPrefabInstanceHandle(go) != null;
		}
		return false;
	}

	public static bool IsDisconnectedPrefabInstance(this Object go)
	{
		if (go == null)
		{
			return false;
		}
		if (go.IsPrefabInstance())
		{
			return PrefabUtility.GetPrefabInstanceHandle(go) == null;
		}
		return false;
	}

	public static bool IsSceneBound(this Object uo)
	{
		if (uo == null)
		{
			return false;
		}
		if (!(uo is GameObject) || uo.IsPrefabDefinition())
		{
			if (uo is Component)
			{
				return !((Component)uo).gameObject.IsPrefabDefinition();
			}
			return false;
		}
		return true;
	}
}
