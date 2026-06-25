using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F3 RID: 243
	[Token(Token = "0x20000F3")]
	internal struct DateTimeResult
	{
		// Token: 0x060008BD RID: 2237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BD")]
		[Address(RVA = "0xB36370", Offset = "0xB35770", VA = "0x10B36370")]
		internal void Init()
		{
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
		internal void SetDate(int year, int month, int day)
		{
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0xB363A0", Offset = "0xB357A0", VA = "0x10B363A0")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
		{
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0xB363C0", Offset = "0xB357C0", VA = "0x10B363C0")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName)
		{
		}

		// Token: 0x040003D7 RID: 983
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003D7")]
		internal int Year;

		// Token: 0x040003D8 RID: 984
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003D8")]
		internal int Month;

		// Token: 0x040003D9 RID: 985
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003D9")]
		internal int Day;

		// Token: 0x040003DA RID: 986
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003DA")]
		internal int Hour;

		// Token: 0x040003DB RID: 987
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003DB")]
		internal int Minute;

		// Token: 0x040003DC RID: 988
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003DC")]
		internal int Second;

		// Token: 0x040003DD RID: 989
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003DD")]
		internal double fraction;

		// Token: 0x040003DE RID: 990
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003DE")]
		internal int era;

		// Token: 0x040003DF RID: 991
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40003DF")]
		internal ParseFlags flags;

		// Token: 0x040003E0 RID: 992
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003E0")]
		internal TimeSpan timeZoneOffset;

		// Token: 0x040003E1 RID: 993
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40003E1")]
		internal Calendar calendar;

		// Token: 0x040003E2 RID: 994
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40003E2")]
		internal DateTime parsedDate;

		// Token: 0x040003E3 RID: 995
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40003E3")]
		internal ParseFailureKind failure;

		// Token: 0x040003E4 RID: 996
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40003E4")]
		internal string failureMessageID;

		// Token: 0x040003E5 RID: 997
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40003E5")]
		internal object failureMessageFormatArgument;

		// Token: 0x040003E6 RID: 998
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40003E6")]
		internal string failureArgumentName;
	}
}
