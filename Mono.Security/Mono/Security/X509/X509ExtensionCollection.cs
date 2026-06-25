using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class X509ExtensionCollection : CollectionBase, IEnumerable
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public X509ExtensionCollection()
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1062210", Offset = "0x1061610", VA = "0x11062210")]
		public X509ExtensionCollection(ASN1 asn1)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x933CF0", Offset = "0x9330F0", VA = "0x10933CF0", Slot = "18")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000047")]
		private bool readOnly;
	}
}
