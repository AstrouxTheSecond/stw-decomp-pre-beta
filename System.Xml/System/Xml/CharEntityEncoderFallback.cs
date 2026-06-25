using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	internal class CharEntityEncoderFallback : EncoderFallback
	{
		// Token: 0x0600017D RID: 381 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		internal CharEntityEncoderFallback()
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x64AD00", Offset = "0x64A100", VA = "0x1064AD00", Slot = "4")]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x1700005F")]
		public override int MaxCharCount
		{
			[Token(Token = "0x600017F")]
			[Address(RVA = "0x1EFD10", Offset = "0x1EF110", VA = "0x101EFD10", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000060 RID: 96
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000060")]
		internal int StartOffset
		{
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x64AD90", Offset = "0x64A190", VA = "0x1064AD90")]
		internal void Reset(int[] textContentMarks, int endMarkPos)
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x64ACA0", Offset = "0x64A0A0", VA = "0x1064ACA0")]
		internal bool CanReplaceAt(int index)
		{
			return default(bool);
		}

		// Token: 0x04000188 RID: 392
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000188")]
		private CharEntityEncoderFallbackBuffer fallbackBuffer;

		// Token: 0x04000189 RID: 393
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000189")]
		private int[] textContentMarks;

		// Token: 0x0400018A RID: 394
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400018A")]
		private int endMarkPos;

		// Token: 0x0400018B RID: 395
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400018B")]
		private int curMarkPos;

		// Token: 0x0400018C RID: 396
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400018C")]
		private int startOffset;
	}
}
