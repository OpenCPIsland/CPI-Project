using System;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class Owner
	{
		public Action OnChange;

		public Action OnSavedChanges;

		private string editDescription;

		private bool isDirty;

		private bool errorCheck;

		public UnityEngine.Object Object { get; private set; }

		public PlayMakerFSM PlayMakerFSM { get; private set; }

		public FsmTemplate FsmTemplate { get; private set; }

		public PlayMakerGlobals PlayMakerGlobals { get; private set; }

		public Fsm Fsm { get; private set; }

		public Fsm SubFsm { get; private set; }

		public FsmVariables FsmVariables { get; private set; }

		public SerializedObject SerializedOwner { get; private set; }

		public bool IsPrefab { get; private set; }

		public bool IsAsset { get; private set; }

		public bool IsPlayMakerGlobals => PlayMakerGlobals != null;

		public bool IsPlayMakerFSM => PlayMakerFSM != null;

		public bool IsFsmTemplate => FsmTemplate != null;

		public bool IsOrphaned
		{
			get
			{
				if (Object == null && Fsm == null)
				{
					return SubFsm == null;
				}
				return false;
			}
		}

		public static Owner Create(object target)
		{
			if (target == null)
			{
				return new Owner();
			}
			if (target is Fsm fsm)
			{
				return new Owner(fsm);
			}
			UnityEngine.Object obj = target as UnityEngine.Object;
			if (obj != null)
			{
				return new Owner(obj);
			}
			throw new ArgumentException("Invalid Owner Type: " + target.GetType());
		}

		private Owner()
		{
		}

		private Owner(UnityEngine.Object obj)
		{
			Object = obj;
			InitDerivedProperties();
		}

		private Owner(Fsm fsm)
		{
			Fsm = fsm;
			Object = fsm.OwnerObject;
			if (Object == null)
			{
				SubFsm = Fsm;
			}
			InitDerivedProperties();
		}

		private void InitDerivedProperties()
		{
			PlayMakerFSM = Object as PlayMakerFSM;
			FsmTemplate = Object as FsmTemplate;
			PlayMakerGlobals = Object as PlayMakerGlobals;
			IsPrefab = FsmPrefabs.IsPrefab(Object);
			if (Fsm == null)
			{
				if (PlayMakerFSM != null)
				{
					Fsm = PlayMakerFSM.Fsm;
				}
				else if (FsmTemplate != null)
				{
					Fsm = FsmTemplate.fsm;
				}
			}
			if (Fsm != null)
			{
				FsmVariables = Fsm.Variables;
			}
			else if (PlayMakerGlobals != null)
			{
				FsmVariables = PlayMakerGlobals.Variables;
			}
			else if (FsmTemplate != null)
			{
				FsmVariables = FsmTemplate.fsm.Variables;
			}
			if (Object != null)
			{
				IsAsset = EditorUtility.IsPersistent(Object);
				SerializedOwner = GUIHelpers.GetSharedSerializedObject(Object);
			}
		}

		public bool IsOwner(object target)
		{
			if (target is Fsm fsm)
			{
				return Fsm == fsm;
			}
			UnityEngine.Object obj = target as UnityEngine.Object;
			if (obj != null)
			{
				return Object == obj;
			}
			return false;
		}

		public SerializedProperty FindProperty(string path)
		{
			SerializedProperty serializedProperty = SerializedOwner.FindProperty(path);
			if (serializedProperty == null)
			{
				UnityEngine.Debug.LogError(Strings.Error_Could_not_find_property_ + path);
			}
			return serializedProperty;
		}

		public void RecordObject(string action)
		{
			UndoUtility.RecordObject(Object, action);
		}

		public void BeginEditing(string edit)
		{
			if (SerializedOwner != null && SerializedOwner.targetObject != null)
			{
				SerializedOwner.Update();
			}
			editDescription = edit;
			isDirty = false;
			errorCheck = false;
			EditorGUI.BeginChangeCheck();
		}

		public void SetDirty(string edit, bool checkForErrors = false)
		{
			if (edit != null)
			{
				editDescription = edit;
			}
			isDirty = true;
			errorCheck = checkForErrors;
		}

		public bool EndEditing(bool undo = true, string edit = "")
		{
			if (EditorGUI.EndChangeCheck() || isDirty)
			{
				if (undo)
				{
					RecordObject((edit == "") ? editDescription : edit);
				}
				ApplyChanges();
				if (OnChange != null)
				{
					OnChange();
				}
				SaveChanges();
				return true;
			}
			return false;
		}

		public void ApplyChanges()
		{
			if (SerializedOwner != null && SerializedOwner.targetObject != null)
			{
				SerializedOwner.ApplyModifiedProperties();
			}
		}

		public void SaveChanges()
		{
			if (Fsm != null)
			{
				FsmEditor.SetFsmDirty(Fsm, errorCheck);
			}
			else if (PlayMakerGlobals != null)
			{
				FsmEditor.SaveGlobals(PlayMakerGlobals);
			}
			if (OnSavedChanges != null)
			{
				OnSavedChanges();
			}
		}
	}
}
