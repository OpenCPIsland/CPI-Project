using System;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Host : MonoBehaviour
	{
		private const int TALK_END = 69;

		public mg_dc_Anim[] Poses;

		private mg_dc_EHostPose m_pose;

		private Action m_done;

		public void SetPose(mg_dc_EHostPose _pose, Action _done = null)
		{
			m_done = _done;
			m_pose = _pose;
			for (int i = 0; i < Poses.Length; i++)
			{
				Poses[i].gameObject.SetActive(i == (int)_pose);
			}
			Poses[(int)_pose].Restart();
		}

		public void Listen()
		{
			if (m_pose == mg_dc_EHostPose.WAIT || m_pose == mg_dc_EHostPose.HELP_WAIT)
			{
				Poses[(int)m_pose].Skip(TALK_END);
			}
		}

		public void Hide()
		{
			m_done = null;
			foreach (mg_dc_Anim pose in Poses)
			{
				pose.gameObject.SetActive(false);
			}
		}

		public void Tick(float _deltaTime)
		{
			mg_dc_Anim mg_dc_Anim2 = Poses[(int)m_pose];
			if (!mg_dc_Anim2.gameObject.activeSelf)
			{
				return;
			}
			mg_dc_Anim2.Tick(_deltaTime);
			if (m_done != null && mg_dc_Anim2.IsDone)
			{
				Action done = m_done;
				m_done = null;
				done();
			}
		}
	}
}
