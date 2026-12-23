using UnityEngine;

namespace PuffleLaunch
{
	public abstract class mg_pl_Item : MonoBehaviour, mg_pl_IClipOwner
	{
		public mg_pl_Clip Art;

		public Vector2 Size;

		private RectTransform m_rect;

		private double m_rotation;

		private double m_scaleX = 1.0;

		private double m_scaleY = 1.0;

		private bool m_moved;

		private double m_sizeX;

		private double m_sizeY;

		public double X
		{
			get;
			private set;
		}

		public double Y
		{
			get;
			private set;
		}

		public double Rotation
		{
			get
			{
				return m_rotation;
			}
			set
			{
				m_rotation = mg_pl_Math.Wrap(value);
				m_moved = true;
			}
		}

		public double Scale
		{
			get
			{
				return m_scaleY;
			}
		}

		public bool IsShown
		{
			get;
			private set;
		}

		public bool IsGone
		{
			get;
			private set;
		}

		protected mg_pl_World World
		{
			get;
			private set;
		}

		protected mg_pl_Player Player
		{
			get
			{
				return World.Player;
			}
		}

		public virtual void Setup(mg_pl_World _world)
		{
			World = _world;
			m_rect = (RectTransform)base.transform;
			X = m_rect.anchoredPosition.x;
			Y = 0f - m_rect.anchoredPosition.y;
			m_rotation = mg_pl_Math.Wrap(0f - m_rect.localEulerAngles.z);
			m_scaleX = m_rect.localScale.x;
			m_scaleY = m_rect.localScale.y;
			double num = System.Math.Abs(mg_pl_Math.MotionX(m_rotation, 1.0));
			double num2 = System.Math.Abs(mg_pl_Math.MotionY(m_rotation, 1.0));
			m_sizeX = num * (double)Size.x + num2 * (double)Size.y;
			m_sizeY = num2 * (double)Size.x + num * (double)Size.y;
			Art.Setup(this);
		}

		public abstract void Tick(double _speed);

		public void MoveTo(double _x, double _y)
		{
			X = _x;
			Y = _y;
			m_moved = true;
		}

		public void MoveBy(double _x, double _y)
		{
			MoveTo(X + _x, Y + _y);
		}

		public void SetScale(double _x, double _y)
		{
			m_scaleX = _x;
			m_scaleY = _y;
			m_moved = true;
		}

		public void TickArt()
		{
			if (IsShown && !IsGone)
			{
				Art.Tick();
			}
		}

		public void Draw()
		{
			if (IsGone)
			{
				return;
			}
			if (m_moved)
			{
				m_moved = false;
				m_rect.anchoredPosition = new Vector2((float)X, (float)(0.0 - Y));
				m_rect.localRotation = Quaternion.Euler(0f, 0f, (float)(0.0 - m_rotation));
				m_rect.localScale = new Vector3((float)m_scaleX, (float)m_scaleY, 1f);
			}
			if (IsShown)
			{
				Art.Paint(Color.white);
			}
		}

		protected bool UpdateVisible()
		{
			bool flag = World.IsOnScreen(X, Y, m_sizeX, m_sizeY);
			if (flag == IsShown)
			{
				return false;
			}
			SetShown(flag);
			return flag;
		}

		protected void SetShown(bool _shown)
		{
			if (IsShown != _shown && !IsGone)
			{
				IsShown = _shown;
				Art.SetPresent(_shown);
			}
		}

		public void Remove()
		{
			if (!IsGone)
			{
				SetShown(false);
				IsGone = true;
				base.gameObject.SetActive(false);
			}
		}

		protected double DistanceTo(mg_pl_Player _player)
		{
			return mg_pl_Math.Distance(X, Y, _player.X, _player.Y);
		}

		protected void Restart(string _still, string _label)
		{
			Art.GotoAndStop(_still);
			Art.GotoAndStop(_label);
		}

		public virtual void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
		}

		public void OnClipSound(mg_pl_ESound _sound, float _volume)
		{
			World.Audio.Play(_sound, _volume);
		}

		public string GetClipText(mg_pl_Clip _clip)
		{
			return World.GetClipText(_clip);
		}
	}
}
