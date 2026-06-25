using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000ED RID: 237
	[Token(Token = "0x20000ED")]
	internal abstract class Ucs4Decoder : Decoder
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x00006708 File Offset: 0x00004908
		[Token(Token = "0x6000BC8")]
		[Address(RVA = "0x37CCB0", Offset = "0x37C0B0", VA = "0x1037CCB0", Slot = "5")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000BC9 RID: 3017
		[Token(Token = "0x6000BC9")]
		[Address(Slot = "13")]
		internal abstract int GetFullChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

		// Token: 0x06000BCA RID: 3018 RVA: 0x00006720 File Offset: 0x00004920
		[Token(Token = "0x6000BCA")]
		[Address(RVA = "0x37CCD0", Offset = "0x37C0D0", VA = "0x1037CCD0", Slot = "8")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCB")]
		[Address(RVA = "0x37CB00", Offset = "0x37BF00", VA = "0x1037CB00", Slot = "11")]
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCC")]
		[Address(RVA = "0x37CE20", Offset = "0x37C220", VA = "0x1037CE20")]
		internal void Ucs4ToUTF16(uint code, char[] chars, int charIndex)
		{
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BCD")]
		[Address(RVA = "0x37C4B0", Offset = "0x37B8B0", VA = "0x1037C4B0")]
		protected Ucs4Decoder()
		{
		}

		// Token: 0x04000624 RID: 1572
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000624")]
		internal byte[] lastBytes;

		// Token: 0x04000625 RID: 1573
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000625")]
		internal int lastBytesCount;
	}
}
