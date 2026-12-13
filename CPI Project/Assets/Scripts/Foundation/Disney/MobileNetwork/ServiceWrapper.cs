using Unity.Scripting.LifecycleManagement;

namespace Disney.MobileNetwork
{
	[AutoStaticsCleanup]
	internal partial class ServiceWrapper<T> : IServiceWrapper
	{
		[NoAutoStaticsCleanup]
		public static T instance = default(T);

		public object Instance
		{
			get
			{
				return instance;
			}
		}

		public void Unset()
		{
			instance = default(T);
		}
	}
}
