using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmVariable : IComparable
	{
		private FsmVariableEditor _editor;

		private readonly Owner owner;

		private string typeName;

		private bool initialized;

		private bool isOutput;

		private bool editingArraySize;

		private int arrayControlID;

		private int tempArraySize;

		private Vector2 arrayScrollViewPos;

		private FsmVariableEditor editor
		{
			get
			{
				if (_editor == null)
				{
					if (NamedVar is FsmArray)
					{
						_editor = new FsmArrayEditor(this);
					}
					else if (NamedVar is FsmObject)
					{
						_editor = new FsmObjectEditor(this);
					}
					else if (NamedVar is FsmEnum)
					{
						_editor = new FsmEnumEditor(this);
					}
					else if (NamedVar is FsmQuaternion)
					{
						_editor = new FsmQuaternionEditor(this);
					}
					else
					{
						_editor = new FsmVariableEditor(this);
					}
				}
				return _editor;
			}
		}

		public Fsm Fsm
		{
			get
			{
				if (owner == null)
				{
					return null;
				}
				return owner.Fsm;
			}
		}

		public SerializedObject SerializedObject => owner.SerializedOwner;

		public FsmVariables FsmVariables => owner.FsmVariables;

		private string[] categories => FsmVariables.Categories;

		public bool IsTemp
		{
			get
			{
				if (owner != null)
				{
					return owner.Object == null;
				}
				return true;
			}
		}

		public NamedVariable NamedVar { get; set; }

		public VariableType Type { get; set; }

		public string TypeName
		{
			get
			{
				return typeName;
			}
			set
			{
				typeName = value;
				TypeNameShort = Labels.StripNamespace(typeName);
			}
		}

		public string TypeNameShort { get; private set; }

		public GUIContent TypeLabel { get; set; }

		private GUIContent nameLabel { get; set; }

		public Type ObjectType { get; set; }

		public VariableType ElementType
		{
			get
			{
				if (!(NamedVar is FsmArray fsmArray))
				{
					return VariableType.Unknown;
				}
				return fsmArray.ElementType;
			}
		}

		public string PropertyPath { get; private set; }

		public int CategoryID { get; set; }

		public string Category { get; set; }

		public bool InputSection { get; private set; }

		public bool OutputSection { get; private set; }

		public bool IsInput
		{
			get
			{
				return ShowInInspector;
			}
			set
			{
				ShowInInspector = value;
			}
		}

		public bool IsOutput
		{
			get
			{
				return isOutput;
			}
			set
			{
				isOutput = value;
			}
		}

		public bool IsControl
		{
			get
			{
				if (!isOutput)
				{
					return IsInput;
				}
				return true;
			}
		}

		public float FloatValue
		{
			get
			{
				return ((FsmFloat)NamedVar).Value;
			}
			set
			{
				((FsmFloat)NamedVar).Value = value;
			}
		}

		public int IntValue
		{
			get
			{
				return ((FsmInt)NamedVar).Value;
			}
			set
			{
				((FsmInt)NamedVar).Value = value;
			}
		}

		public bool BoolValue
		{
			get
			{
				return ((FsmBool)NamedVar).Value;
			}
			set
			{
				((FsmBool)NamedVar).Value = value;
			}
		}

		public UnityEngine.Object ObjectValue
		{
			get
			{
				return ((FsmObject)NamedVar).Value;
			}
			set
			{
				((FsmObject)NamedVar).Value = value;
			}
		}

		public GameObject GameObject
		{
			get
			{
				return ((FsmGameObject)NamedVar).Value;
			}
			set
			{
				((FsmGameObject)NamedVar).Value = value;
			}
		}

		public string StringValue
		{
			get
			{
				return ((FsmString)NamedVar).Value;
			}
			set
			{
				((FsmString)NamedVar).Value = value;
			}
		}

		public Vector2 Vector2Value
		{
			get
			{
				return ((FsmVector2)NamedVar).Value;
			}
			set
			{
				((FsmVector2)NamedVar).Value = value;
			}
		}

		public Vector3 Vector3Value
		{
			get
			{
				return ((FsmVector3)NamedVar).Value;
			}
			set
			{
				((FsmVector3)NamedVar).Value = value;
			}
		}

		public Rect RectValue
		{
			get
			{
				return ((FsmRect)NamedVar).Value;
			}
			set
			{
				((FsmRect)NamedVar).Value = value;
			}
		}

		public Quaternion QuaternionValue
		{
			get
			{
				return ((FsmQuaternion)NamedVar).Value;
			}
			set
			{
				((FsmQuaternion)NamedVar).Value = value;
			}
		}

		public Color ColorValue
		{
			get
			{
				return ((FsmColor)NamedVar).Value;
			}
			set
			{
				((FsmColor)NamedVar).Value = value;
			}
		}

		public Enum EnumValue
		{
			get
			{
				return ((FsmEnum)NamedVar).Value;
			}
			set
			{
				((FsmEnum)NamedVar).Value = value;
			}
		}

		public object[] ArrayValue
		{
			get
			{
				return ((FsmArray)NamedVar).Values;
			}
			set
			{
				((FsmArray)NamedVar).Values = value;
			}
		}

		public string Name
		{
			get
			{
				return NamedVar.Name;
			}
			set
			{
				NamedVar.SetName(value);
			}
		}

		public string Tooltip
		{
			get
			{
				return NamedVar.Tooltip;
			}
			set
			{
				NamedVar.Tooltip = value;
			}
		}

		public bool ShowInInspector
		{
			get
			{
				return NamedVar.ShowInInspector;
			}
			set
			{
				NamedVar.ShowInInspector = value;
			}
		}

		public bool NetworkSync
		{
			get
			{
				return NamedVar.NetworkSync;
			}
			set
			{
				NamedVar.NetworkSync = value;
			}
		}

		private bool ownerIsPrefab => owner.IsPrefab;

		public static FsmVariable GetFsmVariable(Owner owner, string variableName)
		{
			if (owner == null)
			{
				Debug.LogError("Owner == null " + variableName);
				return null;
			}
			FsmVariables fsmVariables = owner.FsmVariables;
			if (fsmVariables == null)
			{
				Debug.LogError("Could not get FsmVariables!");
				return null;
			}
			NamedVariable namedVariable = fsmVariables.FindVariable(variableName);
			if (namedVariable == null)
			{
				Debug.LogError("Could not find variable: " + variableName);
				return null;
			}
			string text = "variables.{0}.Array.data[{1}]";
			if (owner.IsPlayMakerFSM || owner.IsFsmTemplate)
			{
				text = "fsm." + text;
			}
			int sourceArrayIndex = fsmVariables.GetSourceArrayIndex(namedVariable);
			return namedVariable.VariableType switch
			{
				VariableType.Float => new FsmVariable(owner, namedVariable as FsmFloat)
				{
					PropertyPath = string.Format(text, "floatVariables", sourceArrayIndex)
				}, 
				VariableType.Int => new FsmVariable(owner, namedVariable as FsmInt)
				{
					PropertyPath = string.Format(text, "intVariables", sourceArrayIndex)
				}, 
				VariableType.Bool => new FsmVariable(owner, namedVariable as FsmBool)
				{
					PropertyPath = string.Format(text, "boolVariables", sourceArrayIndex)
				}, 
				VariableType.GameObject => new FsmVariable(owner, namedVariable as FsmGameObject)
				{
					PropertyPath = string.Format(text, "gameObjectVariables", sourceArrayIndex)
				}, 
				VariableType.String => new FsmVariable(owner, namedVariable as FsmString)
				{
					PropertyPath = string.Format(text, "stringVariables", sourceArrayIndex)
				}, 
				VariableType.Vector2 => new FsmVariable(owner, namedVariable as FsmVector2)
				{
					PropertyPath = string.Format(text, "vector2Variables", sourceArrayIndex)
				}, 
				VariableType.Vector3 => new FsmVariable(owner, namedVariable as FsmVector3)
				{
					PropertyPath = string.Format(text, "vector3Variables", sourceArrayIndex)
				}, 
				VariableType.Color => new FsmVariable(owner, namedVariable as FsmColor)
				{
					PropertyPath = string.Format(text, "colorVariables", sourceArrayIndex)
				}, 
				VariableType.Rect => new FsmVariable(owner, namedVariable as FsmRect)
				{
					PropertyPath = string.Format(text, "rectVariables", sourceArrayIndex)
				}, 
				VariableType.Material => new FsmVariable(owner, namedVariable as FsmMaterial)
				{
					PropertyPath = string.Format(text, "materialVariables", sourceArrayIndex)
				}, 
				VariableType.Texture => new FsmVariable(owner, namedVariable as FsmTexture)
				{
					PropertyPath = string.Format(text, "textureVariables", sourceArrayIndex)
				}, 
				VariableType.Quaternion => new FsmVariable(owner, namedVariable as FsmQuaternion)
				{
					PropertyPath = string.Format(text, "quaternionVariables", sourceArrayIndex)
				}, 
				VariableType.Object => new FsmVariable(owner, namedVariable as FsmObject)
				{
					PropertyPath = string.Format(text, "objectVariables", sourceArrayIndex)
				}, 
				VariableType.Array => new FsmVariable(owner, namedVariable as FsmArray)
				{
					PropertyPath = string.Format(text, "arrayVariables", sourceArrayIndex)
				}, 
				VariableType.Enum => new FsmVariable(owner, namedVariable as FsmEnum)
				{
					PropertyPath = string.Format(text, "enumVariables", sourceArrayIndex)
				}, 
				VariableType.Unknown => null, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private void InitPropertyPath()
		{
			if (FsmVariables != null)
			{
				string text = "variables.{0}.Array.data[{1}]";
				if (owner.IsPlayMakerFSM || owner.IsFsmTemplate)
				{
					text = "fsm." + text;
				}
				int sourceArrayIndex = FsmVariables.GetSourceArrayIndex(NamedVar);
				switch (NamedVar.VariableType)
				{
				case VariableType.Float:
					PropertyPath = string.Format(text, "floatVariables", sourceArrayIndex);
					break;
				case VariableType.Int:
					PropertyPath = string.Format(text, "intVariables", sourceArrayIndex);
					break;
				case VariableType.Bool:
					PropertyPath = string.Format(text, "boolVariables", sourceArrayIndex);
					break;
				case VariableType.GameObject:
					PropertyPath = string.Format(text, "gameObjectVariables", sourceArrayIndex);
					break;
				case VariableType.String:
					PropertyPath = string.Format(text, "stringVariables", sourceArrayIndex);
					break;
				case VariableType.Vector2:
					PropertyPath = string.Format(text, "vector2Variables", sourceArrayIndex);
					break;
				case VariableType.Vector3:
					PropertyPath = string.Format(text, "vector3Variables", sourceArrayIndex);
					break;
				case VariableType.Color:
					PropertyPath = string.Format(text, "colorVariables", sourceArrayIndex);
					break;
				case VariableType.Rect:
					PropertyPath = string.Format(text, "rectVariables", sourceArrayIndex);
					break;
				case VariableType.Material:
					PropertyPath = string.Format(text, "materialVariables", sourceArrayIndex);
					break;
				case VariableType.Texture:
					PropertyPath = string.Format(text, "textureVariables", sourceArrayIndex);
					break;
				case VariableType.Quaternion:
					PropertyPath = string.Format(text, "quaternionVariables", sourceArrayIndex);
					break;
				case VariableType.Object:
					PropertyPath = string.Format(text, "objectVariables", sourceArrayIndex);
					break;
				case VariableType.Array:
					PropertyPath = string.Format(text, "arrayVariables", sourceArrayIndex);
					break;
				case VariableType.Enum:
					PropertyPath = string.Format(text, "enumVariables", sourceArrayIndex);
					break;
				case VariableType.Unknown:
					Debug.LogWarning("VariableType.Unknown");
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		public FsmVariable(object _owner, NamedVariable namedVar)
		{
			owner = (_owner as Owner) ?? Owner.Create(_owner);
			SetVariable(namedVar);
		}

		public void SetVariable(NamedVariable variable)
		{
			NamedVar = variable;
			NamedVar.Init();
			InitTypes();
			InitPropertyPath();
			if (Fsm != null)
			{
				isOutput = Fsm.GetVariableIsOutput(variable);
			}
			_editor = null;
		}

		public void UpdateVariable()
		{
			SetVariable(NamedVar);
		}

		private void InitTypes()
		{
			Type = NamedVar.VariableType;
			switch (Type)
			{
			case VariableType.Object:
			{
				FsmObject fsmObject = (FsmObject)NamedVar;
				TypeName = fsmObject.TypeName;
				ObjectType = ReflectionUtils.GetGlobalType(TypeName);
				break;
			}
			case VariableType.Array:
			{
				FsmArray fsmArray = (FsmArray)NamedVar;
				ObjectType = fsmArray.ObjectType;
				TypeName = fsmArray.ObjectTypeName;
				break;
			}
			case VariableType.Enum:
			{
				FsmEnum fsmEnum = (FsmEnum)NamedVar;
				ObjectType = fsmEnum.EnumType;
				TypeName = ObjectType.FullName;
				break;
			}
			}
			TypeLabel = VariableTypeMenu.GetTypeLabel(this);
		}

		public bool IsCompatible(FsmVariable other)
		{
			if (other == null)
			{
				return false;
			}
			if (Type != other.Type)
			{
				return false;
			}
			if (ObjectType != other.ObjectType)
			{
				return false;
			}
			return true;
		}

		public static void DoVariableListGUI(List<FsmVariable> fsmVariables)
		{
			if (fsmVariables == null || fsmVariables.Count == 0)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < fsmVariables.Count; i++)
			{
				FsmVariable fsmVariable = fsmVariables[i];
				int categoryID = fsmVariable.CategoryID;
				if (categoryID > 0 && categoryID != num)
				{
					num = categoryID;
					GUILayout.Label(fsmVariable.categories[categoryID], EditorStyles.boldLabel);
				}
				fsmVariable.DoValuePropertyField();
			}
		}

		public GUIContent GetLabel()
		{
			GUIContent gUIContent = nameLabel;
			if (gUIContent == null)
			{
				GUIContent gUIContent2 = new GUIContent(Name)
				{
					tooltip = Name + ((!string.IsNullOrEmpty(Tooltip)) ? (":\n" + Tooltip) : "")
				};
				GUIContent gUIContent3 = gUIContent2;
				nameLabel = gUIContent2;
				gUIContent = gUIContent3;
			}
			return gUIContent;
		}

		public void DoValuePropertyField(GUIContent label, bool isAsset = false)
		{
			if (editor.IsValid())
			{
				editor.DoValueField(label, isAsset);
			}
			else
			{
				DoInspectorGUI(label, isAsset);
			}
		}

		public void DoValuePropertyField()
		{
			DoValuePropertyField(GetLabel(), owner.IsAsset);
		}

		public void DoTypeField()
		{
			editor.DoTypeField(FsmEditorContent.TypeLabel);
		}

		public void DoTypeField(params GUILayoutOption[] layoutOptions)
		{
			editor.DoTypeField(layoutOptions);
		}

		public void DoSubTypeSelector()
		{
			editor.DoTypeSelector();
		}

		public void DoTooltipField(bool expandHeight)
		{
			editor.DoTooltipField(FsmEditorContent.TooltipLabel, GUILayout.ExpandHeight(expandHeight));
		}

		public void DoIsInputField()
		{
			editor.DoShowInInspectorField(FsmEditorContent.IsInputLabel);
		}

		public void DoIsOutputField()
		{
			bool flag = EditorGUILayout.Toggle(FsmEditorContent.IsOutputLabel, IsOutput);
			if (flag != IsOutput)
			{
				owner.RecordObject("Is Output Setting");
				IsOutput = flag;
				if (owner.Fsm != null)
				{
					owner.Fsm.SetVariableIsOutput(NamedVar, IsOutput);
				}
			}
		}

		public void DoNetworkSyncField()
		{
			if (!FsmEditorSettings.UseLegacyNetworking && !FsmEditorSettings.ShowNetworkSync)
			{
				return;
			}
			if (NamedVar.CanNetworkSync())
			{
				editor.DoNetworkSyncField(FsmEditorContent.NetworkSyncLabel);
				if (FsmEditorSettings.UseLegacyNetworking && FsmEditorSettings.CheckForNetworkSetupErrors && NetworkSync)
				{
					CheckForNetworkSyncErrors();
				}
			}
			else
			{
				bool enabled = GUI.enabled;
				GUI.enabled = false;
				EditorGUILayout.Toggle(FsmEditorContent.NetworkSyncNotSupportedLabel, false);
				GUI.enabled = enabled;
			}
		}

		private void CheckForNetworkSyncErrors()
		{
			_ = FsmEditor.SelectedFsmGameObject == null;
		}

		public void BeginEditing()
		{
			editor.Update();
		}

		public void EndEditing()
		{
			editor.SaveChanges();
		}

		public void Apply()
		{
			UpdateVariableValue();
		}

		public void UpdateVariableValue()
		{
			switch (Type)
			{
			case VariableType.Float:
				((FsmFloat)NamedVar).Value = FloatValue;
				break;
			case VariableType.Int:
				((FsmInt)NamedVar).Value = IntValue;
				break;
			case VariableType.Bool:
				((FsmBool)NamedVar).Value = BoolValue;
				break;
			case VariableType.GameObject:
				((FsmGameObject)NamedVar).Value = GameObject;
				break;
			case VariableType.String:
				((FsmString)NamedVar).Value = StringValue;
				break;
			case VariableType.Vector2:
				((FsmVector2)NamedVar).Value = Vector2Value;
				break;
			case VariableType.Vector3:
				((FsmVector3)NamedVar).Value = Vector3Value;
				break;
			case VariableType.Rect:
				((FsmRect)NamedVar).Value = RectValue;
				break;
			case VariableType.Quaternion:
				((FsmQuaternion)NamedVar).Value = QuaternionValue;
				break;
			case VariableType.Object:
			{
				FsmObject fsmObject = (FsmObject)NamedVar;
				fsmObject.Value = ObjectValue;
				fsmObject.ObjectType = ObjectType;
				ObjectValue = fsmObject.Value;
				break;
			}
			case VariableType.Material:
				((FsmMaterial)NamedVar).Value = ObjectValue as Material;
				break;
			case VariableType.Texture:
				((FsmTexture)NamedVar).Value = ObjectValue as Texture;
				break;
			case VariableType.Color:
				((FsmColor)NamedVar).Value = ColorValue;
				break;
			case VariableType.Enum:
			{
				FsmEnum fsmEnum = (FsmEnum)NamedVar;
				fsmEnum.Value = EnumValue;
				fsmEnum.EnumType = ObjectType;
				EnumValue = fsmEnum.Value;
				break;
			}
			case VariableType.Array:
			{
				FsmArray fsmArray = (FsmArray)NamedVar;
				fsmArray.Values = ArrayValue;
				fsmArray.ObjectType = ObjectType;
				break;
			}
			}
		}

		public int CompareTo(object obj)
		{
			if (obj is FsmVariable fsmVariable)
			{
				return string.Compare(Name, fsmVariable.Name, StringComparison.CurrentCulture);
			}
			return 0;
		}

		public static int CompareByType(FsmVariable var1, FsmVariable var2)
		{
			if (var1 == null)
			{
				if (var2 == null)
				{
					return 0;
				}
				return -1;
			}
			if (var2 != null)
			{
				string strA = var1.Type.ToString();
				string strB = var2.Type.ToString();
				int num = string.Compare(strA, strB, StringComparison.CurrentCulture);
				if (num == 0)
				{
					return var1.CompareTo(var2);
				}
				return num;
			}
			return 1;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != typeof(FsmVariable))
			{
				return false;
			}
			return Equals((FsmVariable)obj);
		}

		public bool Equals(FsmVariable other)
		{
			if (other == null)
			{
				return false;
			}
			if (this == other)
			{
				return true;
			}
			return object.Equals(other.Name, Name);
		}

		public override int GetHashCode()
		{
			if (Name == null)
			{
				return 0;
			}
			return Name.GetHashCode();
		}

		public List<FsmVariable> GetAllVariablesList()
		{
			return GetFsmVariableList(owner.Object, Fsm);
		}

		public static List<FsmVariable> GetUnsortedFsmVariableList(UnityEngine.Object owner, Fsm subFsm, bool pruneEmpty = true)
		{
			List<FsmVariable> list = new List<FsmVariable>();
			FsmVariables variables = GetVariables(owner, subFsm);
			if (variables == null)
			{
				return list;
			}
			string text = "variables.{0}.Array.data[{1}]";
			if (owner is PlayMakerFSM || owner is FsmTemplate)
			{
				text = "fsm." + text;
			}
			for (int i = 0; i < variables.ObjectVariables.Length; i++)
			{
				list.Add(new FsmVariable(owner, variables.ObjectVariables[i])
				{
					PropertyPath = string.Format(text, "objectVariables", i)
				});
			}
			for (int j = 0; j < variables.MaterialVariables.Length; j++)
			{
				list.Add(new FsmVariable(owner, variables.MaterialVariables[j])
				{
					PropertyPath = string.Format(text, "materialVariables", j)
				});
			}
			for (int k = 0; k < variables.TextureVariables.Length; k++)
			{
				list.Add(new FsmVariable(owner, variables.TextureVariables[k])
				{
					PropertyPath = string.Format(text, "textureVariables", k)
				});
			}
			for (int l = 0; l < variables.FloatVariables.Length; l++)
			{
				list.Add(new FsmVariable(owner, variables.FloatVariables[l])
				{
					PropertyPath = string.Format(text, "floatVariables", l)
				});
			}
			for (int m = 0; m < variables.IntVariables.Length; m++)
			{
				list.Add(new FsmVariable(owner, variables.IntVariables[m])
				{
					PropertyPath = string.Format(text, "intVariables", m)
				});
			}
			for (int n = 0; n < variables.BoolVariables.Length; n++)
			{
				list.Add(new FsmVariable(owner, variables.BoolVariables[n])
				{
					PropertyPath = string.Format(text, "boolVariables", n)
				});
			}
			for (int num = 0; num < variables.StringVariables.Length; num++)
			{
				list.Add(new FsmVariable(owner, variables.StringVariables[num])
				{
					PropertyPath = string.Format(text, "stringVariables", num)
				});
			}
			for (int num2 = 0; num2 < variables.GameObjectVariables.Length; num2++)
			{
				list.Add(new FsmVariable(owner, variables.GameObjectVariables[num2])
				{
					PropertyPath = string.Format(text, "gameObjectVariables", num2)
				});
			}
			for (int num3 = 0; num3 < variables.Vector2Variables.Length; num3++)
			{
				list.Add(new FsmVariable(owner, variables.Vector2Variables[num3])
				{
					PropertyPath = string.Format(text, "vector2Variables", num3)
				});
			}
			for (int num4 = 0; num4 < variables.Vector3Variables.Length; num4++)
			{
				list.Add(new FsmVariable(owner, variables.Vector3Variables[num4])
				{
					PropertyPath = string.Format(text, "vector3Variables", num4)
				});
			}
			for (int num5 = 0; num5 < variables.RectVariables.Length; num5++)
			{
				list.Add(new FsmVariable(owner, variables.RectVariables[num5])
				{
					PropertyPath = string.Format(text, "rectVariables", num5)
				});
			}
			for (int num6 = 0; num6 < variables.QuaternionVariables.Length; num6++)
			{
				list.Add(new FsmVariable(owner, variables.QuaternionVariables[num6])
				{
					PropertyPath = string.Format(text, "quaternionVariables", num6)
				});
			}
			for (int num7 = 0; num7 < variables.ColorVariables.Length; num7++)
			{
				list.Add(new FsmVariable(owner, variables.ColorVariables[num7])
				{
					PropertyPath = string.Format(text, "colorVariables", num7)
				});
			}
			for (int num8 = 0; num8 < variables.ArrayVariables.Length; num8++)
			{
				list.Add(new FsmVariable(owner, variables.ArrayVariables[num8])
				{
					PropertyPath = string.Format(text, "arrayVariables", num8)
				});
			}
			for (int num9 = 0; num9 < variables.EnumVariables.Length; num9++)
			{
				list.Add(new FsmVariable(owner, variables.EnumVariables[num9])
				{
					PropertyPath = string.Format(text, "enumVariables", num9)
				});
			}
			if (variables.CategoryIDs.Length != list.Count)
			{
				int[] array = new int[Mathf.Max(list.Count, variables.CategoryIDs.Length)];
				for (int num10 = 0; num10 < variables.CategoryIDs.Length; num10++)
				{
					array[num10] = variables.CategoryIDs[num10];
				}
				variables.CategoryIDs = array;
			}
			foreach (FsmVariable item in list)
			{
				item.GetCategory();
			}
			if (pruneEmpty)
			{
				list.RemoveAll((FsmVariable x) => string.IsNullOrEmpty(x.Name));
				list = (from x in list
					group x by x.Name into y
					select y.First()).ToList();
			}
			return list;
		}

		public static List<FsmVariable> GetUnsortedFsmVariableList(Owner owner, bool pruneEmpty = true)
		{
			List<FsmVariable> list = new List<FsmVariable>();
			FsmVariables fsmVariables = owner.FsmVariables;
			if (fsmVariables == null)
			{
				return list;
			}
			string text = "variables.{0}.Array.data[{1}]";
			if (owner.IsPlayMakerFSM || owner.IsFsmTemplate)
			{
				text = "fsm." + text;
			}
			for (int i = 0; i < fsmVariables.ObjectVariables.Length; i++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.ObjectVariables[i])
				{
					PropertyPath = string.Format(text, "objectVariables", i)
				});
			}
			for (int j = 0; j < fsmVariables.MaterialVariables.Length; j++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.MaterialVariables[j])
				{
					PropertyPath = string.Format(text, "materialVariables", j)
				});
			}
			for (int k = 0; k < fsmVariables.TextureVariables.Length; k++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.TextureVariables[k])
				{
					PropertyPath = string.Format(text, "textureVariables", k)
				});
			}
			for (int l = 0; l < fsmVariables.FloatVariables.Length; l++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.FloatVariables[l])
				{
					PropertyPath = string.Format(text, "floatVariables", l)
				});
			}
			for (int m = 0; m < fsmVariables.IntVariables.Length; m++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.IntVariables[m])
				{
					PropertyPath = string.Format(text, "intVariables", m)
				});
			}
			for (int n = 0; n < fsmVariables.BoolVariables.Length; n++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.BoolVariables[n])
				{
					PropertyPath = string.Format(text, "boolVariables", n)
				});
			}
			for (int num = 0; num < fsmVariables.StringVariables.Length; num++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.StringVariables[num])
				{
					PropertyPath = string.Format(text, "stringVariables", num)
				});
			}
			for (int num2 = 0; num2 < fsmVariables.GameObjectVariables.Length; num2++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.GameObjectVariables[num2])
				{
					PropertyPath = string.Format(text, "gameObjectVariables", num2)
				});
			}
			for (int num3 = 0; num3 < fsmVariables.Vector2Variables.Length; num3++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.Vector2Variables[num3])
				{
					PropertyPath = string.Format(text, "vector2Variables", num3)
				});
			}
			for (int num4 = 0; num4 < fsmVariables.Vector3Variables.Length; num4++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.Vector3Variables[num4])
				{
					PropertyPath = string.Format(text, "vector3Variables", num4)
				});
			}
			for (int num5 = 0; num5 < fsmVariables.RectVariables.Length; num5++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.RectVariables[num5])
				{
					PropertyPath = string.Format(text, "rectVariables", num5)
				});
			}
			for (int num6 = 0; num6 < fsmVariables.QuaternionVariables.Length; num6++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.QuaternionVariables[num6])
				{
					PropertyPath = string.Format(text, "quaternionVariables", num6)
				});
			}
			for (int num7 = 0; num7 < fsmVariables.ColorVariables.Length; num7++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.ColorVariables[num7])
				{
					PropertyPath = string.Format(text, "colorVariables", num7)
				});
			}
			for (int num8 = 0; num8 < fsmVariables.ArrayVariables.Length; num8++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.ArrayVariables[num8])
				{
					PropertyPath = string.Format(text, "arrayVariables", num8)
				});
			}
			for (int num9 = 0; num9 < fsmVariables.EnumVariables.Length; num9++)
			{
				list.Add(new FsmVariable(owner, fsmVariables.EnumVariables[num9])
				{
					PropertyPath = string.Format(text, "enumVariables", num9)
				});
			}
			if (fsmVariables.CategoryIDs.Length != list.Count)
			{
				int[] array = new int[Mathf.Max(list.Count, fsmVariables.CategoryIDs.Length)];
				for (int num10 = 0; num10 < fsmVariables.CategoryIDs.Length; num10++)
				{
					array[num10] = fsmVariables.CategoryIDs[num10];
				}
				fsmVariables.CategoryIDs = array;
			}
			foreach (FsmVariable item in list)
			{
				item.GetCategory();
			}
			if (pruneEmpty)
			{
				list.RemoveAll((FsmVariable x) => string.IsNullOrEmpty(x.Name));
				list = (from x in list
					group x by x.Name into y
					select y.First()).ToList();
			}
			return list;
		}

		public static FsmVariables GetVariables(UnityEngine.Object owner, Fsm subFsm = null)
		{
			if (subFsm != null)
			{
				return subFsm.Variables;
			}
			PlayMakerFSM playMakerFSM = owner as PlayMakerFSM;
			if (playMakerFSM != null)
			{
				return playMakerFSM.FsmVariables;
			}
			FsmTemplate fsmTemplate = owner as FsmTemplate;
			if (fsmTemplate != null)
			{
				return fsmTemplate.fsm.Variables;
			}
			PlayMakerGlobals playMakerGlobals = owner as PlayMakerGlobals;
			if (playMakerGlobals != null)
			{
				return playMakerGlobals.Variables;
			}
			return null;
		}

		public static List<FsmVariable> GetFsmVariableList(UnityEngine.Object owner, Fsm subFsm = null)
		{
			return (from i in GetUnsortedFsmVariableList(owner, subFsm)
				orderby i.GetCategory() + "_" + i.Name
				select i).ToList();
		}

		public static List<FsmVariable> GetFsmVariableList(Owner owner)
		{
			return (from i in GetUnsortedFsmVariableList(owner)
				orderby i.GetCategory() + "_" + i.Name
				select i).ToList();
		}

		public static List<FsmVariable> GetUnsortedInputVariablesList(Owner owner, Fsm subFsm = null)
		{
			List<FsmVariable> list = (from x in GetUnsortedFsmVariableList(owner)
				where x.IsInput
				select x).ToList();
			foreach (FsmVariable item in list)
			{
				item.InputSection = true;
			}
			return list;
		}

		public static List<FsmVariable> GetUnsortedOutputVariablesList(Owner owner, Fsm subFsm = null)
		{
			List<FsmVariable> list = (from x in GetUnsortedFsmVariableList(owner)
				where x.IsOutput
				select x).ToList();
			foreach (FsmVariable item in list)
			{
				item.OutputSection = true;
			}
			return list;
		}

		public static List<FsmVariable> SortByName(FsmVariables variables, List<FsmVariable> fsmVariables)
		{
			return fsmVariables.OrderBy((FsmVariable i) => i.GetCategory() + "_" + i.Name).ToList();
		}

		public static List<FsmVariable> SortByType(FsmVariables variables, List<FsmVariable> fsmVariables)
		{
			return fsmVariables.OrderBy((FsmVariable i) => i.GetCategory() + "_" + i.Type).ToList();
		}

		public static FsmVariable GetVariable(List<FsmVariable> variables, string name)
		{
			foreach (FsmVariable variable in variables)
			{
				if (variable.Name == name)
				{
					return variable;
				}
			}
			return null;
		}

		public static VariableType GetVariableType(List<FsmVariable> variables, string name)
		{
			return GetVariable(variables, name)?.Type ?? VariableType.Unknown;
		}

		public static bool VariableNameUsed(List<FsmVariable> variables, string name)
		{
			foreach (FsmVariable variable in variables)
			{
				if (variable.Name == name)
				{
					return true;
				}
			}
			return false;
		}

		public static string GetUniqueVariableName(List<FsmVariable> variables, string name)
		{
			int num = 2;
			string text = name;
			while (VariableNameUsed(variables, name))
			{
				name = text + " " + num;
				num++;
			}
			return name;
		}

		public void Rename(string newName)
		{
			RenameVariable(FsmVariables, this, newName);
		}

		public bool IsValidRename(string newName)
		{
			if (Name == newName)
			{
				return true;
			}
			if (string.IsNullOrEmpty(newName))
			{
				return false;
			}
			return !FsmVariables.Contains(newName);
		}

		public string GetCategory()
		{
			if (!initialized)
			{
				CategoryID = FsmVariables.GetCategoryID(NamedVar);
				Category = FsmVariables.GetCategory(NamedVar);
				initialized = true;
			}
			return Category;
		}

		public void SetCategory(string category)
		{
			Category = category;
			CategoryID = FsmVariables.GetCategoryIndex(category);
			SetVariableCategory(FsmVariables, NamedVar, category);
			initialized = true;
		}

		public static void SetNewVariableCategory(FsmVariables variables, string variableName, string category)
		{
			int variableIndex = variables.GetVariableIndex(variables.GetVariable(variableName));
			if (variableIndex != -1)
			{
				variables.CategoryIDs = ArrayUtility.Insert(variables.CategoryIDs, variableIndex, 0);
			}
		}

		public static void SetVariableCategory(FsmVariables variables, NamedVariable variable, string category)
		{
			int variableIndex = variables.GetVariableIndex(variable);
			if (variableIndex != -1)
			{
				int categoryIndex = variables.GetCategoryIndex(category);
				variables.CategoryIDs[variableIndex] = categoryIndex;
			}
		}

		public void SaveCategory()
		{
			if (FsmVariables != null)
			{
				int variableIndex = FsmVariables.GetVariableIndex(NamedVar);
				if (variableIndex != -1)
				{
					FsmVariables.CategoryIDs[variableIndex] = CategoryID;
				}
			}
		}

		public static void RemapVariableCategories(FsmVariables variables, List<FsmVariable> originalVariablesList)
		{
			foreach (FsmVariable originalVariables in originalVariablesList)
			{
				originalVariables.RemapVariableCategory();
			}
		}

		public void RemapVariableCategory()
		{
			CategoryID = FsmVariables.GetCategoryIndex(Category);
			int variableIndex = FsmVariables.GetVariableIndex(NamedVar);
			int categoryIndex = FsmVariables.GetCategoryIndex(Category);
			if (variableIndex >= 0 && variableIndex < FsmVariables.CategoryIDs.Length)
			{
				FsmVariables.CategoryIDs[variableIndex] = categoryIndex;
			}
		}

		public static void ReplaceFsmVariables(Fsm fsm, List<FsmVariable> fsmVariableList)
		{
			List<string> list = new List<string>(fsm.Variables.Categories);
			foreach (FsmVariable fsmVariable in fsmVariableList)
			{
				if (fsmVariable.NamedVar != null && !string.IsNullOrEmpty(fsmVariable.Name))
				{
					fsmVariable.Apply();
					NamedVariable namedVariable = fsm.Variables.FindVariable(fsmVariable.NamedVar.Name);
					if (namedVariable != null)
					{
						namedVariable.RawValue = fsmVariable.NamedVar.RawValue;
					}
					else
					{
						fsm.Variables.AddVariable(fsmVariable.NamedVar.Copy());
					}
					if (!list.Contains(fsmVariable.Category))
					{
						list.Add(fsmVariable.Category);
					}
				}
			}
			fsm.Variables.Categories = list.ToArray();
			fsm.Variables.CategoryIDs = new int[fsmVariableList.Count];
			Dictionary<string, FsmVariable> dictionary = new Dictionary<string, FsmVariable>();
			foreach (FsmVariable fsmVariable2 in fsmVariableList)
			{
				dictionary.Add(fsmVariable2.Name, fsmVariable2);
			}
			List<string> list2 = new List<string>();
			NamedVariable[] allNamedVariables = fsm.Variables.GetAllNamedVariables();
			for (int i = 0; i < allNamedVariables.Length; i++)
			{
				NamedVariable namedVariable2 = allNamedVariables[i];
				if (dictionary.TryGetValue(namedVariable2.Name, out var value))
				{
					fsm.Variables.CategoryIDs[i] = fsm.Variables.GetCategoryIndex(value.Category);
					if (value.isOutput)
					{
						list2.Add(value.Name);
					}
				}
			}
			fsm.SetOutputVariables(list2.ToArray());
			fsm.Reload();
		}

		public void DoInspectorGUI(GUIContent label = null, bool isAsset = false)
		{
			BeginChangeCheck();
			switch (Type)
			{
			case VariableType.Float:
			case VariableType.Int:
			case VariableType.Bool:
			case VariableType.GameObject:
			case VariableType.String:
			case VariableType.Vector2:
			case VariableType.Vector3:
			case VariableType.Color:
			case VariableType.Rect:
			case VariableType.Material:
			case VariableType.Texture:
			case VariableType.Quaternion:
				DoEditorGUI(label, isAsset);
				break;
			case VariableType.Object:
			{
				ObjectPropertyDrawer objectPropertyDrawer = ObjectPropertyDrawers.GetObjectPropertyDrawer(ObjectType);
				ObjectValue = ((objectPropertyDrawer != null) ? objectPropertyDrawer.OnGUI(label, ObjectValue, !isAsset && !ownerIsPrefab) : EditorGUILayout.ObjectField(label, ObjectValue, ObjectType ?? typeof(UnityEngine.Object), !isAsset && !ownerIsPrefab));
				break;
			}
			case VariableType.Array:
				GUILayout.Label(label);
				EditFsmArraySize();
				EditFsmArrayValues();
				break;
			case VariableType.Enum:
				EnumValue = EditorGUILayout.EnumPopup(label, EnumValue);
				break;
			case VariableType.Unknown:
				Debug.LogError("Unknown variable type!");
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			EndChangeCheck();
		}

		public void DoValueGUI(GUIContent label = null, bool isAsset = false)
		{
			DoEditorGUI(label, isAsset);
		}

		public void DoEditorGUI(GUIContent label = null, bool isAsset = false, bool expandHeight = false)
		{
			if (label == null)
			{
				label = FsmEditorContent.VariableValueLabel;
				label.tooltip = Type.ToString();
			}
			BeginChangeCheck();
			switch (Type)
			{
			case VariableType.Bool:
			{
				TrueFalseOption trueFalseOption = TrueFalseOption.False;
				if (BoolValue)
				{
					trueFalseOption = TrueFalseOption.True;
				}
				BoolValue = (TrueFalseOption)(object)EditorGUILayout.EnumPopup(label, trueFalseOption) == TrueFalseOption.True;
				break;
			}
			case VariableType.Float:
				FloatValue = EditorGUILayout.FloatField(label, FloatValue);
				break;
			case VariableType.Int:
				IntValue = EditorGUILayout.IntField(label, IntValue);
				break;
			case VariableType.String:
				if (expandHeight)
				{
					GUILayout.Label(label);
					StringValue = EditorGUILayout.TextField(StringValue, GUILayout.ExpandHeight(expand: true));
				}
				else
				{
					StringValue = EditorGUILayout.TextField(label, StringValue);
				}
				break;
			case VariableType.GameObject:
				GameObject = (GameObject)EditorGUILayout.ObjectField(label, GameObject, typeof(GameObject), !isAsset && !ownerIsPrefab);
				break;
			case VariableType.Object:
			{
				if (!VariableTypeMenu.IsTypeAliased(ObjectType))
				{
					GUILayout.BeginHorizontal();
					EditorGUILayout.PrefixLabel("Object Type");
					if (GUILayout.Button(FsmEditorContent.TempContent(TypeNameShort, TypeName), EditorStyles.popup))
					{
						TypeHelpers.GenerateObjectTypesMenu(this).ShowAsContext();
					}
					GUILayout.EndHorizontal();
				}
				ObjectPropertyDrawer objectPropertyDrawer = ObjectPropertyDrawers.GetObjectPropertyDrawer(ObjectType);
				if (objectPropertyDrawer != null)
				{
					ObjectValue = objectPropertyDrawer.OnGUI(label, ObjectValue, !isAsset && !ownerIsPrefab);
				}
				else
				{
					ObjectValue = EditorGUILayout.ObjectField(label, ObjectValue, ObjectType ?? typeof(UnityEngine.Object), !isAsset && !ownerIsPrefab);
				}
				break;
			}
			case VariableType.Material:
				ObjectValue = EditorGUILayout.ObjectField(label, ObjectValue, typeof(Material), !isAsset && !ownerIsPrefab);
				break;
			case VariableType.Texture:
				ObjectValue = EditorGUILayout.ObjectField(label, ObjectValue, typeof(Texture), !isAsset && !ownerIsPrefab);
				break;
			case VariableType.Vector2:
				Vector2Value = EditorGUILayout.Vector2Field(label.text, Vector2Value);
				break;
			case VariableType.Vector3:
				Vector3Value = EditorGUILayout.Vector3Field(label.text, Vector3Value);
				break;
			case VariableType.Rect:
				RectValue = EditorGUILayout.RectField(label, RectValue);
				break;
			case VariableType.Quaternion:
				QuaternionValue = FsmEditorGUILayout.QuaternionField(label.text, QuaternionValue);
				break;
			case VariableType.Color:
				ColorValue = EditorGUILayout.ColorField(label, ColorValue);
				break;
			case VariableType.Enum:
				GUILayout.BeginHorizontal();
				GUILayout.Label("Enum Type", GUILayout.Width(96f));
				if (GUILayout.Button(FsmEditorContent.TempContent(TypeNameShort, TypeName), EditorStyles.popup))
				{
					TypeHelpers.GenerateEnumTypesMenu(this).ShowAsContext();
				}
				GUILayout.EndHorizontal();
				EnumValue = EditorGUILayout.EnumPopup(label, EnumValue);
				break;
			case VariableType.Array:
			{
				EditorGUI.BeginChangeCheck();
				FsmArray fsmArray = (FsmArray)NamedVar;
				VariableType variableType = (VariableType)(object)EditorGUILayout.EnumPopup(new GUIContent("Array Type"), (ArrayVariableTypesNicified)fsmArray.ElementType);
				if (variableType != fsmArray.ElementType)
				{
					fsmArray.SetType(variableType);
					ObjectType = fsmArray.ObjectType;
					Keyboard.ResetFocus();
				}
				if (fsmArray.ElementType == VariableType.Object)
				{
					GUILayout.BeginHorizontal();
					EditorGUILayout.PrefixLabel("Object Type");
					if (GUILayout.Button(FsmEditorContent.TempContent(TypeNameShort, TypeName), EditorStyles.popup))
					{
						TypeHelpers.GenerateObjectTypesMenu(this).ShowAsContext();
					}
					GUILayout.EndHorizontal();
				}
				else if (fsmArray.ElementType == VariableType.Enum)
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label("Enum Type", GUILayout.Width(96f));
					if (GUILayout.Button(FsmEditorContent.TempContent(TypeNameShort, TypeName), EditorStyles.popup))
					{
						TypeHelpers.GenerateEnumTypesMenu(this).ShowAsContext();
					}
					GUILayout.EndHorizontal();
				}
				else if (fsmArray.ElementType == VariableType.Array)
				{
					EditorGUILayout.HelpBox("Nested Arrays are not supported yet!", MessageType.Error);
					fsmArray.Resize(0);
				}
				EditFsmArraySize();
				FsmEditorGUILayout.LightDivider();
				arrayScrollViewPos = GUILayout.BeginScrollView(arrayScrollViewPos);
				EditFsmArrayValues(isAsset);
				GUILayout.EndScrollView();
				FsmEditorGUILayout.LightDivider();
				if (EditorGUI.EndChangeCheck())
				{
					fsmArray.SaveChanges();
				}
				break;
			}
			}
			EndChangeCheck();
		}

		private void EditFsmArraySize()
		{
			FsmArray fsmArray = (FsmArray)NamedVar;
			if (editingArraySize)
			{
				tempArraySize = EditorGUILayout.IntField("Size", tempArraySize);
				if (GUIUtility.keyboardControl != arrayControlID || Event.current.keyCode == KeyCode.Return)
				{
					fsmArray.Resize(tempArraySize);
					editingArraySize = false;
				}
			}
			else
			{
				tempArraySize = EditorGUILayout.IntField("Size", fsmArray.Length);
				if (tempArraySize != fsmArray.Length)
				{
					editingArraySize = true;
					arrayControlID = GUIUtility.keyboardControl;
				}
			}
		}

		public void EditFsmArrayValues(bool isAsset = false)
		{
			FsmArray fsmArray = (FsmArray)NamedVar;
			if (fsmArray.Values.Length == 0)
			{
				GUILayout.Label("[Empty]");
				return;
			}
			EditorGUI.BeginChangeCheck();
			for (int i = 0; i < fsmArray.Values.Length; i++)
			{
				string label = "Element " + i;
				switch (fsmArray.ElementType)
				{
				case VariableType.Float:
					fsmArray.Values[i] = EditorGUILayout.FloatField(label, (float)fsmArray.Values[i]);
					break;
				case VariableType.Int:
					fsmArray.Values[i] = EditorGUILayout.IntField(label, (int)fsmArray.Values[i]);
					break;
				case VariableType.Bool:
					fsmArray.Values[i] = EditorGUILayout.Toggle(label, (bool)fsmArray.Values[i]);
					break;
				case VariableType.GameObject:
					fsmArray.Values[i] = EditorGUILayout.ObjectField(label, (GameObject)fsmArray.Values[i], typeof(GameObject), !isAsset && !ownerIsPrefab);
					break;
				case VariableType.String:
					fsmArray.Values[i] = EditorGUILayout.TextField(label, ((string)fsmArray.Values[i]) ?? "");
					break;
				case VariableType.Vector2:
					fsmArray.Values[i] = EditorGUILayout.Vector2Field(label, (Vector2)fsmArray.Values[i]);
					break;
				case VariableType.Vector3:
					fsmArray.Values[i] = EditorGUILayout.Vector3Field(label, (Vector3)fsmArray.Values[i]);
					break;
				case VariableType.Color:
					fsmArray.Values[i] = EditorGUILayout.ColorField(label, (Color)fsmArray.Values[i]);
					break;
				case VariableType.Rect:
					fsmArray.Values[i] = EditorGUILayout.RectField(label, (Rect)fsmArray.Values[i]);
					break;
				case VariableType.Material:
					fsmArray.Values[i] = EditorGUILayout.ObjectField(label, (Material)fsmArray.Values[i], typeof(Material), !isAsset && !ownerIsPrefab);
					break;
				case VariableType.Texture:
					fsmArray.Values[i] = EditorGUILayout.ObjectField(label, (Texture)fsmArray.Values[i], typeof(Texture), !isAsset && !ownerIsPrefab);
					break;
				case VariableType.Quaternion:
					fsmArray.Values[i] = FsmEditorGUILayout.QuaternionField(label, (Quaternion)fsmArray.Values[i]);
					break;
				case VariableType.Object:
					fsmArray.Values[i] = EditorGUILayout.ObjectField(label, fsmArray.Values[i] as UnityEngine.Object, fsmArray.ObjectType ?? typeof(UnityEngine.Object), !isAsset && !ownerIsPrefab);
					break;
				case VariableType.Enum:
					fsmArray.Values[i] = EditorGUILayout.EnumPopup(label, (Enum)fsmArray.Values[i]);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				case VariableType.Unknown:
				case VariableType.Array:
					break;
				}
			}
			if (EditorGUI.EndChangeCheck())
			{
				fsmArray.SaveChanges();
			}
		}

		private void BeginChangeCheck()
		{
			owner.BeginEditing("Edit Variable");
		}

		private void EndChangeCheck()
		{
			if (owner.EndEditing())
			{
				UpdateVariableValue();
			}
		}

		public static void RenameVariable(FsmVariables variables, FsmVariable variable, string name)
		{
			variables.RenameVariable(variable.NamedVar, name);
			variable.Name = name;
		}
	}
}
