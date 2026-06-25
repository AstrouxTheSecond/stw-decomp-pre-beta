using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000040 RID: 64
	[Token(Token = "0x2000040")]
	[UsedByNativeCode]
	public struct RectInt : IEquatable<RectInt>
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x1700004F")]
		public int x
		{
			[Token(Token = "0x6000147")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x17000050")]
		public int y
		{
			[Token(Token = "0x6000148")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x17000051")]
		public int width
		{
			[Token(Token = "0x6000149")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x17000052")]
		public int height
		{
			[Token(Token = "0x600014A")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600014B")]
		[Address(RVA = "0xA2B5E0", Offset = "0xA2A9E0", VA = "0x10A2B5E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x600014C")]
		[Address(RVA = "0xA2B5B0", Offset = "0xA2A9B0", VA = "0x10A2B5B0", Slot = "4")]
		public bool Equals(RectInt other)
		{
			return default(bool);
		}

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400008C")]
		private int m_XMin;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400008D")]
		private int m_YMin;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008E")]
		private int m_Width;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008F")]
		private int m_Height;
	}
}
