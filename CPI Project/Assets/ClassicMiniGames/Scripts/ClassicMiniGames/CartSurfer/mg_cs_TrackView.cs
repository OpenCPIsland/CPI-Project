using System;
using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_TrackView : MonoBehaviour
	{
		[Serializable]
		public class Piece
		{
			public mg_cs_ETrack Track;

			public mg_cs_Anim Anim;

			public bool Mirrored;

			public int CornerStart;

			public int CornerStop;
		}

		public Piece[] Pieces;

		private Piece m_piece;

		public int Frame
		{
			get
			{
				return m_piece.Anim.Frame + 1;
			}
		}

		public bool IsLastFrame
		{
			get
			{
				return m_piece.Anim.IsLast;
			}
		}

		public bool IsCornerStart
		{
			get
			{
				return Frame == m_piece.CornerStart;
			}
		}

		public bool IsCornerStop
		{
			get
			{
				return Frame == m_piece.CornerStop;
			}
		}

		public void Show(mg_cs_ETrack _track)
		{
			if (m_piece != null && m_piece.Track == _track)
			{
				return;
			}
			m_piece = Array.Find(Pieces, (Piece _piece) => _piece.Track == _track);
			foreach (Piece piece in Pieces)
			{
				piece.Anim.gameObject.SetActive(piece.Anim == m_piece.Anim);
			}
			m_piece.Anim.transform.localScale = new Vector3(m_piece.Mirrored ? (-1f) : 1f, 1f, 1f);
			m_piece.Anim.Play();
		}

		public void Clear()
		{
			m_piece = null;
		}

		public void Step()
		{
			m_piece.Anim.Step();
		}
	}
}
