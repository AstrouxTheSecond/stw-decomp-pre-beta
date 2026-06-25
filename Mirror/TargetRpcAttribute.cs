using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	public class TargetRpcAttribute : Attribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public TargetRpcAttribute()
		{
		}

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000006")]
		public int channel;
	}
}
