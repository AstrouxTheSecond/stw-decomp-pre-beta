using System;
using Cpp2IlInjected;

namespace Beebyte.Obfuscator
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x2000014")]
	public class RenameAttribute : Attribute
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private RenameAttribute()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public RenameAttribute(string target)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002096 File Offset: 0x00000296
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		public string GetTarget()
		{
			return null;
		}

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000048")]
		private readonly string target;
	}
}
