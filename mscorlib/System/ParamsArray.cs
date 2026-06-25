using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000122 RID: 290
	[Token(Token = "0x2000122")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct ParamsArray
	{
		// Token: 0x06000A0D RID: 2573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0D")]
		[Address(RVA = "0xB093B0", Offset = "0xB087B0", VA = "0x10B093B0")]
		public ParamsArray(object arg0)
		{
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0E")]
		[Address(RVA = "0xB094B0", Offset = "0xB088B0", VA = "0x10B094B0")]
		public ParamsArray(object arg0, object arg1)
		{
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0F")]
		[Address(RVA = "0xB09340", Offset = "0xB08740", VA = "0x10B09340")]
		public ParamsArray(object arg0, object arg1, object arg2)
		{
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A10")]
		[Address(RVA = "0xB09420", Offset = "0xB08820", VA = "0x10B09420")]
		public ParamsArray(object[] args)
		{
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00009138 File Offset: 0x00007338
		[Token(Token = "0x170000C6")]
		public int Length
		{
			[Token(Token = "0x6000A11")]
			[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000C7")]
		public object Item
		{
			[Token(Token = "0x6000A12")]
			[Address(RVA = "0xB09520", Offset = "0xB08920", VA = "0x10B09520")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000A13")]
		[Address(RVA = "0xB09280", Offset = "0xB08680", VA = "0x10B09280")]
		private object GetAtSlow(int index)
		{
			return null;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A14")]
		[Address(RVA = "0xB092D0", Offset = "0xB086D0", VA = "0x10B092D0")]
		static ParamsArray()
		{
		}

		// Token: 0x0400045E RID: 1118
		[Token(Token = "0x400045E")]
		private static readonly object[] oneArgArray;

		// Token: 0x0400045F RID: 1119
		[Token(Token = "0x400045F")]
		private static readonly object[] twoArgArray;

		// Token: 0x04000460 RID: 1120
		[Token(Token = "0x4000460")]
		private static readonly object[] threeArgArray;

		// Token: 0x04000461 RID: 1121
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000461")]
		private readonly object arg0;

		// Token: 0x04000462 RID: 1122
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000462")]
		private readonly object arg1;

		// Token: 0x04000463 RID: 1123
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000463")]
		private readonly object arg2;

		// Token: 0x04000464 RID: 1124
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000464")]
		private readonly object[] args;
	}
}
