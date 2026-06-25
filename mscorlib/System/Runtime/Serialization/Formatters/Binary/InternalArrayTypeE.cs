using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000436 RID: 1078
	[Token(Token = "0x2000436")]
	[Serializable]
	internal enum InternalArrayTypeE
	{
		// Token: 0x040013CE RID: 5070
		[Token(Token = "0x40013CE")]
		Empty,
		// Token: 0x040013CF RID: 5071
		[Token(Token = "0x40013CF")]
		Single,
		// Token: 0x040013D0 RID: 5072
		[Token(Token = "0x40013D0")]
		Jagged,
		// Token: 0x040013D1 RID: 5073
		[Token(Token = "0x40013D1")]
		Rectangular,
		// Token: 0x040013D2 RID: 5074
		[Token(Token = "0x40013D2")]
		Base64
	}
}
