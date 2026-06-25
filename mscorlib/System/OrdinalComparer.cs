using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000135 RID: 309
	[Token(Token = "0x2000135")]
	[Serializable]
	internal sealed class OrdinalComparer : StringComparer
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC4")]
		[Address(RVA = "0xB07A10", Offset = "0xB06E10", VA = "0x10B07A10")]
		internal OrdinalComparer(bool ignoreCase)
		{
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0000A4D0 File Offset: 0x000086D0
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0xB07810", Offset = "0xB06C10", VA = "0x10B07810", Slot = "10")]
		public override int Compare(string x, string y)
		{
			return 0;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0000A4E8 File Offset: 0x000086E8
		[Token(Token = "0x6000BC6")]
		[Address(RVA = "0xB07870", Offset = "0xB06C70", VA = "0x10B07870", Slot = "11")]
		public override bool Equals(string x, string y)
		{
			return default(bool);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0000A500 File Offset: 0x00008700
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0xB07920", Offset = "0xB06D20", VA = "0x10B07920", Slot = "12")]
		public override int GetHashCode(string obj)
		{
			return 0;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0000A518 File Offset: 0x00008718
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0xB078D0", Offset = "0xB06CD0", VA = "0x10B078D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0000A530 File Offset: 0x00008730
		[Token(Token = "0x6000BC9")]
		[Address(RVA = "0xB079B0", Offset = "0xB06DB0", VA = "0x10B079B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040004B5 RID: 1205
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004B5")]
		private bool _ignoreCase;
	}
}
