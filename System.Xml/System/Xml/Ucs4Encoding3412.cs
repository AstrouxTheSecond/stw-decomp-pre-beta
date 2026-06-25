using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000EC RID: 236
	[Token(Token = "0x20000EC")]
	internal class Ucs4Encoding3412 : Ucs4Encoding
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BC5")]
		[Address(RVA = "0x37D140", Offset = "0x37C540", VA = "0x1037D140")]
		public Ucs4Encoding3412()
		{
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000320")]
		public override string EncodingName
		{
			[Token(Token = "0x6000BC6")]
			[Address(RVA = "0x37D1C0", Offset = "0x37C5C0", VA = "0x1037D1C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BC7")]
		[Address(RVA = "0x37D0D0", Offset = "0x37C4D0", VA = "0x1037D0D0", Slot = "6")]
		public override byte[] GetPreamble()
		{
			return null;
		}
	}
}
