using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F0 RID: 240
	[Token(Token = "0x20000F0")]
	internal struct DateTimeRawInfo
	{
		// Token: 0x060008BA RID: 2234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BA")]
		[Address(RVA = "0xB36330", Offset = "0xB35730", VA = "0x10B36330")]
		internal unsafe void Init(int* numberBuffer)
		{
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008BB")]
		[Address(RVA = "0xB36300", Offset = "0xB35700", VA = "0x10B36300")]
		internal void AddNumber(int value)
		{
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000080B8 File Offset: 0x000062B8
		[Token(Token = "0x60008BC")]
		[Address(RVA = "0xB36320", Offset = "0xB35720", VA = "0x10B36320")]
		internal int GetNumber(int index)
		{
			return 0;
		}

		// Token: 0x040003B7 RID: 951
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003B7")]
		private unsafe int* num;

		// Token: 0x040003B8 RID: 952
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003B8")]
		internal int numCount;

		// Token: 0x040003B9 RID: 953
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B9")]
		internal int month;

		// Token: 0x040003BA RID: 954
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003BA")]
		internal int year;

		// Token: 0x040003BB RID: 955
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003BB")]
		internal int dayOfWeek;

		// Token: 0x040003BC RID: 956
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003BC")]
		internal int era;

		// Token: 0x040003BD RID: 957
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003BD")]
		internal DateTimeParse.TM timeMark;

		// Token: 0x040003BE RID: 958
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003BE")]
		internal double fraction;

		// Token: 0x040003BF RID: 959
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003BF")]
		internal bool hasSameDateAndTimeSeparators;

		// Token: 0x040003C0 RID: 960
		[FieldOffset(Offset = "0x29")]
		[Token(Token = "0x40003C0")]
		internal bool timeZone;
	}
}
