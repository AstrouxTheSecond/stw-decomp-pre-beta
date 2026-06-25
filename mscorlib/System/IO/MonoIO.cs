using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x020002A8 RID: 680
	[Token(Token = "0x20002A8")]
	internal static class MonoIO
	{
		// Token: 0x06001802 RID: 6146 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001802")]
		[Address(RVA = "0x7EFE40", Offset = "0x7EF240", VA = "0x107EFE40")]
		public static Exception GetException(MonoIOError error)
		{
			return null;
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001803")]
		[Address(RVA = "0x7EF840", Offset = "0x7EEC40", VA = "0x107EF840")]
		public static Exception GetException(string path, MonoIOError error)
		{
			return null;
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x00010110 File Offset: 0x0000E310
		[Token(Token = "0x6001804")]
		[Address(RVA = "0x7EF3F0", Offset = "0x7EE7F0", VA = "0x107EF3F0")]
		private unsafe static bool CreateDirectory(char* path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x00010128 File Offset: 0x0000E328
		[Token(Token = "0x6001805")]
		[Address(RVA = "0x7EF410", Offset = "0x7EE810", VA = "0x107EF410")]
		public static bool CreateDirectory(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00010140 File Offset: 0x0000E340
		[Token(Token = "0x6001806")]
		[Address(RVA = "0x7F04F0", Offset = "0x7EF8F0", VA = "0x107F04F0")]
		private unsafe static bool RemoveDirectory(char* path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x00010158 File Offset: 0x0000E358
		[Token(Token = "0x6001807")]
		[Address(RVA = "0x7F0480", Offset = "0x7EF880", VA = "0x107F0480")]
		public static bool RemoveDirectory(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001808")]
		[Address(RVA = "0x7EF830", Offset = "0x7EEC30", VA = "0x107EF830")]
		public static string GetCurrentDirectory(out MonoIOError error)
		{
			return null;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00010170 File Offset: 0x0000E370
		[Token(Token = "0x6001809")]
		[Address(RVA = "0x7EF480", Offset = "0x7EE880", VA = "0x107EF480")]
		private unsafe static bool DeleteFile(char* path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x00010188 File Offset: 0x0000E388
		[Token(Token = "0x600180A")]
		[Address(RVA = "0x7EF4A0", Offset = "0x7EE8A0", VA = "0x107EF4A0")]
		public static bool DeleteFile(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x000101A0 File Offset: 0x0000E3A0
		[Token(Token = "0x600180B")]
		[Address(RVA = "0x7EFF00", Offset = "0x7EF300", VA = "0x107EFF00")]
		private unsafe static FileAttributes GetFileAttributes(char* path, out MonoIOError error)
		{
			return (FileAttributes)0;
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000101B8 File Offset: 0x0000E3B8
		[Token(Token = "0x600180C")]
		[Address(RVA = "0x7EFF20", Offset = "0x7EF320", VA = "0x107EFF20")]
		public static FileAttributes GetFileAttributes(string path, out MonoIOError error)
		{
			return (FileAttributes)0;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000101D0 File Offset: 0x0000E3D0
		[Token(Token = "0x600180D")]
		[Address(RVA = "0x7F0130", Offset = "0x7EF530", VA = "0x107F0130")]
		private static MonoFileType GetFileType(IntPtr handle, out MonoIOError error)
		{
			return MonoFileType.Unknown;
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000101E8 File Offset: 0x0000E3E8
		[Token(Token = "0x600180E")]
		[Address(RVA = "0x7F0020", Offset = "0x7EF420", VA = "0x107F0020")]
		public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error)
		{
			return MonoFileType.Unknown;
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00010200 File Offset: 0x0000E400
		[Token(Token = "0x600180F")]
		[Address(RVA = "0x7EF7F0", Offset = "0x7EEBF0", VA = "0x107EF7F0")]
		private unsafe static IntPtr FindFirstFile(char* pathWithPattern, out string fileName, out int fileAttr, out int error)
		{
			return 0;
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x00010218 File Offset: 0x0000E418
		[Token(Token = "0x6001810")]
		[Address(RVA = "0x7EF780", Offset = "0x7EEB80", VA = "0x107EF780")]
		public static IntPtr FindFirstFile(string pathWithPattern, out string fileName, out int fileAttr, out int error)
		{
			return 0;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x00010230 File Offset: 0x0000E430
		[Token(Token = "0x6001811")]
		[Address(RVA = "0x7EF810", Offset = "0x7EEC10", VA = "0x107EF810")]
		public static bool FindNextFile(IntPtr hnd, out string fileName, out int fileAttr, out int error)
		{
			return default(bool);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x00010248 File Offset: 0x0000E448
		[Token(Token = "0x6001812")]
		[Address(RVA = "0x7EF770", Offset = "0x7EEB70", VA = "0x107EF770")]
		public static bool FindCloseFile(IntPtr hnd)
		{
			return default(bool);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x00010260 File Offset: 0x0000E460
		[Token(Token = "0x6001813")]
		[Address(RVA = "0x7EF5F0", Offset = "0x7EE9F0", VA = "0x107EF5F0")]
		public static bool ExistsFile(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x00010278 File Offset: 0x0000E478
		[Token(Token = "0x6001814")]
		[Address(RVA = "0x7EF520", Offset = "0x7EE920", VA = "0x107EF520")]
		public static bool ExistsDirectory(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x00010290 File Offset: 0x0000E490
		[Token(Token = "0x6001815")]
		[Address(RVA = "0x7EF6B0", Offset = "0x7EEAB0", VA = "0x107EF6B0")]
		public static bool ExistsSymlink(string path, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x000102A8 File Offset: 0x0000E4A8
		[Token(Token = "0x6001816")]
		[Address(RVA = "0x7EFF90", Offset = "0x7EF390", VA = "0x107EFF90")]
		private unsafe static bool GetFileStat(char* path, out MonoIOStat stat, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x000102C0 File Offset: 0x0000E4C0
		[Token(Token = "0x6001817")]
		[Address(RVA = "0x7EFFB0", Offset = "0x7EF3B0", VA = "0x107EFFB0")]
		public static bool GetFileStat(string path, out MonoIOStat stat, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x000102D8 File Offset: 0x0000E4D8
		[Token(Token = "0x6001818")]
		[Address(RVA = "0x7F0290", Offset = "0x7EF690", VA = "0x107F0290")]
		private unsafe static IntPtr Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x000102F0 File Offset: 0x0000E4F0
		[Token(Token = "0x6001819")]
		[Address(RVA = "0x7F02B0", Offset = "0x7EF6B0", VA = "0x107F02B0")]
		public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x00010308 File Offset: 0x0000E508
		[Token(Token = "0x600181A")]
		[Address(RVA = "0x7EF3D0", Offset = "0x7EE7D0", VA = "0x107EF3D0")]
		public static bool Close(IntPtr handle, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x00010320 File Offset: 0x0000E520
		[Token(Token = "0x600181B")]
		[Address(RVA = "0x7F0440", Offset = "0x7EF840", VA = "0x107F0440")]
		private static int Read(IntPtr handle, byte[] dest, int dest_offset, int count, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x00010338 File Offset: 0x0000E538
		[Token(Token = "0x600181C")]
		[Address(RVA = "0x7F0320", Offset = "0x7EF720", VA = "0x107F0320")]
		public static int Read(SafeHandle safeHandle, byte[] dest, int dest_offset, int count, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x00010350 File Offset: 0x0000E550
		[Token(Token = "0x600181D")]
		[Address(RVA = "0x7F07A0", Offset = "0x7EFBA0", VA = "0x107F07A0")]
		private static int Write(IntPtr handle, [In] byte[] src, int src_offset, int count, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x00010368 File Offset: 0x0000E568
		[Token(Token = "0x600181E")]
		[Address(RVA = "0x7F07C0", Offset = "0x7EFBC0", VA = "0x107F07C0")]
		public static int Write(SafeHandle safeHandle, byte[] src, int src_offset, int count, out MonoIOError error)
		{
			return 0;
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x00010380 File Offset: 0x0000E580
		[Token(Token = "0x600181F")]
		[Address(RVA = "0x7F0510", Offset = "0x7EF910", VA = "0x107F0510")]
		private static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error)
		{
			return 0L;
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x00010398 File Offset: 0x0000E598
		[Token(Token = "0x6001820")]
		[Address(RVA = "0x7F0530", Offset = "0x7EF930", VA = "0x107F0530")]
		public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error)
		{
			return 0L;
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x000103B0 File Offset: 0x0000E5B0
		[Token(Token = "0x6001821")]
		[Address(RVA = "0x7F0150", Offset = "0x7EF550", VA = "0x107F0150")]
		private static long GetLength(IntPtr handle, out MonoIOError error)
		{
			return 0L;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000103C8 File Offset: 0x0000E5C8
		[Token(Token = "0x6001822")]
		[Address(RVA = "0x7F0170", Offset = "0x7EF570", VA = "0x107F0170")]
		public static long GetLength(SafeHandle safeHandle, out MonoIOError error)
		{
			return 0L;
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000103E0 File Offset: 0x0000E5E0
		[Token(Token = "0x6001823")]
		[Address(RVA = "0x7F0780", Offset = "0x7EFB80", VA = "0x107F0780")]
		private static bool SetLength(IntPtr handle, long length, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000103F8 File Offset: 0x0000E5F8
		[Token(Token = "0x6001824")]
		[Address(RVA = "0x7F0660", Offset = "0x7EFA60", VA = "0x107F0660")]
		public static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error)
		{
			return default(bool);
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x00010410 File Offset: 0x0000E610
		[Token(Token = "0x170002DC")]
		public static IntPtr ConsoleOutput
		{
			[Token(Token = "0x6001825")]
			[Address(RVA = "0x7F0970", Offset = "0x7EFD70", VA = "0x107F0970")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x00010428 File Offset: 0x0000E628
		[Token(Token = "0x170002DD")]
		public static IntPtr ConsoleInput
		{
			[Token(Token = "0x6001826")]
			[Address(RVA = "0x7F0960", Offset = "0x7EFD60", VA = "0x107F0960")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x00010440 File Offset: 0x0000E640
		[Token(Token = "0x170002DE")]
		public static IntPtr ConsoleError
		{
			[Token(Token = "0x6001827")]
			[Address(RVA = "0x7F0950", Offset = "0x7EFD50", VA = "0x107F0950")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x00010458 File Offset: 0x0000E658
		[Token(Token = "0x170002DF")]
		public static char VolumeSeparatorChar
		{
			[Token(Token = "0x6001828")]
			[Address(RVA = "0x7F09A0", Offset = "0x7EFDA0", VA = "0x107F09A0")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x00010470 File Offset: 0x0000E670
		[Token(Token = "0x170002E0")]
		public static char DirectorySeparatorChar
		{
			[Token(Token = "0x6001829")]
			[Address(RVA = "0x7F0980", Offset = "0x7EFD80", VA = "0x107F0980")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x00010488 File Offset: 0x0000E688
		[Token(Token = "0x170002E1")]
		public static char AltDirectorySeparatorChar
		{
			[Token(Token = "0x600182A")]
			[Address(RVA = "0x7F0940", Offset = "0x7EFD40", VA = "0x107F0940")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x000104A0 File Offset: 0x0000E6A0
		[Token(Token = "0x170002E2")]
		public static char PathSeparator
		{
			[Token(Token = "0x600182B")]
			[Address(RVA = "0x7F0990", Offset = "0x7EFD90", VA = "0x107F0990")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600182C")]
		[Address(RVA = "0x7EF510", Offset = "0x7EE910", VA = "0x107EF510")]
		private static void DumpHandles()
		{
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x000104B8 File Offset: 0x0000E6B8
		[Token(Token = "0x600182D")]
		[Address(RVA = "0x7F0460", Offset = "0x7EF860", VA = "0x107F0460")]
		public static bool RemapPath(string path, out string newPath)
		{
			return default(bool);
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600182E")]
		[Address(RVA = "0x7F08E0", Offset = "0x7EFCE0", VA = "0x107F08E0")]
		static MonoIO()
		{
		}

		// Token: 0x04000C79 RID: 3193
		[Token(Token = "0x4000C79")]
		public static readonly IntPtr InvalidHandle;

		// Token: 0x04000C7A RID: 3194
		[Token(Token = "0x4000C7A")]
		private static bool dump_handles;
	}
}
