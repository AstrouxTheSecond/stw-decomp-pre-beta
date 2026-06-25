using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C4 RID: 708
	[Token(Token = "0x20002C4")]
	[Serializable]
	internal class EraInfo
	{
		// Token: 0x0600194F RID: 6479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600194F")]
		[Address(RVA = "0xA7D750", Offset = "0xA7CB50", VA = "0x10A7D750")]
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear)
		{
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001950")]
		[Address(RVA = "0xA7D6D0", Offset = "0xA7CAD0", VA = "0x10A7D6D0")]
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName)
		{
		}

		// Token: 0x04000DBF RID: 3519
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000DBF")]
		internal int era;

		// Token: 0x04000DC0 RID: 3520
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000DC0")]
		internal long ticks;

		// Token: 0x04000DC1 RID: 3521
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000DC1")]
		internal int yearOffset;

		// Token: 0x04000DC2 RID: 3522
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000DC2")]
		internal int minEraYear;

		// Token: 0x04000DC3 RID: 3523
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000DC3")]
		internal int maxEraYear;

		// Token: 0x04000DC4 RID: 3524
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000DC4")]
		[OptionalField]
		internal string eraName;

		// Token: 0x04000DC5 RID: 3525
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000DC5")]
		[OptionalField]
		internal string abbrevEraName;

		// Token: 0x04000DC6 RID: 3526
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000DC6")]
		[OptionalField]
		internal string englishEraName;
	}
}
