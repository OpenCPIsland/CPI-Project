using System;
using System.Collections.Generic;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class HtmlNotesEditor
	{
		private class Styles
		{
			public readonly GUIStyle title;

			public readonly GUIStyle fsmName;

			public readonly GUIStyle fsmDescription;

			public Styles()
			{
				title = new GUIStyle(EditorStyles.largeLabel)
				{
					margin = new RectOffset(0, 0, 20, 10)
				};
				fsmName = new GUIStyle(EditorStyles.label)
				{
					margin = new RectOffset(0, 0, 0, 0),
					normal = 
					{
						textColor = Color.white
					}
				};
				fsmDescription = new GUIStyle(EditorStyles.label)
				{
					wordWrap = true,
					margin = new RectOffset(0, 0, 0, 10)
				};
			}
		}

		private static Styles styles;

		public Action<HtmlNotes> OnHeaderContextMenu;

		private readonly UnityEngine.Object owner;

		private readonly HtmlNotes notes;

		private EditableLabel title;

		private HtmlTextEditor htmlTextEditor;

		private string rawText;

		private readonly List<PlayMakerFSM> sceneFSMs = new List<PlayMakerFSM>();

		private readonly List<GameObject> prefabs = new List<GameObject>();

		private readonly List<FsmTemplate> templates = new List<FsmTemplate>();

		private readonly Dictionary<GameObject, List<PlayMakerFSM>> prefabFSMs = new Dictionary<GameObject, List<PlayMakerFSM>>();

		private Rect titleRect;

		public HtmlNotesEditor(UnityEngine.Object owner, HtmlNotes notes)
		{
			this.owner = owner;
			this.notes = notes;
			Init();
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Combine(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(Init));
		}

		private void Init()
		{
			title = new EditableLabel(null, notes.title);
			EditableLabel editableLabel = title;
			editableLabel.OnCommit = (Action)Delegate.Combine(editableLabel.OnCommit, new Action(ApplyChanges));
			this.htmlTextEditor = new HtmlTextEditor();
			HtmlTextEditor htmlTextEditor = this.htmlTextEditor;
			htmlTextEditor.OnCommit = (Action)Delegate.Combine(htmlTextEditor.OnCommit, new Action(ApplyChanges));
			rawText = notes.rawText;
			InitObjects();
		}

		private void InitObjects()
		{
			sceneFSMs.Clear();
			prefabs.Clear();
			templates.Clear();
			prefabFSMs.Clear();
			foreach (UnityEngine.Object @object in notes.objects)
			{
				GameObject gameObject = @object as GameObject;
				if (gameObject != null)
				{
					if (EditorUtility.IsPersistent(gameObject))
					{
						prefabs.Add(gameObject);
						prefabFSMs.Add(gameObject, new List<PlayMakerFSM>(gameObject.GetComponentsInChildren<PlayMakerFSM>()));
					}
					continue;
				}
				PlayMakerFSM playMakerFSM = @object as PlayMakerFSM;
				if (playMakerFSM != null)
				{
					sceneFSMs.Add(playMakerFSM);
					continue;
				}
				FsmTemplate fsmTemplate = @object as FsmTemplate;
				if (fsmTemplate != null)
				{
					templates.Add(fsmTemplate);
				}
			}
			GUIHelpers.SafeRepaint();
		}

		public void OnGUI()
		{
			FsmEditorStyles.Init();
			if (styles == null)
			{
				styles = new Styles();
			}
			Event current = Event.current;
			GUILayout.BeginVertical();
			GUILayout.Space(5f);
			Rect rect = FsmEditorGUILayout.DrawSectionHeaderBackground(UnityInspectorMode: true);
			titleRect.Set(rect.x + 4f, rect.y + 3f, rect.width - 6f, rect.height - 10f);
			if (current.type == EventType.ContextClick && rect.Contains(Event.current.mousePosition) && OnHeaderContextMenu != null)
			{
				OnHeaderContextMenu(notes);
				Event.current.Use();
			}
			title.OnGUI(titleRect);
			GUILayout.Space(4f);
			rawText = htmlTextEditor.OnGUI(rawText);
			DoSceneFSMsList();
			DoPrefabsList();
			DoTemplatesList();
			GUILayout.Space(10f);
			GUILayout.EndVertical();
			HandleDrop(GUILayoutUtility.GetLastRect(), current);
		}

		public void AddSceneFSM(PlayMakerFSM fsm)
		{
			if (!EditorUtility.IsPersistent(fsm) && !sceneFSMs.Contains(fsm))
			{
				sceneFSMs.Add(fsm);
			}
		}

		private void DoSceneFSMsList()
		{
			if (sceneFSMs.Count == 0)
			{
				return;
			}
			GUILayout.Space(20f);
			foreach (PlayMakerFSM sceneFSM in sceneFSMs)
			{
				DoSceneFsmGUI(sceneFSM);
			}
		}

		private void DoSceneFsmGUI(PlayMakerFSM fsm)
		{
			GUILayout.BeginVertical();
			DoFsmSummary(fsm.Fsm, fsm.FsmTemplate);
			GUILayout.EndVertical();
			if (Event.current.type == EventType.ContextClick && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
			{
				GenericMenu genericMenu = new GenericMenu();
				GUIHelpers.AddMenuItem(genericMenu, "Move Up", selected: false, CanMoveUp(fsm), () =>
				{
					MoveUp(fsm);
				});
				GUIHelpers.AddMenuItem(genericMenu, "Move Down", selected: false, CanMoveDown(fsm), () =>
				{
					MoveDown(fsm);
				});
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent("Remove FSM Note"), on: false, () =>
				{
					RemoveFSM(fsm);
				});
				genericMenu.ShowAsContext();
				Event.current.Use();
			}
		}

		private bool CanMoveUp(PlayMakerFSM fsm)
		{
			return sceneFSMs.IndexOf(fsm) != 0;
		}

		private void MoveUp(PlayMakerFSM fsm)
		{
			int num = sceneFSMs.IndexOf(fsm);
			if (num != 0)
			{
				Undo.RecordObject(owner, "Move FSM Up");
				sceneFSMs.Remove(fsm);
				sceneFSMs.Insert(num - 1, fsm);
			}
		}

		private bool CanMoveDown(PlayMakerFSM fsm)
		{
			return sceneFSMs.IndexOf(fsm) < sceneFSMs.Count - 1;
		}

		private void MoveDown(PlayMakerFSM fsm)
		{
			int num = sceneFSMs.IndexOf(fsm);
			if (num != sceneFSMs.Count - 1)
			{
				Undo.RecordObject(owner, "Move FSM Down");
				sceneFSMs.Remove(fsm);
				sceneFSMs.Insert(num + 1, fsm);
			}
		}

		private void RemoveFSM(PlayMakerFSM fsm)
		{
			Undo.RecordObject(owner, "Remove FSM Note");
			sceneFSMs.Remove(fsm);
			ApplyChanges();
			InitObjects();
		}

		private void DoPrefabsList()
		{
			if (prefabs.Count == 0)
			{
				return;
			}
			GUILayout.Label("Prefabs", styles.title);
			foreach (GameObject prefab in prefabs)
			{
				DoPrefabGUI(prefab);
			}
		}

		private void DoPrefabGUI(GameObject prefab)
		{
			GUILayout.BeginVertical();
			foreach (PlayMakerFSM item in prefabFSMs[prefab])
			{
				DoFsmSummary(item.Fsm, item.FsmTemplate);
			}
			GUILayout.EndVertical();
			if (Event.current.type == EventType.ContextClick && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
			{
				GenericMenu genericMenu = new GenericMenu();
				genericMenu.AddItem(new GUIContent("Remove FSM Notes for " + prefab.name), on: false, () =>
				{
					RemovePrefab(prefab);
				});
				genericMenu.ShowAsContext();
				Event.current.Use();
			}
		}

		private void RemovePrefab(GameObject prefab)
		{
			Undo.RecordObject(owner, "Remove Prefab Notes");
			notes.objects.Remove(prefab);
			InitObjects();
		}

		private void DoTemplatesList()
		{
			if (templates.Count == 0)
			{
				return;
			}
			GUILayout.Label("Templates", styles.title);
			foreach (FsmTemplate template in templates)
			{
				DoTemplateGUI(template);
			}
		}

		private void DoTemplateGUI(FsmTemplate template)
		{
			GUILayout.BeginVertical();
			DoFsmSummary(template.fsm);
			GUILayout.EndVertical();
			if (Event.current.type == EventType.ContextClick && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
			{
				GenericMenu genericMenu = new GenericMenu();
				genericMenu.AddItem(new GUIContent("Remove FSM Note"), on: false, () =>
				{
					removeTemplate(template);
				});
				genericMenu.ShowAsContext();
				Event.current.Use();
			}
		}

		private void removeTemplate(FsmTemplate template)
		{
			Undo.RecordObject(owner, "Remove Template Note");
			templates.Remove(template);
			ApplyChanges();
			InitObjects();
		}

		private void DoFsmSummary(Fsm fsm, FsmTemplate usesTemplate = null)
		{
			Event current = Event.current;
			Color color = GUI.color;
			GUI.color = HtmlText.linkColor;
			GUILayout.Box(FsmUtility.GetFullFsmLabel(fsm), styles.fsmName);
			if (current.type == EventType.MouseDown && current.button == 0 && GUILayoutUtility.GetLastRect().Contains(current.mousePosition))
			{
				FsmEditor.Open(fsm);
				current.Use();
			}
			GUI.color = color;
			if (Event.current.type == EventType.Repaint)
			{
				EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);
			}
			string text = ((usesTemplate == null) ? fsm.Description : ("Template: " + usesTemplate.name));
			if (!string.IsNullOrEmpty(text))
			{
				GUILayout.Label(text, styles.fsmDescription);
				return;
			}
			GUI.enabled = false;
			GUILayout.Label("[no description]", styles.fsmDescription);
			GUI.enabled = true;
		}

		private void HandleDrop(Rect dropArea, Event evt)
		{
			EventType type = evt.type;
			if ((uint)(type - 9) <= 1u && dropArea.Contains(evt.mousePosition))
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
				if (evt.type == EventType.DragPerform)
				{
					DragAndDrop.AcceptDrag();
					AddObjects(DragAndDrop.objectReferences);
				}
			}
		}

		private void AddObjects(UnityEngine.Object[] objectReferences)
		{
			int num = 0;
			foreach (UnityEngine.Object obj in objectReferences)
			{
				PlayMakerFSM playMakerFSM = obj as PlayMakerFSM;
				if (playMakerFSM != null)
				{
					sceneFSMs.Add(playMakerFSM);
					num++;
					continue;
				}
				GameObject gameObject = obj as GameObject;
				if (gameObject != null)
				{
					PlayMakerFSM[] componentsInChildren = gameObject.GetComponentsInChildren<PlayMakerFSM>();
					if (componentsInChildren.Length == 0)
					{
						continue;
					}
					if (EditorUtility.IsPersistent(gameObject))
					{
						prefabs.Add(gameObject);
						num++;
					}
					else
					{
						sceneFSMs.AddRange(componentsInChildren);
						num += componentsInChildren.Length;
					}
				}
				FsmTemplate fsmTemplate = obj as FsmTemplate;
				if (fsmTemplate != null)
				{
					templates.Add(fsmTemplate);
					num++;
				}
			}
			if (num == 0)
			{
				Dialogs.OkDialog("Couldn't find any PlayMaker components in dropped objects!");
				return;
			}
			Undo.RecordObject(owner, "Add Objects");
			ApplyChanges();
			InitObjects();
		}

		public void ApplyChanges()
		{
			Undo.RecordObject(owner, "Edit Notes");
			notes.title = title.Text;
			notes.rawText = rawText;
			notes.objects.Clear();
			foreach (PlayMakerFSM sceneFSM in sceneFSMs)
			{
				if (!notes.objects.Contains(sceneFSM))
				{
					notes.objects.Add(sceneFSM);
				}
			}
			foreach (GameObject prefab in prefabs)
			{
				if (!notes.objects.Contains(prefab))
				{
					notes.objects.Add(prefab);
				}
			}
			foreach (FsmTemplate template in templates)
			{
				if (!notes.objects.Contains(template))
				{
					notes.objects.Add(template);
				}
			}
		}
	}
}
