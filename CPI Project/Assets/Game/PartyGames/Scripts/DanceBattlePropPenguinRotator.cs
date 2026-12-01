using UnityEngine;

namespace ClubPenguin.Game.PartyGames
{
	public class DanceBattlePropPenguinRotator : MonoBehaviour
	{
		private const float MaxSpotDistance = 2f;

		public float PenguinYAxisRotation = -51.77f;

		private void Start()
		{
			AvatarDataHandle componentInParent = GetComponentInParent<AvatarDataHandle>();
			if (componentInParent == null)
			{
				return;
			}
			Transform penguin = componentInParent.gameObject.GetComponent<Transform>();
			Vector3 forward;
			if (DanceBattleLobby.TryGetNearestSpotForward(penguin.position, MaxSpotDistance, out forward))
			{
				forward.y = 0f;
				if (forward != Vector3.zero)
				{
					penguin.rotation = Quaternion.LookRotation(forward);
					return;
				}
			}
			if (DanceBattleLobby.HasSpots)
			{
				return;
			}
			Vector3 eulerAngles = penguin.rotation.eulerAngles;
			eulerAngles.y = PenguinYAxisRotation;
			penguin.rotation = Quaternion.Euler(eulerAngles);
		}
	}
}
