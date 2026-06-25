using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C9 RID: 713
	[Token(Token = "0x20002C9")]
	internal class HebrewNumber
	{
		// Token: 0x06001968 RID: 6504 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001968")]
		[Address(RVA = "0xA80020", Offset = "0xA7F420", VA = "0x10A80020")]
		internal static string ToString(int Number)
		{
			return null;
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00010F80 File Offset: 0x0000F180
		[Token(Token = "0x6001969")]
		[Address(RVA = "0xA7FE70", Offset = "0xA7F270", VA = "0x10A7FE70")]
		internal static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context)
		{
			return HebrewNumberParsingState.InvalidHebrewNumber;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00010F98 File Offset: 0x0000F198
		[Token(Token = "0x600196A")]
		[Address(RVA = "0xA7FDA0", Offset = "0xA7F1A0", VA = "0x10A7FDA0")]
		internal static bool IsDigit(char ch)
		{
			return default(bool);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600196B")]
		[Address(RVA = "0xA80260", Offset = "0xA7F660", VA = "0x10A80260")]
		static HebrewNumber()
		{
		}

		// Token: 0x04000DDD RID: 3549
		[Token(Token = "0x4000DDD")]
		private static HebrewNumber.HebrewValue[] HebrewValues;

		// Token: 0x04000DDE RID: 3550
		[Token(Token = "0x4000DDE")]
		private static char maxHebrewNumberCh;

		// Token: 0x04000DDF RID: 3551
		[Token(Token = "0x4000DDF")]
		private static readonly HebrewNumber.HS[][] NumberPasingState;

		// Token: 0x020002CA RID: 714
		[Token(Token = "0x20002CA")]
		private enum HebrewToken
		{
			// Token: 0x04000DE1 RID: 3553
			[Token(Token = "0x4000DE1")]
			Invalid = -1,
			// Token: 0x04000DE2 RID: 3554
			[Token(Token = "0x4000DE2")]
			Digit400,
			// Token: 0x04000DE3 RID: 3555
			[Token(Token = "0x4000DE3")]
			Digit200_300,
			// Token: 0x04000DE4 RID: 3556
			[Token(Token = "0x4000DE4")]
			Digit100,
			// Token: 0x04000DE5 RID: 3557
			[Token(Token = "0x4000DE5")]
			Digit10,
			// Token: 0x04000DE6 RID: 3558
			[Token(Token = "0x4000DE6")]
			Digit1,
			// Token: 0x04000DE7 RID: 3559
			[Token(Token = "0x4000DE7")]
			Digit6_7,
			// Token: 0x04000DE8 RID: 3560
			[Token(Token = "0x4000DE8")]
			Digit7,
			// Token: 0x04000DE9 RID: 3561
			[Token(Token = "0x4000DE9")]
			Digit9,
			// Token: 0x04000DEA RID: 3562
			[Token(Token = "0x4000DEA")]
			SingleQuote,
			// Token: 0x04000DEB RID: 3563
			[Token(Token = "0x4000DEB")]
			DoubleQuote
		}

		// Token: 0x020002CB RID: 715
		[Token(Token = "0x20002CB")]
		private class HebrewValue
		{
			// Token: 0x0600196C RID: 6508 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600196C")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal HebrewValue(HebrewNumber.HebrewToken token, int value)
			{
			}

			// Token: 0x04000DEC RID: 3564
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000DEC")]
			internal HebrewNumber.HebrewToken token;

			// Token: 0x04000DED RID: 3565
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000DED")]
			internal int value;
		}

		// Token: 0x020002CC RID: 716
		[Token(Token = "0x20002CC")]
		internal enum HS
		{
			// Token: 0x04000DEF RID: 3567
			[Token(Token = "0x4000DEF")]
			_err = -1,
			// Token: 0x04000DF0 RID: 3568
			[Token(Token = "0x4000DF0")]
			Start,
			// Token: 0x04000DF1 RID: 3569
			[Token(Token = "0x4000DF1")]
			S400,
			// Token: 0x04000DF2 RID: 3570
			[Token(Token = "0x4000DF2")]
			S400_400,
			// Token: 0x04000DF3 RID: 3571
			[Token(Token = "0x4000DF3")]
			S400_X00,
			// Token: 0x04000DF4 RID: 3572
			[Token(Token = "0x4000DF4")]
			S400_X0,
			// Token: 0x04000DF5 RID: 3573
			[Token(Token = "0x4000DF5")]
			X00_DQ,
			// Token: 0x04000DF6 RID: 3574
			[Token(Token = "0x4000DF6")]
			S400_X00_X0,
			// Token: 0x04000DF7 RID: 3575
			[Token(Token = "0x4000DF7")]
			X0_DQ,
			// Token: 0x04000DF8 RID: 3576
			[Token(Token = "0x4000DF8")]
			X,
			// Token: 0x04000DF9 RID: 3577
			[Token(Token = "0x4000DF9")]
			X0,
			// Token: 0x04000DFA RID: 3578
			[Token(Token = "0x4000DFA")]
			X00,
			// Token: 0x04000DFB RID: 3579
			[Token(Token = "0x4000DFB")]
			S400_DQ,
			// Token: 0x04000DFC RID: 3580
			[Token(Token = "0x4000DFC")]
			S400_400_DQ,
			// Token: 0x04000DFD RID: 3581
			[Token(Token = "0x4000DFD")]
			S400_400_100,
			// Token: 0x04000DFE RID: 3582
			[Token(Token = "0x4000DFE")]
			S9,
			// Token: 0x04000DFF RID: 3583
			[Token(Token = "0x4000DFF")]
			X00_S9,
			// Token: 0x04000E00 RID: 3584
			[Token(Token = "0x4000E00")]
			S9_DQ,
			// Token: 0x04000E01 RID: 3585
			[Token(Token = "0x4000E01")]
			END = 100
		}
	}
}
