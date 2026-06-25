using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Profiling.Experimental;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling.Memory.Experimental
{
	// Token: 0x020000FB RID: 251
	[Token(Token = "0x20000FB")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x226D0", Offset = "0x21AD0")]
	public sealed class MemoryProfiler
	{
		// Token: 0x060006E5 RID: 1765 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0xA21A10", Offset = "0xA20E10", VA = "0x10A21A10")]
		[RequiredByNativeCode]
		private static byte[] PrepareMetadata()
		{
			return null;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00005F70 File Offset: 0x00004170
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0xA21CA0", Offset = "0xA210A0", VA = "0x10A21CA0")]
		internal static int WriteIntToByteArray(byte[] array, int offset, int value)
		{
			return 0;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00005F88 File Offset: 0x00004188
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0xA21D20", Offset = "0xA21120", VA = "0x10A21D20")]
		internal static int WriteStringToByteArray(byte[] array, int offset, string value)
		{
			return 0;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0xA219C0", Offset = "0xA20DC0", VA = "0x10A219C0")]
		[RequiredByNativeCode]
		private static void FinalizeSnapshot(string path, bool result)
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E9")]
		[Address(RVA = "0xA21BE0", Offset = "0xA20FE0", VA = "0x10A21BE0")]
		[RequiredByNativeCode]
		private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height)
		{
		}

		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static Action<string, bool> m_SnapshotFinished;

		// Token: 0x040003F3 RID: 1011
		[Token(Token = "0x40003F3")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk;

		// Token: 0x040003F4 RID: 1012
		[Token(Token = "0x40003F4")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static Action<MetaData> createMetaData;
	}
}
