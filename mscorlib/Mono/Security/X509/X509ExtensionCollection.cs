using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal sealed class X509ExtensionCollection : CollectionBase, IEnumerable
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public X509ExtensionCollection()
		{
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x935070", Offset = "0x934470", VA = "0x10935070")]
		public X509ExtensionCollection(ASN1 asn1)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x933CF0", Offset = "0x9330F0", VA = "0x10933CF0", Slot = "18")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x04000100 RID: 256
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000100")]
		private bool readOnly;
	}
}
