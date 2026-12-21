using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ClubPenguin.Launcher
{
	public static class DiskUtils
	{
		private const string DEFAULT_DRIVE = "C:\\";

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool GetDiskFreeSpaceEx(string lpDirectoryName,
			out ulong lpFreeBytesAvailable,
			out ulong lpTotalNumberOfBytes,
			out ulong lpTotalNumberOfFreeBytes);
#endif

		public static bool IsDefaultDrive(string drive)
		{
			if (!string.IsNullOrEmpty(drive) && 0 == string.Compare("C:\\", 0, drive, 0, "C:\\".Length - 1, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}

		public static int GetAvailableSpace(string drive = "C:\\")
		{
			ulong available, total, totalFree;
			return TryGetDiskSpace(drive, out available, out total, out totalFree)
				? toMB((long)Math.Min(available, (ulong)long.MaxValue))
				: int.MaxValue;
		}

		public static int GetTotalSpace(string drive = "C:\\")
		{
			ulong available, total, totalFree;
			return TryGetDiskSpace(drive, out available, out total, out totalFree)
				? toMB((long)Math.Min(total, (ulong)long.MaxValue))
				: int.MaxValue;
		}

		public static int GetBusySpace(string drive = "C:\\")
		{
			ulong available, total, totalFree;
			return TryGetDiskSpace(drive, out available, out total, out totalFree)
				? toMB((long)Math.Min(total - totalFree, (ulong)long.MaxValue))
				: 0;
		}

		public static string[] GetDriveNames()
		{
			return Directory.GetLogicalDrives();
		}

		private static bool TryGetDiskSpace(string drive, out ulong available, out ulong total, out ulong totalFree)
		{
			available = 0;
			total = 0;
			totalFree = 0;
			string root = string.IsNullOrEmpty(drive) ? DEFAULT_DRIVE : drive;
			if (string.IsNullOrEmpty(Path.GetPathRoot(root)))
			{
				root = DEFAULT_DRIVE;
			}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
			// DriveInfo's constructor calls the GetDriveFormat icall, which IL2CPP
			// does not support (throws NotSupportedException in player builds).
			return GetDiskFreeSpaceEx(root, out available, out total, out totalFree);
#else
			try
			{
				DriveInfo info = new DriveInfo(root);
				available = (ulong)Math.Max(0L, info.AvailableFreeSpace);
				total = (ulong)Math.Max(0L, info.TotalSize);
				totalFree = (ulong)Math.Max(0L, info.TotalFreeSpace);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
#endif
		}

		private static int toMB(long bytes)
		{
			return (int)Math.Min(int.MaxValue, bytes / (1024L * 1024L));
		}
	}
}
