using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200016E RID: 366
	[Token(Token = "0x200016E")]
	internal class KSStruct
	{
		// Token: 0x06000F64 RID: 3940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x1C98B0", Offset = "0x1C8CB0", VA = "0x101C98B0")]
		public KSStruct(KeySequence ks, int dim)
		{
		}

		// Token: 0x040007EB RID: 2027
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007EB")]
		public int depth;

		// Token: 0x040007EC RID: 2028
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007EC")]
		public KeySequence ks;

		// Token: 0x040007ED RID: 2029
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007ED")]
		public LocatedActiveAxis[] fields;
	}
}
