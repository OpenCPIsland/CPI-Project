using UnityEngine;

namespace ClubPenguin.Puffles
{
	[CreateAssetMenu(menuName = "Puffles/Puffle Config")]
	public class PuffleConfigDefinition : ScriptableObject
	{
		private const string RESOURCE_PATH = "Puffles/PuffleConfig";

		public int MaxOwnedPuffles = 100;

		public static PuffleConfigDefinition Instance
		{
			get
			{
				return Resources.Load<PuffleConfigDefinition>(RESOURCE_PATH);
			}
		}
	}
}
