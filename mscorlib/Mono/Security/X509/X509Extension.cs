using System;
using System.Text;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x0200003B RID: 59
	[Token(Token = "0x200003B")]
	internal class X509Extension
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x935500", Offset = "0x934900", VA = "0x10935500")]
		public X509Extension(ASN1 asn1)
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		protected virtual void Decode()
		{
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x935150", Offset = "0x934550", VA = "0x10935150", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x935350", Offset = "0x934750", VA = "0x10935350")]
		private void WriteLine(StringBuilder sb, int n, int pos)
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x935270", Offset = "0x934670", VA = "0x10935270", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000FD")]
		protected string extnOid;

		// Token: 0x040000FE RID: 254
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000FE")]
		protected bool extnCritical;

		// Token: 0x040000FF RID: 255
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000FF")]
		protected ASN1 extnValue;
	}
}
