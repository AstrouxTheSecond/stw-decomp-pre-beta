using System;
using Cpp2IlInjected;

namespace System.Text
{
	// Token: 0x020001C1 RID: 449
	[Token(Token = "0x20001C1")]
	[Serializable]
	internal class InternalEncoderBestFitFallback : EncoderFallback
	{
		// Token: 0x0600104C RID: 4172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600104C")]
		[Address(RVA = "0xB8A6A0", Offset = "0xB89AA0", VA = "0x10B8A6A0")]
		internal InternalEncoderBestFitFallback(Encoding encoding)
		{
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600104D")]
		[Address(RVA = "0xB8A5B0", Offset = "0xB899B0", VA = "0x10B8A5B0", Slot = "4")]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return null;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0000D038 File Offset: 0x0000B238
		[Token(Token = "0x17000191")]
		public override int MaxCharCount
		{
			[Token(Token = "0x600104E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0000D050 File Offset: 0x0000B250
		[Token(Token = "0x600104F")]
		[Address(RVA = "0xB8A600", Offset = "0xB89A00", VA = "0x10B8A600", Slot = "0")]
		public override bool Equals(object value)
		{
			return default(bool);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0000D068 File Offset: 0x0000B268
		[Token(Token = "0x6001050")]
		[Address(RVA = "0x76F690", Offset = "0x76EA90", VA = "0x1076F690", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040008CC RID: 2252
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008CC")]
		internal Encoding encoding;

		// Token: 0x040008CD RID: 2253
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008CD")]
		internal char[] arrayBestFit;
	}
}
