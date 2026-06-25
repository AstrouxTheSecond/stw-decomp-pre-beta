using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001B6 RID: 438
	[Token(Token = "0x20001B6")]
	[Serializable]
	internal sealed class InternalDecoderBestFitFallback : DecoderFallback
	{
		// Token: 0x06000FF9 RID: 4089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000FF9")]
		[Address(RVA = "0xB89F30", Offset = "0xB89330", VA = "0x10B89F30")]
		internal InternalDecoderBestFitFallback(Encoding encoding)
		{
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000FFA")]
		[Address(RVA = "0xB89E50", Offset = "0xB89250", VA = "0x10B89E50", Slot = "4")]
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0000CD08 File Offset: 0x0000AF08
		[Token(Token = "0x1700017F")]
		public override int MaxCharCount
		{
			[Token(Token = "0x6000FFB")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0000CD20 File Offset: 0x0000AF20
		[Token(Token = "0x6000FFC")]
		[Address(RVA = "0xB89EA0", Offset = "0xB892A0", VA = "0x10B89EA0", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0000CD38 File Offset: 0x0000AF38
		[Token(Token = "0x6000FFD")]
		[Address(RVA = "0x76F690", Offset = "0x76EA90", VA = "0x1076F690", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040008B2 RID: 2226
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008B2")]
		internal Encoding encoding;

		// Token: 0x040008B3 RID: 2227
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008B3")]
		internal char[] arrayBestFit;

		// Token: 0x040008B4 RID: 2228
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008B4")]
		internal char cReplacement;
	}
}
