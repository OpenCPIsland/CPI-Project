using System;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_LevelMaker : mg_ti_Panel
	{
		public mg_ti_MakerTool[] Tools;

		public Button PlayButton;

		public Button TestButton;

		public Button SaveButton;

		public Button ClearButton;

		public TextMeshProUGUI SavesText;

		public Button PrevButton;

		public Button NextButton;

		public TextMeshProUGUI SlotText;

		public TextMeshProUGUI GoalText;

		public TextMeshProUGUI MessageText;

		public RectTransform Cursor;

		public TextMeshProUGUI ToolText;

		private readonly mg_ti_LevelData[] m_work = new mg_ti_LevelData[mg_ti_LevelStore.SLOTS];

		private readonly bool[] m_verified = new bool[mg_ti_LevelStore.SLOTS];

		private mg_ti_LevelStore m_store;

		private mg_ti_GameLogic m_logic;

		private mg_ti_Maze m_maze;

		private int m_slot;

		private int m_tool;

		private int m_row = 7;

		private int m_column = 9;

		private int m_lastRow = -1;

		private int m_lastColumn = -1;

		private bool m_dragging;

		private bool m_secretMode;

		private float m_repeat;

		private Vector2 m_lastMove;

		private string m_message;

		private float m_messageTimer;

		private string m_pendingMessage;

		private bool m_seenLoad;

		private int m_goal = -1;

		public event Action<mg_ti_LevelData> PlayRequested;

		public event Action<mg_ti_LevelData> TestRequested;

		public event Action Closed;

		public void Init(mg_ti_LevelStore _store, mg_ti_GameLogic _logic)
		{
			m_store = _store;
			m_logic = _logic;
			m_maze = _logic.Maze;
			m_store.Changed += delegate
			{
				if (!m_seenLoad && m_store.Loaded)
				{
					m_seenLoad = true;
					for (int k = 0; k < m_work.Length; k++)
					{
						m_work[k] = null;
					}
				}
				if (IsOpen)
				{
					SetSlot(m_slot);
				}
			};
			for (int i = 0; i < Tools.Length; i++)
			{
				int tool = i;
				Tools[i].Button.onClick.AddListener(delegate
				{
					SelectTool(tool);
				});
			}
			PlayButton.onClick.AddListener(Play);
			TestButton.onClick.AddListener(Test);
			SaveButton.onClick.AddListener(Save);
			ClearButton.onClick.AddListener(ClearLevel);
			PrevButton.onClick.AddListener(delegate
			{
				SetSlot(m_slot - 1);
			});
			NextButton.onClick.AddListener(delegate
			{
				SetSlot(m_slot + 1);
			});
			CancelButton.onClick.AddListener(Back);
		}

		public override void Open()
		{
			base.Open();
			m_dragging = false;
			m_lastRow = -1;
			SetSlot(m_slot);
			SelectTool(m_tool);
		}

		public override void Close()
		{
			if (IsOpen && m_maze != null && !m_maze.Running)
			{
				m_maze.EndGame();
			}
			base.Close();
		}

		public int Slot
		{
			get
			{
				return m_slot;
			}
			set
			{
				m_slot = (value + mg_ti_LevelStore.SLOTS) % mg_ti_LevelStore.SLOTS;
			}
		}

		public void Forget(int _slot)
		{
			m_work[_slot] = null;
			m_verified[_slot] = false;
		}

		public void TestFinished(bool _solved)
		{
			m_verified[m_slot] = _solved;
			m_pendingMessage = _solved ? "maker_beaten" : "maker_failed";
		}

		public void Back()
		{
			if (Closed != null)
			{
				Closed();
			}
		}

		private mg_ti_LevelData Work
		{
			get
			{
				if (m_work[m_slot] == null)
				{
					mg_ti_LevelData mg_ti_LevelData = m_store.Get(m_slot);
					m_work[m_slot] = (mg_ti_LevelData != null) ? mg_ti_LevelData.Clone() : new mg_ti_LevelData();
					m_verified[m_slot] = mg_ti_LevelData != null;
				}
				return m_work[m_slot];
			}
		}

		private static string Text(string _token)
		{
			if (!Service.IsSet<Localizer>())
			{
				return _token;
			}
			return Service.Get<Localizer>().GetTokenTranslation(mg_ti_Constants.TOKEN_PREFIX + _token);
		}

		private void Message(string _token)
		{
			m_message = _token;
			m_messageTimer = mg_ti_Constants.MESSAGE_TIME;
			MessageText.text = (_token != null) ? Text(_token) : string.Empty;
		}

		private void SetSlot(int _slot)
		{
			m_slot = (_slot + mg_ti_LevelStore.SLOTS) % mg_ti_LevelStore.SLOTS;
			SlotText.text = string.Format(Text("maker_slot"), m_slot + 1);
			Message(m_pendingMessage ?? ((m_store.Get(m_slot) == null) ? "maker_empty" : null));
			m_pendingMessage = null;
			m_goal = -1;
			Refresh();
		}

		private void SelectTool(int _tool)
		{
			m_tool = (_tool + Tools.Length) % Tools.Length;
			for (int i = 0; i < Tools.Length; i++)
			{
				Tools[i].Select(i == m_tool);
			}
			if (ToolText != null)
			{
				ToolText.text = Text("maker_tool_" + Tools[m_tool].name.Replace("Tool_", string.Empty).ToLowerInvariant());
			}
		}

		private void Refresh()
		{
			m_maze.ShowLevel(Work);
			int goal = Work.Goal;
			if (goal != m_goal)
			{
				m_goal = goal;
				GoalText.text = string.Format(Text("maker_goal"), goal);
			}
			SetUsable(PlayButton, m_store.Get(m_slot) != null && m_store.Get(m_slot).Problem() == null);
			SetUsable(SaveButton, m_store.Loaded && m_store.SavesLeft > 0);
			SavesText.text = string.Format(Text("maker_saves_left"), m_store.SavesLeft);
		}

		private void Changed()
		{
			m_verified[m_slot] = false;
			if (m_message == "maker_beaten" || m_message == "maker_saved")
			{
				Message(null);
			}
			Refresh();
		}

		private void Play()
		{
			mg_ti_LevelData mg_ti_LevelData = m_store.Get(m_slot);
			if (mg_ti_LevelData == null)
			{
				return;
			}
			string text = mg_ti_LevelData.Problem();
			if (text != null)
			{
				Message(text);
			}
			else if (PlayRequested != null)
			{
				PlayRequested(mg_ti_LevelData.Clone());
			}
		}

		private void Test()
		{
			string text = Work.Problem();
			if (text != null)
			{
				Message(text);
			}
			else if (TestRequested != null)
			{
				TestRequested(Work.Clone());
			}
		}

		private void Save()
		{
			if (!m_store.Loaded)
			{
				Message("maker_loading");
				return;
			}
			if (!m_store.Save(m_slot, Work))
			{
				Message("maker_no_saves");
				return;
			}
			m_work[m_slot] = null;
			m_pendingMessage = "maker_saved";
			SetSlot(m_slot);
		}

		private void ClearLevel()
		{
			Work.Clear();
			Changed();
		}

		private void Paint(int _row, int _column, bool _press)
		{
			Paint(_row, _column, _press, false);
		}

		private void Paint(int _row, int _column, bool _press, bool _erase)
		{
			if (!mg_ti_Board.Inside(_row, _column))
			{
				return;
			}
			mg_ti_LevelData work = Work;
			mg_ti_MakerTool mg_ti_MakerTool = Tools[m_tool];
			switch (_erase ? mg_ti_EMakerTool.Erase : mg_ti_MakerTool.Tool)
			{
			case mg_ti_EMakerTool.Tile:
				if (work.Cells[_row, _column] == mg_ti_MakerTool.Tile)
				{
					return;
				}
				if (mg_ti_LevelData.IsKey(mg_ti_MakerTool.Tile) && !mg_ti_LevelData.IsKey(work.Cells[_row, _column]) && work.KeyCount >= 1)
				{
					Message("maker_one_key");
					return;
				}
				if (mg_ti_MakerTool.Tile == mg_ti_ETile.Warp && work.Find(mg_ti_ETile.Warp).Count >= 2)
				{
					Message("maker_warp_pairs");
					return;
				}
				if (work.Cells[_row, _column] == mg_ti_ETile.Empty && work.TileCount >= mg_ti_LevelData.MAX_TILES)
				{
					Message("maker_too_many");
					return;
				}
				work.Cells[_row, _column] = mg_ti_MakerTool.Tile;
				if (!mg_ti_LevelData.CanHide(mg_ti_MakerTool.Tile))
				{
					work.Secret[_row, _column] = false;
				}
				break;
			case mg_ti_EMakerTool.Secret:
				if (_press)
				{
					m_secretMode = work.Cells[_row, _column] == mg_ti_ETile.Empty || !work.Secret[_row, _column];
				}
				if (m_secretMode && work.Cells[_row, _column] == mg_ti_ETile.Empty)
				{
					if (work.TileCount >= mg_ti_LevelData.MAX_TILES)
					{
						Message("maker_too_many");
						return;
					}
					work.Cells[_row, _column] = mg_ti_ETile.Ice;
				}
				else if (!mg_ti_LevelData.CanHide(work.Cells[_row, _column]))
				{
					if (_press)
					{
						Message("maker_secret_tiles");
					}
					return;
				}
				else if (work.Secret[_row, _column] == m_secretMode)
				{
					return;
				}
				work.Secret[_row, _column] = m_secretMode;
				break;
			case mg_ti_EMakerTool.Erase:
				if (work.Cells[_row, _column] == mg_ti_ETile.Empty && !(work.BlockRow == _row && work.BlockColumn == _column) && !(work.StartRow == _row && work.StartColumn == _column))
				{
					return;
				}
				work.Cells[_row, _column] = mg_ti_ETile.Empty;
				work.Secret[_row, _column] = false;
				if (work.StartRow == _row && work.StartColumn == _column)
				{
					work.StartRow = -1;
					work.StartColumn = -1;
				}
				if (work.BlockRow == _row && work.BlockColumn == _column)
				{
					work.BlockRow = -1;
					work.BlockColumn = -1;
				}
				break;
			case mg_ti_EMakerTool.Block:
				if (!_press)
				{
					return;
				}
				if (work.BlockRow == _row && work.BlockColumn == _column)
				{
					work.BlockRow = -1;
					work.BlockColumn = -1;
				}
				else
				{
					work.BlockRow = _row;
					work.BlockColumn = _column;
				}
				break;
			case mg_ti_EMakerTool.Start:
				if (!_press)
				{
					return;
				}
				if (work.StartRow == _row && work.StartColumn == _column)
				{
					work.StartRow = -1;
					work.StartColumn = -1;
				}
				else
				{
					work.StartRow = _row;
					work.StartColumn = _column;
				}
				break;
			}
			Changed();
		}

		private bool PointerCell(Vector2 _screen, out int _row, out int _column)
		{
			Vector3 vector = m_maze.Board.transform.InverseTransformPoint(m_logic.ScreenToWorld(_screen));
			_column = Mathf.RoundToInt(vector.x);
			_row = Mathf.RoundToInt(0f - vector.y);
			return mg_ti_Board.Inside(_row, _column);
		}

		private void Update()
		{
			if (m_maze == null || m_maze.Running)
			{
				return;
			}
			if (m_message != null)
			{
				m_messageTimer -= Time.unscaledDeltaTime;
				if (m_messageTimer <= 0f)
				{
					Message(null);
				}
			}
			ReadPointer();
			ReadKeys();
			PlaceCursor();
		}

		private void ReadPointer()
		{
			Vector2 screen = Vector2.zero;
			bool flag = false;
			bool flag2 = false;
			bool erase = false;
			Touchscreen current = Touchscreen.current;
			Mouse current2 = Mouse.current;
			if (current != null && current.primaryTouch.press.isPressed)
			{
				screen = current.primaryTouch.position.ReadValue();
				flag = true;
				flag2 = current.primaryTouch.press.wasPressedThisFrame;
			}
			else if (current2 != null)
			{
				screen = current2.position.ReadValue();
				flag = current2.leftButton.isPressed || current2.rightButton.isPressed;
				flag2 = current2.leftButton.wasPressedThisFrame || current2.rightButton.wasPressedThisFrame;
				erase = current2.rightButton.isPressed && !current2.leftButton.isPressed;
				int row;
				int column;
				if (current2.delta.ReadValue().sqrMagnitude > 0.5f && PointerCell(screen, out row, out column))
				{
					m_row = row;
					m_column = column;
				}
			}
			if (!flag)
			{
				m_dragging = false;
				m_lastRow = -1;
				return;
			}
			int row2;
			int column2;
			if (!PointerCell(screen, out row2, out column2))
			{
				if (flag2)
				{
					m_dragging = false;
				}
				return;
			}
			if (flag2)
			{
				m_dragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
			}
			if (m_dragging && (row2 != m_lastRow || column2 != m_lastColumn))
			{
				m_row = row2;
				m_column = column2;
				Paint(row2, column2, flag2, erase);
				m_lastRow = row2;
				m_lastColumn = column2;
			}
		}

		private void ReadKeys()
		{
			Vector2 vector = Vector2.zero;
			bool flag = false;
			int num = 0;
			Keyboard current = Keyboard.current;
			if (current != null)
			{
				vector.x += (current.rightArrowKey.isPressed || current.dKey.isPressed) ? 1f : 0f;
				vector.x -= (current.leftArrowKey.isPressed || current.aKey.isPressed) ? 1f : 0f;
				vector.y += (current.upArrowKey.isPressed || current.wKey.isPressed) ? 1f : 0f;
				vector.y -= (current.downArrowKey.isPressed || current.sKey.isPressed) ? 1f : 0f;
				flag |= current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame;
				num += current.eKey.wasPressedThisFrame ? 1 : 0;
				num -= current.qKey.wasPressedThisFrame ? 1 : 0;
				if (current.tKey.wasPressedThisFrame)
				{
					Test();
				}
			}
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector2 = item.dpad.ReadValue();
				if (vector2 == Vector2.zero && item.leftStick.ReadValue().magnitude > mg_ti_Constants.STICK_DEAD_ZONE)
				{
					vector2 = item.leftStick.ReadValue();
				}
				vector += vector2;
				flag |= item.buttonSouth.wasPressedThisFrame;
				num += item.rightShoulder.wasPressedThisFrame ? 1 : 0;
				num -= item.leftShoulder.wasPressedThisFrame ? 1 : 0;
				if (item.startButton.wasPressedThisFrame)
				{
					Test();
				}
				if (item.buttonWest.wasPressedThisFrame)
				{
					Save();
				}
				if (item.buttonNorth.wasPressedThisFrame)
				{
					Play();
				}
			}
			if (num != 0)
			{
				SelectTool(m_tool + num);
			}
			if (vector != Vector2.zero)
			{
				vector = (Mathf.Abs(vector.x) > Mathf.Abs(vector.y)) ? new Vector2(Mathf.Sign(vector.x), 0f) : new Vector2(0f, Mathf.Sign(vector.y));
			}
			m_repeat -= Time.unscaledDeltaTime;
			if (vector != Vector2.zero && (vector != m_lastMove || m_repeat <= 0f))
			{
				m_column = Mathf.Clamp(m_column + (int)vector.x, 0, mg_ti_Board.COLUMNS - 1);
				m_row = Mathf.Clamp(m_row - (int)vector.y, 0, mg_ti_Board.ROWS - 1);
				m_repeat = (vector != m_lastMove) ? mg_ti_Constants.NAV_REPEAT : (mg_ti_Constants.NAV_REPEAT * 0.3f);
			}
			m_lastMove = vector;
			if (flag)
			{
				Paint(m_row, m_column, true);
			}
		}

		private void PlaceCursor()
		{
			if (Cursor == null || m_logic.Camera == null)
			{
				return;
			}
			Vector3 position = m_maze.Board.transform.TransformPoint(new Vector3(m_column, -m_row, 0f));
			Vector3 vector = m_logic.Camera.WorldToScreenPoint(position);
			RectTransform rectTransform = (RectTransform)Cursor.parent;
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			Camera cam = (componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null;
			Vector2 localPoint;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, cam, out localPoint))
			{
				Cursor.anchoredPosition = localPoint;
			}
		}
	}
}
