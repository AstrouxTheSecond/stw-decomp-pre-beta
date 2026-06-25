using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002EF RID: 751
	[Token(Token = "0x20002EF")]
	internal class Bootstring
	{
		// Token: 0x06001AF0 RID: 6896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001AF0")]
		[Address(RVA = "0x3D3280", Offset = "0x3D2680", VA = "0x103D3280")]
		public Bootstring(char delimiter, int baseNum, int tmin, int tmax, int skew, int damp, int initialBias, int initialN)
		{
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AF1")]
		[Address(RVA = "0x3D2ED0", Offset = "0x3D22D0", VA = "0x103D2ED0")]
		public string Encode(string s, int offset)
		{
			return null;
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x00011FD0 File Offset: 0x000101D0
		[Token(Token = "0x6001AF2")]
		[Address(RVA = "0x3D2EB0", Offset = "0x3D22B0", VA = "0x103D2EB0")]
		private char EncodeDigit(int d)
		{
			return '\0';
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x00011FE8 File Offset: 0x000101E8
		[Token(Token = "0x6001AF3")]
		[Address(RVA = "0x3D2C50", Offset = "0x3D2050", VA = "0x103D2C50")]
		private int DecodeDigit(char c)
		{
			return 0;
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x00012000 File Offset: 0x00010200
		[Token(Token = "0x6001AF4")]
		[Address(RVA = "0x3D2BD0", Offset = "0x3D1FD0", VA = "0x103D2BD0")]
		private int Adapt(int delta, int numPoints, bool firstTime)
		{
			return 0;
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001AF5")]
		[Address(RVA = "0x3D2C80", Offset = "0x3D2080", VA = "0x103D2C80")]
		public string Decode(string s, int offset)
		{
			return null;
		}

		// Token: 0x04000F1F RID: 3871
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F1F")]
		private readonly char delimiter;

		// Token: 0x04000F20 RID: 3872
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F20")]
		private readonly int base_num;

		// Token: 0x04000F21 RID: 3873
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F21")]
		private readonly int tmin;

		// Token: 0x04000F22 RID: 3874
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F22")]
		private readonly int tmax;

		// Token: 0x04000F23 RID: 3875
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F23")]
		private readonly int skew;

		// Token: 0x04000F24 RID: 3876
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000F24")]
		private readonly int damp;

		// Token: 0x04000F25 RID: 3877
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000F25")]
		private readonly int initial_bias;

		// Token: 0x04000F26 RID: 3878
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000F26")]
		private readonly int initial_n;
	}
}
