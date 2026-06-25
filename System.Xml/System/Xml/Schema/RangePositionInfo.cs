using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000185 RID: 389
	[Token(Token = "0x2000185")]
	internal struct RangePositionInfo
	{
		// Token: 0x04000828 RID: 2088
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000828")]
		public BitSet curpos;

		// Token: 0x04000829 RID: 2089
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000829")]
		public decimal[] rangeCounters;
	}
}
