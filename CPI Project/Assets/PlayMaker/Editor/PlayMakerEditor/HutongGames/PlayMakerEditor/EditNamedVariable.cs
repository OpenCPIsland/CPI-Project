using System;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditNamedVariable
	{
		public static NamedVariable Copy(this INamedVariable variable)
		{
			Type type = variable.GetType();
			if (type == typeof(FsmMaterial))
			{
				return new FsmMaterial((FsmMaterial)variable);
			}
			if (type == typeof(FsmTexture))
			{
				return new FsmTexture((FsmTexture)variable);
			}
			if (type == typeof(FsmFloat))
			{
				return new FsmFloat((FsmFloat)variable);
			}
			if (type == typeof(FsmInt))
			{
				return new FsmInt((FsmInt)variable);
			}
			if (type == typeof(FsmBool))
			{
				return new FsmBool((FsmBool)variable);
			}
			if (type == typeof(FsmString))
			{
				return new FsmString((FsmString)variable);
			}
			if (type == typeof(FsmGameObject))
			{
				return new FsmGameObject((FsmGameObject)variable);
			}
			if (type == typeof(FsmVector2))
			{
				return new FsmVector2((FsmVector2)variable);
			}
			if (type == typeof(FsmVector3))
			{
				return new FsmVector3((FsmVector3)variable);
			}
			if (type == typeof(FsmRect))
			{
				return new FsmRect((FsmRect)variable);
			}
			if (type == typeof(FsmQuaternion))
			{
				return new FsmQuaternion((FsmQuaternion)variable);
			}
			if (type == typeof(FsmColor))
			{
				return new FsmColor((FsmColor)variable);
			}
			if (type == typeof(FsmArray))
			{
				return new FsmArray((FsmArray)variable);
			}
			if (type == typeof(FsmEnum))
			{
				return new FsmEnum((FsmEnum)variable);
			}
			if (type == typeof(FsmObject))
			{
				return new FsmObject((FsmObject)variable);
			}
			Debug.LogError(Strings.Error_Unknown_variable_type);
			return null;
		}

		public static NamedVariable ResetVariableReference(this INamedVariable variable)
		{
			bool useVariable = variable.UseVariable;
			NamedVariable newVariableOfSameType = variable.GetNewVariableOfSameType();
			newVariableOfSameType.UseVariable = useVariable;
			return newVariableOfSameType;
		}

		public static NamedVariable GetNewVariableOfSameType(this INamedVariable variable)
		{
			Type type = variable.GetType();
			if (type == typeof(FsmMaterial))
			{
				return new FsmMaterial();
			}
			if (type == typeof(FsmTexture))
			{
				return new FsmTexture();
			}
			if (type == typeof(FsmFloat))
			{
				return new FsmFloat();
			}
			if (type == typeof(FsmInt))
			{
				return new FsmInt();
			}
			if (type == typeof(FsmBool))
			{
				return new FsmBool();
			}
			if (type == typeof(FsmString))
			{
				return new FsmString();
			}
			if (type == typeof(FsmGameObject))
			{
				return new FsmGameObject();
			}
			if (type == typeof(FsmVector2))
			{
				return new FsmVector2();
			}
			if (type == typeof(FsmVector3))
			{
				return new FsmVector3();
			}
			if (type == typeof(FsmRect))
			{
				return new FsmRect();
			}
			if (type == typeof(FsmQuaternion))
			{
				return new FsmQuaternion();
			}
			if (type == typeof(FsmColor))
			{
				return new FsmColor();
			}
			if (type == typeof(FsmArray))
			{
				FsmArray fsmArray = new FsmArray((FsmArray)variable);
				fsmArray.UseVariable = false;
				fsmArray.SetName(null);
				fsmArray.Resize(0);
				return fsmArray;
			}
			if (type == typeof(FsmEnum))
			{
				FsmEnum fsmEnum = (FsmEnum)variable;
				FsmEnum fsmEnum2 = new FsmEnum(fsmEnum);
				fsmEnum2.UseVariable = false;
				fsmEnum2.SetName(null);
				fsmEnum2.EnumName = fsmEnum.EnumName;
				return fsmEnum2;
			}
			if (type == typeof(FsmObject))
			{
				FsmObject fsmObject = new FsmObject((FsmObject)variable);
				fsmObject.UseVariable = false;
				fsmObject.SetName(null);
				fsmObject.Value = null;
				return fsmObject;
			}
			Debug.LogError(Strings.Error_Unknown_variable_type);
			return null;
		}

		public static VariableType GetVariableType(this NamedVariable variable)
		{
			Type type = variable.GetType();
			if (type == typeof(FsmMaterial))
			{
				return VariableType.Material;
			}
			if (type == typeof(FsmTexture))
			{
				return VariableType.Texture;
			}
			if (type == typeof(FsmFloat))
			{
				return VariableType.Float;
			}
			if (type == typeof(FsmInt))
			{
				return VariableType.Int;
			}
			if (type == typeof(FsmBool))
			{
				return VariableType.Bool;
			}
			if (type == typeof(FsmString))
			{
				return VariableType.String;
			}
			if (type == typeof(FsmGameObject))
			{
				return VariableType.GameObject;
			}
			if (type == typeof(FsmVector2))
			{
				return VariableType.Vector2;
			}
			if (type == typeof(FsmVector3))
			{
				return VariableType.Vector3;
			}
			if (type == typeof(FsmRect))
			{
				return VariableType.Rect;
			}
			if (type == typeof(FsmQuaternion))
			{
				return VariableType.Quaternion;
			}
			if (type == typeof(FsmColor))
			{
				return VariableType.Color;
			}
			if (type == typeof(FsmObject))
			{
				return VariableType.Object;
			}
			if (type == typeof(FsmEnum))
			{
				return VariableType.Enum;
			}
			if (type == typeof(FsmArray))
			{
				return VariableType.Array;
			}
			Debug.LogError(Strings.Error_Unknown_variable_type);
			return VariableType.Unknown;
		}

		public static bool CanNetworkSync(this NamedVariable variable)
		{
			Type type = variable.GetType();
			if (!(type == typeof(FsmFloat)) && !(type == typeof(FsmInt)) && !(type == typeof(FsmBool)) && !(type == typeof(FsmVector2)) && !(type == typeof(FsmVector3)) && !(type == typeof(FsmQuaternion)) && !(type == typeof(FsmString)))
			{
				return type == typeof(FsmColor);
			}
			return true;
		}

		public static Type GetVariableType(UIHint hint)
		{
			switch (hint)
			{
			case UIHint.FsmFloat:
				return typeof(FsmFloat);
			case UIHint.FsmInt:
				return typeof(FsmInt);
			case UIHint.FsmBool:
				return typeof(FsmBool);
			case UIHint.FsmString:
				return typeof(FsmString);
			case UIHint.FsmVector2:
				return typeof(FsmVector2);
			case UIHint.FsmVector3:
				return typeof(FsmVector3);
			case UIHint.FsmGameObject:
				return typeof(FsmGameObject);
			case UIHint.FsmColor:
				return typeof(FsmColor);
			case UIHint.FsmMaterial:
				return typeof(FsmMaterial);
			case UIHint.FsmTexture:
				return typeof(FsmTexture);
			case UIHint.FsmQuaternion:
				return typeof(FsmQuaternion);
			case UIHint.FsmRect:
				return typeof(FsmRect);
			case UIHint.FsmObject:
				return typeof(FsmObject);
			case UIHint.FsmEnum:
				return typeof(FsmEnum);
			case UIHint.FsmArray:
				return typeof(FsmArray);
			default:
				Debug.LogError(string.Format(Strings.Error_Unrecognized_variable_type__, hint));
				return null;
			}
		}
	}
}
