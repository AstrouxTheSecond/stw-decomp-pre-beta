using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Collections;

namespace UnityEngine.Profiling.Experimental
{
	// Token: 0x020000F9 RID: 249
	[Token(Token = "0x20000F9")]
	public struct DebugScreenCapture
	{
		// Token: 0x17000185 RID: 389
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000185")]
		public NativeArray<byte> rawImageDataReference
		{
			[Token(Token = "0x60006E0")]
			[Address(RVA = "0xA216C0", Offset = "0xA20AC0", VA = "0x10A216C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000186 RID: 390
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000186")]
		public TextureFormat imageFormat
		{
			[Token(Token = "0x60006E1")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000187 RID: 391
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000187")]
		public int width
		{
			[Token(Token = "0x60006E2")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000188 RID: 392
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000188")]
		public int height
		{
			[Token(Token = "0x60006E3")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x040003EC RID: 1004
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003EC")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private NativeArray<byte> <rawImageDataReference>k__BackingField;

		// Token: 0x040003ED RID: 1005
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003ED")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private TextureFormat <imageFormat>k__BackingField;

		// Token: 0x040003EE RID: 1006
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003EE")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <width>k__BackingField;

		// Token: 0x040003EF RID: 1007
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003EF")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private int <height>k__BackingField;
	}
}
