using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000052")]
	internal class TernaryTreeReadOnly
	{
		// Token: 0x0600023B RID: 571 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600023B")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public TernaryTreeReadOnly(byte[] nodeBuffer)
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x37BA80", Offset = "0x37AE80", VA = "0x1037BA80")]
		public byte FindCaseInsensitiveString(string stringToFind)
		{
			return 0;
		}

		// Token: 0x040001E1 RID: 481
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001E1")]
		private byte[] nodeBuffer;
	}
}
