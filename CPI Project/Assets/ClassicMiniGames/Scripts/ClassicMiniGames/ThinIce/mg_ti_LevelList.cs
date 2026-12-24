using System;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_LevelList : mg_ti_Panel
	{
		public Button PrevButton;

		public Button NextButton;

		public Button PlayButton;

		public Button EditButton;

		public Button DeleteButton;

		public TextMeshProUGUI SlotText;

		public TextMeshProUGUI StatusText;

		public TextMeshProUGUI MessageText;

		private static readonly mg_ti_LevelData s_empty = new mg_ti_LevelData();

		private mg_ti_LevelStore m_store;

		private mg_ti_Maze m_maze;

		private int m_slot;

		private bool m_confirm;

		private string m_message;

		public event Action<mg_ti_LevelData> PlayRequested;

		public event Action<int> EditRequested;

		public event Action<int> Deleted;

		public event Action Closed;

		public int Slot
		{
			get
			{
				return m_slot;
			}
			set
			{
				m_slot = (value + mg_ti_LevelStore.SLOTS) % mg_ti_LevelStore.SLOTS;
				m_confirm = false;
				m_message = null;
				if (IsOpen)
				{
					Refresh();
				}
			}
		}

		public void Init(mg_ti_LevelStore _store, mg_ti_GameLogic _logic)
		{
			m_store = _store;
			m_maze = _logic.Maze;
			m_store.Changed += delegate
			{
				if (IsOpen)
				{
					Refresh();
				}
			};
			PrevButton.onClick.AddListener(delegate
			{
				Slot = m_slot - 1;
			});
			NextButton.onClick.AddListener(delegate
			{
				Slot = m_slot + 1;
			});
			PlayButton.onClick.AddListener(Play);
			EditButton.onClick.AddListener(Edit);
			DeleteButton.onClick.AddListener(Delete);
			CancelButton.onClick.AddListener(Back);
		}

		public override void Open()
		{
			base.Open();
			m_confirm = false;
			m_message = null;
			Refresh();
		}

		public override void Close()
		{
			if (IsOpen && m_maze != null && !m_maze.Running)
			{
				m_maze.EndGame();
			}
			base.Close();
		}

		public void Back()
		{
			if (Closed != null)
			{
				Closed();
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

		private void Refresh()
		{
			mg_ti_LevelData level = m_store.Get(m_slot);
			SlotText.text = string.Format(Text("maker_slot"), m_slot + 1);
			StatusText.text = (level != null) ? string.Format(Text("maker_goal"), level.Goal) : Text(m_store.Loaded ? "maker_empty" : "maker_loading");
			m_maze.ShowLevel(level ?? s_empty);
			SetUsable(PlayButton, level != null && level.Problem() == null);
			SetUsable(DeleteButton, level != null && m_store.Loaded);
			string text = m_confirm ? "maker_delete_confirm" : m_message;
			MessageText.text = (text != null) ? Text(text) : string.Empty;
		}

		private void Play()
		{
			mg_ti_LevelData level = m_store.Get(m_slot);
			if (level != null && PlayRequested != null)
			{
				PlayRequested(level.Clone());
			}
		}

		private void Edit()
		{
			if (EditRequested != null)
			{
				EditRequested(m_slot);
			}
		}

		private void Delete()
		{
			if (m_store.Get(m_slot) == null)
			{
				return;
			}
			if (!m_confirm)
			{
				m_confirm = true;
				Refresh();
				return;
			}
			m_confirm = false;
			if (m_store.Delete(m_slot))
			{
				m_message = "maker_deleted";
				if (Deleted != null)
				{
					Deleted(m_slot);
				}
			}
			else
			{
				m_message = "maker_no_saves";
			}
			Refresh();
		}
	}
}
