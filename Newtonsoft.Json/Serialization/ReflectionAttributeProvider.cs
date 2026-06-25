using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class ReflectionAttributeProvider : IAttributeProvider
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x44B8C0", Offset = "0x44ACC0", VA = "0x1044B8C0")]
		public ReflectionAttributeProvider(object attributeProvider)
		{
		}

		// Token: 0x04000269 RID: 617
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000269")]
		private readonly object _attributeProvider;
	}
}
