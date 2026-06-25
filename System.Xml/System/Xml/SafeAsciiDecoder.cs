using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000E7 RID: 231
	[Token(Token = "0x20000E7")]
	internal class SafeAsciiDecoder : Decoder
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BA8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public SafeAsciiDecoder()
		{
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00006630 File Offset: 0x00004830
		[Token(Token = "0x6000BA9")]
		[Address(RVA = "0x3D1010", Offset = "0x3D0410", VA = "0x103D1010", Slot = "5")]
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00006648 File Offset: 0x00004848
		[Token(Token = "0x6000BAA")]
		[Address(RVA = "0x3D2B60", Offset = "0x3D1F60", VA = "0x103D2B60", Slot = "8")]
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BAB")]
		[Address(RVA = "0x3D2AD0", Offset = "0x3D1ED0", VA = "0x103D2AD0", Slot = "11")]
		public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
		{
		}
	}
}
