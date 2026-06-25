using System;
using Cpp2IlInjected;

namespace Telepathy
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000004")]
	public abstract class Common
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1043CD0", Offset = "0x10430D0", VA = "0x11043CD0")]
		protected Common(int MaxMessageSize)
		{
		}

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		public bool NoDelay;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000B")]
		public readonly int MaxMessageSize;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000C")]
		public int SendTimeout;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000D")]
		public int ReceiveTimeout;
	}
}
