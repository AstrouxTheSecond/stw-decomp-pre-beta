using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000097 RID: 151
	[Token(Token = "0x2000097")]
	internal sealed class RegexBoyerMoore
	{
		// Token: 0x060002ED RID: 749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x937AA0", Offset = "0x936EA0", VA = "0x10937AA0")]
		internal RegexBoyerMoore(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture)
		{
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000031B0 File Offset: 0x000013B0
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x9376D0", Offset = "0x936AD0", VA = "0x109376D0")]
		private bool MatchPattern(string text, int index)
		{
			return default(bool);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000031C8 File Offset: 0x000013C8
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x937660", Offset = "0x936A60", VA = "0x10937660")]
		internal bool IsMatch(string text, int index, int beglimit, int endlimit)
		{
			return default(bool);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000031E0 File Offset: 0x000013E0
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x9377E0", Offset = "0x936BE0", VA = "0x109377E0")]
		internal int Scan(string text, int index, int beglimit, int endlimit)
		{
			return 0;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000263 RID: 611
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000263")]
		internal int[] _positive;

		// Token: 0x04000264 RID: 612
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000264")]
		internal int[] _negativeASCII;

		// Token: 0x04000265 RID: 613
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000265")]
		internal int[][] _negativeUnicode;

		// Token: 0x04000266 RID: 614
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000266")]
		internal string _pattern;

		// Token: 0x04000267 RID: 615
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000267")]
		internal int _lowASCII;

		// Token: 0x04000268 RID: 616
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000268")]
		internal int _highASCII;

		// Token: 0x04000269 RID: 617
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000269")]
		internal bool _rightToLeft;

		// Token: 0x0400026A RID: 618
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x400026A")]
		internal bool _caseInsensitive;

		// Token: 0x0400026B RID: 619
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400026B")]
		internal CultureInfo _culture;
	}
}
