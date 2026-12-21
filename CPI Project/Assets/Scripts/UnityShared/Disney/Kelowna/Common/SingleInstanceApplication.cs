using System;
using System.IO;
using System.Threading;

namespace Disney.Kelowna.Common
{
	public class SingleInstanceApplication : IDisposable
	{
		public const string CLIENT_MUTEX_NAME = "MUTEX_F77CC12D-3096-40F1-8D24-A3EE6AEC72B4";

		public const string LAUNCHER_MUTEX_NAME = "MUTEX_620CCF48-01A3-453C-A5ED-C18A8D1724E6";

		private readonly bool isAnotherProcessRunning;

		private readonly string mutexName;

		private Mutex mutex;

		// Fallback lock used when named mutexes are not supported (e.g. IL2CPP
		// builds throw NotSupportedException from the named Mutex constructor).
		private FileStream lockFileStream;

		private bool isMutexSignalled = false;

		private bool disposed = false;

		public static SingleInstanceApplication CreateServerInstance(string mutexName)
		{
			return new SingleInstanceApplication(mutexName, true);
		}

		public static SingleInstanceApplication CreateClientInstance(string mutexName)
		{
			return new SingleInstanceApplication(mutexName, false);
		}

		private SingleInstanceApplication(string mutexName, bool createServerInstance)
		{
			this.mutexName = mutexName;

			bool acquired;
			try
			{
				mutex = new Mutex(false, this.mutexName);
				acquired = mutex.WaitOne(10, false);
			}
			catch (NotSupportedException)
			{
				// Named mutexes unsupported on this platform/runtime. Fall back to
				// an exclusively-held lock file instead of crashing startup.
				if (mutex != null)
				{
					mutex.Dispose();
					mutex = null;
				}
				lockFileStream = TryAcquireLockFile(this.mutexName);
				acquired = lockFileStream != null;
			}

			isMutexSignalled = acquired;
			isAnotherProcessRunning = !acquired;

			if (createServerInstance)
			{
				if (!acquired)
				{
					ReleaseLockHandle();
				}
			}
			else if (acquired)
			{
				ReleaseLockHandle();
			}
		}

		private static FileStream TryAcquireLockFile(string name)
		{
			try
			{
				char[] invalidChars = Path.GetInvalidFileNameChars();
				char[] safeName = name.ToCharArray();
				for (int i = 0; i < safeName.Length; i++)
				{
					if (Array.IndexOf(invalidChars, safeName[i]) >= 0)
					{
						safeName[i] = '_';
					}
				}
				string path = Path.Combine(Path.GetTempPath(), new string(safeName) + ".lock");
				return new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
			}
			catch (IOException)
			{
				return null;
			}
			catch (UnauthorizedAccessException)
			{
				return null;
			}
		}

		private void ReleaseLockHandle()
		{
			if (mutex != null)
			{
				if (isMutexSignalled)
				{
					try
					{
						mutex.ReleaseMutex();
					}
					catch (ApplicationException)
					{
					}
				}
				mutex.Dispose();
				mutex = null;
			}
			if (lockFileStream != null)
			{
				lockFileStream.Dispose();
				lockFileStream = null;
			}
			isMutexSignalled = false;
		}

		~SingleInstanceApplication()
		{
			Dispose(false);
		}

		public bool IsAnotherProcessRunning()
		{
			return isAnotherProcessRunning;
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposed)
			{
				ReleaseLockHandle();
				disposed = true;
			}
		}
	}
}
