using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000189 RID: 393
	[Token(Token = "0x2000189")]
	internal class HeaderInfo
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600087E")]
		[Address(RVA = "0x611150", Offset = "0x610550", VA = "0x10611150")]
		internal HeaderInfo(string name, bool requestRestricted, bool responseRestricted, bool multi, HeaderParser p)
		{
		}

		// Token: 0x040005D8 RID: 1496
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005D8")]
		internal readonly bool IsRequestRestricted;

		// Token: 0x040005D9 RID: 1497
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x40005D9")]
		internal readonly bool IsResponseRestricted;

		// Token: 0x040005DA RID: 1498
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005DA")]
		internal readonly HeaderParser Parser;

		// Token: 0x040005DB RID: 1499
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005DB")]
		internal readonly string HeaderName;

		// Token: 0x040005DC RID: 1500
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005DC")]
		internal readonly bool AllowMultiValues;
	}
}
