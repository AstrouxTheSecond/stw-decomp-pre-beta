using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E6 RID: 230
	[Token(Token = "0x20000E6")]
	internal class UTF16Decoder : Decoder
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BA3")]
		[Address(RVA = "0x37C280", Offset = "0x37B680", VA = "0x1037C280")]
		public UTF16Decoder(bool bigEndian)
		{
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000065E8 File Offset: 0x000047E8
		[Token(Token = "0x6000BA4")]
		[Address(RVA = "0x37BFF0", Offset = "0x37B3F0", VA = "0x1037BFF0", Slot = "5")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00006600 File Offset: 0x00004800
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0x37BF30", Offset = "0x37B330", VA = "0x1037BF30", Slot = "6")]
		public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
		{
			return 0;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00006618 File Offset: 0x00004818
		[Token(Token = "0x6000BA6")]
		[Address(RVA = "0x37C020", Offset = "0x37B420", VA = "0x1037C020", Slot = "8")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BA7")]
		[Address(RVA = "0x37BC90", Offset = "0x37B090", VA = "0x1037BC90", Slot = "11")]
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
		}

		// Token: 0x04000621 RID: 1569
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000621")]
		private bool bigEndian;

		// Token: 0x04000622 RID: 1570
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000622")]
		private int lastByte;
	}
}
