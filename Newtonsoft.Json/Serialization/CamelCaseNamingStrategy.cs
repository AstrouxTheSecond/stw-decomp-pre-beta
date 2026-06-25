using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200007B RID: 123
	[Token(Token = "0x200007B")]
	public class CamelCaseNamingStrategy : NamingStrategy
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public CamelCaseNamingStrategy()
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000281")]
		[Address(RVA = "0x298C30", Offset = "0x298030", VA = "0x10298C30", Slot = "7")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
		protected override string ResolvePropertyName(string name)
		{
			return null;
		}
	}
}
