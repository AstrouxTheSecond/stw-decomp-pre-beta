using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	[RequiredByNativeCode]
	public struct Resolution
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x1700006B")]
		public int width
		{
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x1700006C")]
		public int height
		{
			[Token(Token = "0x60001AA")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x1700006D")]
		public int refreshRate
		{
			[Token(Token = "0x60001AB")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0xA31340", Offset = "0xA30740", VA = "0x10A31340", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AC")]
		private int m_Width;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000AD")]
		private int m_Height;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AE")]
		private int m_RefreshRate;
	}
}
