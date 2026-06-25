using System;
using Cpp2IlInjected;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x0200020E RID: 526
	[Token(Token = "0x200020E")]
	public struct LinearColor
	{
		// Token: 0x06000916 RID: 2326 RVA: 0x00006900 File Offset: 0x00004B00
		[Token(Token = "0x6000916")]
		[Address(RVA = "0xA95B40", Offset = "0xA94F40", VA = "0x10A95B40")]
		public static LinearColor Convert(Color color, float intensity)
		{
			return default(LinearColor);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00006918 File Offset: 0x00004B18
		[Token(Token = "0x6000917")]
		[Address(RVA = "0xA2DA90", Offset = "0xA2CE90", VA = "0x10A2DA90")]
		public static LinearColor Black()
		{
			return default(LinearColor);
		}

		// Token: 0x0400061F RID: 1567
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400061F")]
		private float m_red;

		// Token: 0x04000620 RID: 1568
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000620")]
		private float m_green;

		// Token: 0x04000621 RID: 1569
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000621")]
		private float m_blue;

		// Token: 0x04000622 RID: 1570
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000622")]
		private float m_intensity;
	}
}
