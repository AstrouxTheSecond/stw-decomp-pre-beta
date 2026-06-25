using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200027F RID: 639
	[Token(Token = "0x200027F")]
	internal struct XsdDateTime
	{
		// Token: 0x060019BA RID: 6586 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019BA")]
		[Address(RVA = "0x517580", Offset = "0x516980", VA = "0x10517580")]
		public XsdDateTime(string text, XsdDateTimeFlags kinds)
		{
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019BB")]
		[Address(RVA = "0x517410", Offset = "0x516810", VA = "0x10517410")]
		private XsdDateTime(XsdDateTime.Parser parser)
		{
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019BC")]
		[Address(RVA = "0x516380", Offset = "0x515780", VA = "0x10516380")]
		private void InitiateXsdDateTime(XsdDateTime.Parser parser)
		{
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x0000AA58 File Offset: 0x00008C58
		[Token(Token = "0x60019BD")]
		[Address(RVA = "0x5170E0", Offset = "0x5164E0", VA = "0x105170E0")]
		internal static bool TryParse(string text, XsdDateTimeFlags kinds, out XsdDateTime result)
		{
			return default(bool);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019BE")]
		[Address(RVA = "0x5176A0", Offset = "0x516AA0", VA = "0x105176A0")]
		public XsdDateTime(DateTime dateTime, XsdDateTimeFlags kinds)
		{
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019BF")]
		[Address(RVA = "0x517450", Offset = "0x516850", VA = "0x10517450")]
		public XsdDateTime(DateTimeOffset dateTimeOffset)
		{
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019C0")]
		[Address(RVA = "0x517470", Offset = "0x516870", VA = "0x10517470")]
		public XsdDateTime(DateTimeOffset dateTimeOffset, XsdDateTimeFlags kinds)
		{
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x0000AA70 File Offset: 0x00008C70
		[Token(Token = "0x170006BE")]
		private XsdDateTime.DateTimeTypeCode InternalTypeCode
		{
			[Token(Token = "0x60019C1")]
			[Address(RVA = "0x5178A0", Offset = "0x516CA0", VA = "0x105178A0")]
			get
			{
				return XsdDateTime.DateTimeTypeCode.DateTime;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x0000AA88 File Offset: 0x00008C88
		[Token(Token = "0x170006BF")]
		private XsdDateTime.XsdDateTimeKind InternalKind
		{
			[Token(Token = "0x60019C2")]
			[Address(RVA = "0x517890", Offset = "0x516C90", VA = "0x10517890")]
			get
			{
				return XsdDateTime.XsdDateTimeKind.Unspecified;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		[Token(Token = "0x170006C0")]
		public int Year
		{
			[Token(Token = "0x60019C3")]
			[Address(RVA = "0x5178E0", Offset = "0x516CE0", VA = "0x105178E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x0000AAB8 File Offset: 0x00008CB8
		[Token(Token = "0x170006C1")]
		public int Month
		{
			[Token(Token = "0x60019C4")]
			[Address(RVA = "0x5178C0", Offset = "0x516CC0", VA = "0x105178C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		[Token(Token = "0x170006C2")]
		public int Day
		{
			[Token(Token = "0x60019C5")]
			[Address(RVA = "0x5177D0", Offset = "0x516BD0", VA = "0x105177D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		[Token(Token = "0x170006C3")]
		public int Hour
		{
			[Token(Token = "0x60019C6")]
			[Address(RVA = "0x517880", Offset = "0x516C80", VA = "0x10517880")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x0000AB00 File Offset: 0x00008D00
		[Token(Token = "0x170006C4")]
		public int Minute
		{
			[Token(Token = "0x60019C7")]
			[Address(RVA = "0x5178B0", Offset = "0x516CB0", VA = "0x105178B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060019C8 RID: 6600 RVA: 0x0000AB18 File Offset: 0x00008D18
		[Token(Token = "0x170006C5")]
		public int Second
		{
			[Token(Token = "0x60019C8")]
			[Address(RVA = "0x5178D0", Offset = "0x516CD0", VA = "0x105178D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0000AB30 File Offset: 0x00008D30
		[Token(Token = "0x170006C6")]
		public int Fraction
		{
			[Token(Token = "0x60019C9")]
			[Address(RVA = "0x5177E0", Offset = "0x516BE0", VA = "0x105177E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060019CA RID: 6602 RVA: 0x0000AB48 File Offset: 0x00008D48
		[Token(Token = "0x170006C7")]
		public int ZoneHour
		{
			[Token(Token = "0x60019CA")]
			[Address(RVA = "0x5178F0", Offset = "0x516CF0", VA = "0x105178F0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x0000AB60 File Offset: 0x00008D60
		[Token(Token = "0x170006C8")]
		public int ZoneMinute
		{
			[Token(Token = "0x60019CB")]
			[Address(RVA = "0x517900", Offset = "0x516D00", VA = "0x10517900")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0000AB78 File Offset: 0x00008D78
		[Token(Token = "0x60019CC")]
		[Address(RVA = "0x517BB0", Offset = "0x516FB0", VA = "0x10517BB0")]
		public static implicit operator DateTime(XsdDateTime xdt)
		{
			return default(DateTime);
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0000AB90 File Offset: 0x00008D90
		[Token(Token = "0x60019CD")]
		[Address(RVA = "0x517910", Offset = "0x516D10", VA = "0x10517910")]
		public static implicit operator DateTimeOffset(XsdDateTime xdt)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019CE")]
		[Address(RVA = "0x516C80", Offset = "0x516080", VA = "0x10516C80", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019CF")]
		[Address(RVA = "0x516490", Offset = "0x515890", VA = "0x10516490")]
		private void PrintDate(StringBuilder sb)
		{
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019D0")]
		[Address(RVA = "0x516660", Offset = "0x515A60", VA = "0x10516660")]
		private void PrintTime(StringBuilder sb)
		{
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019D1")]
		[Address(RVA = "0x516920", Offset = "0x515D20", VA = "0x10516920")]
		private void PrintZone(StringBuilder sb)
		{
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019D2")]
		[Address(RVA = "0x516400", Offset = "0x515800", VA = "0x10516400")]
		private void IntToCharArray(char[] text, int start, int value, int digits)
		{
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019D3")]
		[Address(RVA = "0x516C00", Offset = "0x516000", VA = "0x10516C00")]
		private void ShortToCharArray(char[] text, int start, int value)
		{
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60019D4")]
		[Address(RVA = "0x517160", Offset = "0x516560", VA = "0x10517160")]
		static XsdDateTime()
		{
		}

		// Token: 0x04000E0F RID: 3599
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E0F")]
		private DateTime dt;

		// Token: 0x04000E10 RID: 3600
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000E10")]
		private uint extra;

		// Token: 0x04000E11 RID: 3601
		[Token(Token = "0x4000E11")]
		private static readonly int Lzyyyy;

		// Token: 0x04000E12 RID: 3602
		[Token(Token = "0x4000E12")]
		private static readonly int Lzyyyy_;

		// Token: 0x04000E13 RID: 3603
		[Token(Token = "0x4000E13")]
		private static readonly int Lzyyyy_MM;

		// Token: 0x04000E14 RID: 3604
		[Token(Token = "0x4000E14")]
		private static readonly int Lzyyyy_MM_;

		// Token: 0x04000E15 RID: 3605
		[Token(Token = "0x4000E15")]
		private static readonly int Lzyyyy_MM_dd;

		// Token: 0x04000E16 RID: 3606
		[Token(Token = "0x4000E16")]
		private static readonly int Lzyyyy_MM_ddT;

		// Token: 0x04000E17 RID: 3607
		[Token(Token = "0x4000E17")]
		private static readonly int LzHH;

		// Token: 0x04000E18 RID: 3608
		[Token(Token = "0x4000E18")]
		private static readonly int LzHH_;

		// Token: 0x04000E19 RID: 3609
		[Token(Token = "0x4000E19")]
		private static readonly int LzHH_mm;

		// Token: 0x04000E1A RID: 3610
		[Token(Token = "0x4000E1A")]
		private static readonly int LzHH_mm_;

		// Token: 0x04000E1B RID: 3611
		[Token(Token = "0x4000E1B")]
		private static readonly int LzHH_mm_ss;

		// Token: 0x04000E1C RID: 3612
		[Token(Token = "0x4000E1C")]
		private static readonly int Lz_;

		// Token: 0x04000E1D RID: 3613
		[Token(Token = "0x4000E1D")]
		private static readonly int Lz_zz;

		// Token: 0x04000E1E RID: 3614
		[Token(Token = "0x4000E1E")]
		private static readonly int Lz_zz_;

		// Token: 0x04000E1F RID: 3615
		[Token(Token = "0x4000E1F")]
		private static readonly int Lz_zz_zz;

		// Token: 0x04000E20 RID: 3616
		[Token(Token = "0x4000E20")]
		private static readonly int Lz__;

		// Token: 0x04000E21 RID: 3617
		[Token(Token = "0x4000E21")]
		private static readonly int Lz__mm;

		// Token: 0x04000E22 RID: 3618
		[Token(Token = "0x4000E22")]
		private static readonly int Lz__mm_;

		// Token: 0x04000E23 RID: 3619
		[Token(Token = "0x4000E23")]
		private static readonly int Lz__mm__;

		// Token: 0x04000E24 RID: 3620
		[Token(Token = "0x4000E24")]
		private static readonly int Lz__mm_dd;

		// Token: 0x04000E25 RID: 3621
		[Token(Token = "0x4000E25")]
		private static readonly int Lz___;

		// Token: 0x04000E26 RID: 3622
		[Token(Token = "0x4000E26")]
		private static readonly int Lz___dd;

		// Token: 0x04000E27 RID: 3623
		[Token(Token = "0x4000E27")]
		private static readonly XmlTypeCode[] typeCodes;

		// Token: 0x02000280 RID: 640
		[Token(Token = "0x2000280")]
		private enum DateTimeTypeCode
		{
			// Token: 0x04000E29 RID: 3625
			[Token(Token = "0x4000E29")]
			DateTime,
			// Token: 0x04000E2A RID: 3626
			[Token(Token = "0x4000E2A")]
			Time,
			// Token: 0x04000E2B RID: 3627
			[Token(Token = "0x4000E2B")]
			Date,
			// Token: 0x04000E2C RID: 3628
			[Token(Token = "0x4000E2C")]
			GYearMonth,
			// Token: 0x04000E2D RID: 3629
			[Token(Token = "0x4000E2D")]
			GYear,
			// Token: 0x04000E2E RID: 3630
			[Token(Token = "0x4000E2E")]
			GMonthDay,
			// Token: 0x04000E2F RID: 3631
			[Token(Token = "0x4000E2F")]
			GDay,
			// Token: 0x04000E30 RID: 3632
			[Token(Token = "0x4000E30")]
			GMonth,
			// Token: 0x04000E31 RID: 3633
			[Token(Token = "0x4000E31")]
			XdrDateTime
		}

		// Token: 0x02000281 RID: 641
		[Token(Token = "0x2000281")]
		private enum XsdDateTimeKind
		{
			// Token: 0x04000E33 RID: 3635
			[Token(Token = "0x4000E33")]
			Unspecified,
			// Token: 0x04000E34 RID: 3636
			[Token(Token = "0x4000E34")]
			Zulu,
			// Token: 0x04000E35 RID: 3637
			[Token(Token = "0x4000E35")]
			LocalWestOfZulu,
			// Token: 0x04000E36 RID: 3638
			[Token(Token = "0x4000E36")]
			LocalEastOfZulu
		}

		// Token: 0x02000282 RID: 642
		[Token(Token = "0x2000282")]
		private struct Parser
		{
			// Token: 0x060019D5 RID: 6613 RVA: 0x0000ABA8 File Offset: 0x00008DA8
			[Token(Token = "0x60019D5")]
			[Address(RVA = "0x50A4B0", Offset = "0x5098B0", VA = "0x1050A4B0")]
			public bool Parse(string text, XsdDateTimeFlags kinds)
			{
				return default(bool);
			}

			// Token: 0x060019D6 RID: 6614 RVA: 0x0000ABC0 File Offset: 0x00008DC0
			[Token(Token = "0x60019D6")]
			[Address(RVA = "0x509DB0", Offset = "0x5091B0", VA = "0x10509DB0")]
			private bool ParseDate(int start)
			{
				return default(bool);
			}

			// Token: 0x060019D7 RID: 6615 RVA: 0x0000ABD8 File Offset: 0x00008DD8
			[Token(Token = "0x60019D7")]
			[Address(RVA = "0x509FA0", Offset = "0x5093A0", VA = "0x10509FA0")]
			private bool ParseTimeAndZoneAndWhitespace(int start)
			{
				return default(bool);
			}

			// Token: 0x060019D8 RID: 6616 RVA: 0x0000ABF0 File Offset: 0x00008DF0
			[Token(Token = "0x60019D8")]
			[Address(RVA = "0x509F70", Offset = "0x509370", VA = "0x10509F70")]
			private bool ParseTimeAndWhitespace(int start)
			{
				return default(bool);
			}

			// Token: 0x060019D9 RID: 6617 RVA: 0x0000AC08 File Offset: 0x00008E08
			[Token(Token = "0x60019D9")]
			[Address(RVA = "0x509FE0", Offset = "0x5093E0", VA = "0x10509FE0")]
			private bool ParseTime(ref int start)
			{
				return default(bool);
			}

			// Token: 0x060019DA RID: 6618 RVA: 0x0000AC20 File Offset: 0x00008E20
			[Token(Token = "0x60019DA")]
			[Address(RVA = "0x50A2C0", Offset = "0x5096C0", VA = "0x1050A2C0")]
			private bool ParseZoneAndWhitespace(int start)
			{
				return default(bool);
			}

			// Token: 0x060019DB RID: 6619 RVA: 0x0000AC38 File Offset: 0x00008E38
			[Token(Token = "0x60019DB")]
			[Address(RVA = "0x509C80", Offset = "0x509080", VA = "0x10509C80")]
			private bool Parse4Dig(int start, ref int num)
			{
				return default(bool);
			}

			// Token: 0x060019DC RID: 6620 RVA: 0x0000AC50 File Offset: 0x00008E50
			[Token(Token = "0x60019DC")]
			[Address(RVA = "0x509C00", Offset = "0x509000", VA = "0x10509C00")]
			private bool Parse2Dig(int start, ref int num)
			{
				return default(bool);
			}

			// Token: 0x060019DD RID: 6621 RVA: 0x0000AC68 File Offset: 0x00008E68
			[Token(Token = "0x60019DD")]
			[Address(RVA = "0x509D70", Offset = "0x509170", VA = "0x10509D70")]
			private bool ParseChar(int start, char ch)
			{
				return default(bool);
			}

			// Token: 0x060019DE RID: 6622 RVA: 0x0000AC80 File Offset: 0x00008E80
			[Token(Token = "0x60019DE")]
			[Address(RVA = "0x50B200", Offset = "0x50A600", VA = "0x1050B200")]
			private static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right)
			{
				return default(bool);
			}

			// Token: 0x060019DF RID: 6623 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60019DF")]
			[Address(RVA = "0x50B210", Offset = "0x50A610", VA = "0x1050B210")]
			static Parser()
			{
			}

			// Token: 0x04000E37 RID: 3639
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000E37")]
			public XsdDateTime.DateTimeTypeCode typeCode;

			// Token: 0x04000E38 RID: 3640
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000E38")]
			public int year;

			// Token: 0x04000E39 RID: 3641
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000E39")]
			public int month;

			// Token: 0x04000E3A RID: 3642
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000E3A")]
			public int day;

			// Token: 0x04000E3B RID: 3643
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000E3B")]
			public int hour;

			// Token: 0x04000E3C RID: 3644
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000E3C")]
			public int minute;

			// Token: 0x04000E3D RID: 3645
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000E3D")]
			public int second;

			// Token: 0x04000E3E RID: 3646
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000E3E")]
			public int fraction;

			// Token: 0x04000E3F RID: 3647
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000E3F")]
			public XsdDateTime.XsdDateTimeKind kind;

			// Token: 0x04000E40 RID: 3648
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000E40")]
			public int zoneHour;

			// Token: 0x04000E41 RID: 3649
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000E41")]
			public int zoneMinute;

			// Token: 0x04000E42 RID: 3650
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000E42")]
			private string text;

			// Token: 0x04000E43 RID: 3651
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000E43")]
			private int length;

			// Token: 0x04000E44 RID: 3652
			[Token(Token = "0x4000E44")]
			private static int[] Power10;
		}
	}
}
