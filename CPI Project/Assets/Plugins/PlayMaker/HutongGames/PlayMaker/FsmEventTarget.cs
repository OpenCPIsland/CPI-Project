using System;
using Unity.Scripting.LifecycleManagement;

namespace HutongGames.PlayMaker
{
	[AutoStaticsCleanup]
	[Serializable]
	public partial class FsmEventTarget
	{
		public enum EventTarget
		{
			Self,
			GameObject,
			GameObjectFSM,
			FSMComponent,
			BroadcastAll,
			HostFSM,
			SubFSMs
		}

		private static FsmEventTarget targetSelf;

		public EventTarget target;

		public FsmBool excludeSelf;

		public FsmOwnerDefault gameObject;

		public FsmString fsmName;

		public FsmBool sendToChildren;

		public PlayMakerFSM fsmComponent;

		public static FsmEventTarget Self => new FsmEventTarget();

		public static FsmEventTarget TargetSelf => targetSelf ?? (targetSelf = new FsmEventTarget());

		public FsmEventTarget()
		{
			ResetParameters();
		}

		public FsmEventTarget(FsmEventTarget source)
		{
			target = source.target;
			excludeSelf = new FsmBool(source.excludeSelf);
			gameObject = new FsmOwnerDefault(source.gameObject);
			fsmName = new FsmString(source.fsmName);
			sendToChildren = new FsmBool(source.sendToChildren);
			fsmComponent = source.fsmComponent;
		}

		public void ResetParameters()
		{
			gameObject = new FsmOwnerDefault();
			excludeSelf = false;
			fsmName = "";
			sendToChildren = false;
			fsmComponent = null;
		}
	}
}
