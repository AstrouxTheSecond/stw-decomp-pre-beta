using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal class X509CertificateCollection : CollectionBase, IEnumerable
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public X509CertificateCollection()
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000032")]
		public X509Certificate Item
		{
			[Token(Token = "0x6000142")]
			[Address(RVA = "0x933D30", Offset = "0x933130", VA = "0x10933D30")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000029D0 File Offset: 0x00000BD0
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x933B90", Offset = "0x932F90", VA = "0x10933B90")]
		public int Add(X509Certificate value)
		{
			return 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x933C20", Offset = "0x933020", VA = "0x10933C20")]
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x933CF0", Offset = "0x9330F0", VA = "0x10933CF0", Slot = "18")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x933CB0", Offset = "0x9330B0", VA = "0x10933CB0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0200003A RID: 58
		[Token(Token = "0x200003A")]
		public class X509CertificateEnumerator : IEnumerator
		{
			// Token: 0x06000147 RID: 327 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000147")]
			[Address(RVA = "0x933F00", Offset = "0x933300", VA = "0x10933F00")]
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000148 RID: 328 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000033")]
			public X509Certificate Current
			{
				[Token(Token = "0x6000148")]
				[Address(RVA = "0x933F60", Offset = "0x933360", VA = "0x10933F60")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000034")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000149")]
				[Address(RVA = "0x933EB0", Offset = "0x9332B0", VA = "0x10933EB0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00002A00 File Offset: 0x00000C00
			[Token(Token = "0x600014A")]
			[Address(RVA = "0x933E10", Offset = "0x933210", VA = "0x10933E10", Slot = "4")]
			bool IEnumerator.MoveNext()
			{
				return default(bool);
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600014B")]
			[Address(RVA = "0x933E60", Offset = "0x933260", VA = "0x10933E60", Slot = "6")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00002A18 File Offset: 0x00000C18
			[Token(Token = "0x600014C")]
			[Address(RVA = "0x933DC0", Offset = "0x9331C0", VA = "0x10933DC0")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x040000FC RID: 252
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000FC")]
			private IEnumerator enumerator;
		}
	}
}
