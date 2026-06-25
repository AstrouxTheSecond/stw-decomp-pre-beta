using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000149 RID: 329
	[Token(Token = "0x2000149")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class X509CertificateImplCollection : IDisposable
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000711")]
		[Address(RVA = "0x94C750", Offset = "0x94BB50", VA = "0x1094C750")]
		public X509CertificateImplCollection()
		{
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000712")]
		[Address(RVA = "0x94C5D0", Offset = "0x94B9D0", VA = "0x1094C5D0")]
		private X509CertificateImplCollection(X509CertificateImplCollection other)
		{
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00004920 File Offset: 0x00002B20
		[Token(Token = "0x17000124")]
		public int Count
		{
			[Token(Token = "0x6000713")]
			[Address(RVA = "0x94C7B0", Offset = "0x94BBB0", VA = "0x1094C7B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000125")]
		public X509CertificateImpl Item
		{
			[Token(Token = "0x6000714")]
			[Address(RVA = "0x94C7F0", Offset = "0x94BBF0", VA = "0x1094C7F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000715")]
		[Address(RVA = "0x94C320", Offset = "0x94B720", VA = "0x1094C320")]
		public void Add(X509CertificateImpl impl, bool takeOwnership)
		{
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000716")]
		[Address(RVA = "0x94C390", Offset = "0x94B790", VA = "0x1094C390")]
		public X509CertificateImplCollection Clone()
		{
			return null;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000717")]
		[Address(RVA = "0x94C560", Offset = "0x94B960", VA = "0x1094C560", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000718")]
		[Address(RVA = "0x94C3E0", Offset = "0x94B7E0", VA = "0x1094C3E0", Slot = "5")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000719")]
		[Address(RVA = "0x428810", Offset = "0x427C10", VA = "0x10428810", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x040004A5 RID: 1189
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A5")]
		private List<X509CertificateImpl> list;
	}
}
