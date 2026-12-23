using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_WaterStone : MonoBehaviour
	{
		public Image Light;

		public Image Dark;

		public Sprite[] LightShapes;

		public Sprite[] DarkShapes;

		public mg_cj_Flipbook Foam;

		public int Shape
		{
			get;
			private set;
		}

		public void SetShape(int _shape)
		{
			Shape = _shape;
			Light.sprite = LightShapes[_shape];
			Dark.sprite = DarkShapes[_shape];
		}

		public void SetLit(bool _lit)
		{
			Light.enabled = _lit;
			Dark.enabled = !_lit;
		}

		public void Tick()
		{
			Foam.Tick();
		}
	}
}
