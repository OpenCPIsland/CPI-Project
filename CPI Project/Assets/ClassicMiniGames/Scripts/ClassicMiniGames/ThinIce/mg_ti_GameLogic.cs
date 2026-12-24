using UnityEngine;

namespace ThinIce
{
	public class mg_ti_GameLogic : MonoBehaviour
	{
		public mg_ti_Maze Maze;

		private Camera m_camera;

		public Camera Camera
		{
			get
			{
				return m_camera;
			}
		}

		public void Init(Camera _camera, mg_ti_Audio _audio)
		{
			m_camera = _camera;
			Maze.Init(_audio);
			FitCamera();
		}

		public Vector2 ScreenToWorld(Vector2 _screen)
		{
			return m_camera.ScreenToWorldPoint(new Vector3(_screen.x, _screen.y, 0f - m_camera.transform.position.z));
		}

		private void Update()
		{
			FitCamera();
		}

		private void FitCamera()
		{
			if (m_camera != null)
			{
				m_camera.orthographicSize = mg_ti_Constants.WORLD_H * 0.5f * Mathf.Max(1f, mg_ti_Constants.WORLD_W / mg_ti_Constants.WORLD_H / m_camera.aspect);
			}
		}
	}
}
