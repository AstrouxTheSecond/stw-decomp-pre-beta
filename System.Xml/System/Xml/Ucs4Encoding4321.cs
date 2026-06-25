using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000EA RID: 234
	[Token(Token = "0x20000EA")]
	internal class Ucs4Encoding4321 : Ucs4Encoding
	{
		// Token: 0x06000BBF RID: 3007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x37D260", Offset = "0x37C660", VA = "0x1037D260")]
		public Ucs4Encoding4321()
		{
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700031E")]
		public override string EncodingName
		{
			[Token(Token = "0x6000BC0")]
			[Address(RVA = "0x37D2E0", Offset = "0x37C6E0", VA = "0x1037D2E0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC1")]
		[Address(RVA = "0x37D1F0", Offset = "0x37C5F0", VA = "0x1037D1F0", Slot = "6")]
		public override byte[] GetPreamble()
		{
			return null;
		}
	}
}
