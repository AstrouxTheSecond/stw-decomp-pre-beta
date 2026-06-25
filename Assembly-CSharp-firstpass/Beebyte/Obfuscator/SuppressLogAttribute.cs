using System;
using Cpp2IlInjected;

namespace Beebyte.Obfuscator
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000018")]
	public class SuppressLogAttribute : Attribute
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private SuppressLogAttribute()
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public SuppressLogAttribute(MessageCode messageCode)
		{
		}

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000049")]
		private readonly MessageCode _messageCode;
	}
}
