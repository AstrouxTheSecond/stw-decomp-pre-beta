using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class X509CertificateCollection : CollectionBase, IEnumerable
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x4B18C0", Offset = "0x4B0CC0", VA = "0x104B18C0")]
		public X509CertificateCollection()
		{
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000024")]
		public X509Certificate Item
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0x1060DC0", Offset = "0x10601C0", VA = "0x11060DC0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x1060CA0", Offset = "0x10600A0", VA = "0x11060CA0")]
		public int Add(X509Certificate value)
		{
			return 0;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x1060D30", Offset = "0x1060130", VA = "0x11060D30")]
		public new X509CertificateCollection.X509CertificateEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x933CF0", Offset = "0x9330F0", VA = "0x10933CF0", Slot = "18")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000021F0 File Offset: 0x000003F0
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x933CB0", Offset = "0x9330B0", VA = "0x10933CB0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x200000F")]
		public class X509CertificateEnumerator : IEnumerator
		{
			// Token: 0x0600007C RID: 124 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x1060FE0", Offset = "0x10603E0", VA = "0x11060FE0")]
			public X509CertificateEnumerator(X509CertificateCollection mappings)
			{
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000025")]
			public X509Certificate Current
			{
				[Token(Token = "0x600007D")]
				[Address(RVA = "0x1061040", Offset = "0x1060440", VA = "0x11061040")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x0600007E RID: 126 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000026")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600007E")]
				[Address(RVA = "0x1060F90", Offset = "0x1060390", VA = "0x11060F90", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00002208 File Offset: 0x00000408
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x1060EA0", Offset = "0x10602A0", VA = "0x11060EA0", Slot = "4")]
			bool IEnumerator.MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000080")]
			[Address(RVA = "0x1060EF0", Offset = "0x10602F0", VA = "0x11060EF0", Slot = "6")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00002220 File Offset: 0x00000420
			[Token(Token = "0x6000081")]
			[Address(RVA = "0x1060E50", Offset = "0x1060250", VA = "0x11060E50")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x04000043 RID: 67
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000043")]
			private IEnumerator enumerator;
		}
	}
}
