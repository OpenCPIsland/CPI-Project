using DI.HTTP.Security.Pinning;
using Unity.Scripting.LifecycleManagement;

namespace DI.HTTP.Threaded
{
	[NoAutoStaticsCleanup]
	public partial class ThreadedHTTPFactory : IHTTPFactory
	{
		public static bool LogAllRequests = false;

		public static bool VerboseLogging = false;

		[AutoStaticsCleanup]
		private static ThreadedHTTPFactory factory = null;

		private IPinset pinset = null;

		protected ThreadedHTTPFactory()
		{
			IPinsetFactory pinsetFactory = DefaultPinsetFactory.getFactory();
			pinset = pinsetFactory.getPinset();
		}

		public static ThreadedHTTPFactory getFactory()
		{
			if (factory == null)
			{
				factory = new ThreadedHTTPFactory();
			}
			return factory;
		}

		public IPinset getPinset()
		{
			return pinset;
		}

		protected void setPinset(IPinset pinset)
		{
			this.pinset = pinset;
		}

		public IHTTPClient getClient()
		{
			return new ThreadedHTTPClient(this);
		}
	}
}
