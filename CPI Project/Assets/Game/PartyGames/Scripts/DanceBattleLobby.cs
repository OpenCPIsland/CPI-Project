using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Game.PartyGames
{
	[AutoStaticsCleanup]
	public partial class DanceBattleLobby : MonoBehaviour
	{
		public GameObject PlayerPositionParent;

		private List<Transform> playerPositions;

		private int numPlayersPerTeam;

		private static readonly List<Vector3> spotPositions = new List<Vector3>();

		private static readonly List<Vector3> spotForwards = new List<Vector3>();

		private void Awake()
		{
			playerPositions = (List<Transform>)PlayerPositionParent.GetChildren();
			spotPositions.Clear();
			spotForwards.Clear();
			for (int i = 0; i < playerPositions.Count; i++)
			{
				if (playerPositions[i] != null)
				{
					spotPositions.Add(playerPositions[i].position);
					spotForwards.Add(playerPositions[i].forward);
				}
			}
		}

		public static bool HasSpots
		{
			get
			{
				return spotPositions.Count > 0;
			}
		}

		public static bool TryGetNearestSpotForward(Vector3 position, float maxDistance, out Vector3 forward)
		{
			forward = Vector3.zero;
			float best = maxDistance * maxDistance;
			bool found = false;
			for (int i = 0; i < spotPositions.Count; i++)
			{
				Vector3 offset = spotPositions[i] - position;
				offset.y = 0f;
				float distance = offset.sqrMagnitude;
				if (distance <= best)
				{
					best = distance;
					forward = spotForwards[i];
					found = true;
				}
			}
			return found;
		}

		public void Init(int numPlayersPerTeam)
		{
			this.numPlayersPerTeam = numPlayersPerTeam;
		}

		public Transform GetPlayerPosition(int teamId, int playerId)
		{
			int num = playerId;
			if (teamId == 1)
			{
				num += numPlayersPerTeam;
			}
			if (num >= 0 && num < playerPositions.Count)
			{
				return playerPositions[num];
			}
			return null;
		}
	}
}
