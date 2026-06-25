using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x35AE0", Offset = "0x34EE0")]
	public class Gyroscope
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal Gyroscope(int index)
		{
		}

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000029")]
		private int m_GyroIndex;
	}
}
