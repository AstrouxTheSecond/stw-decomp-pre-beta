using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000035 RID: 53
	[Token(Token = "0x2000035")]
	internal class CharEntityEncoderFallbackBuffer : EncoderFallbackBuffer
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x64AC20", Offset = "0x64A020", VA = "0x1064AC20")]
		internal CharEntityEncoderFallbackBuffer(CharEntityEncoderFallback parent)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x64A9C0", Offset = "0x649DC0", VA = "0x1064A9C0", Slot = "4")]
		public override bool Fallback(char charUnknown, int index)
		{
			return default(bool);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x64A780", Offset = "0x649B80", VA = "0x1064A780", Slot = "5")]
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			return default(bool);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x64AB80", Offset = "0x649F80", VA = "0x1064AB80", Slot = "6")]
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x64ABD0", Offset = "0x649FD0", VA = "0x1064ABD0", Slot = "7")]
		public override bool MovePrevious()
		{
			return default(bool);
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x17000061")]
		public override int Remaining
		{
			[Token(Token = "0x6000188")]
			[Address(RVA = "0x64AC70", Offset = "0x64A070", VA = "0x1064AC70", Slot = "8")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x64ABF0", Offset = "0x649FF0", VA = "0x1064ABF0", Slot = "9")]
		public override void Reset()
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x64AC00", Offset = "0x64A000", VA = "0x1064AC00")]
		private int SurrogateCharToUtf32(char highSurrogate, char lowSurrogate)
		{
			return 0;
		}

		// Token: 0x0400018D RID: 397
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400018D")]
		private CharEntityEncoderFallback parent;

		// Token: 0x0400018E RID: 398
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400018E")]
		private string charEntity;

		// Token: 0x0400018F RID: 399
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400018F")]
		private int charEntityIndex;
	}
}
