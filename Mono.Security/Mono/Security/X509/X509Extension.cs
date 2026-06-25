using System;
using System.Text;
using Cpp2IlInjected;

namespace Mono.Security.X509
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	public class X509Extension
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x10626A0", Offset = "0x1061AA0", VA = "0x110626A0")]
		public X509Extension(ASN1 asn1)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		protected virtual void Decode()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x10622F0", Offset = "0x10616F0", VA = "0x110622F0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x10624F0", Offset = "0x10618F0", VA = "0x110624F0")]
		private void WriteLine(StringBuilder sb, int n, int pos)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x1062410", Offset = "0x1061810", VA = "0x11062410", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000044")]
		protected string extnOid;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000045")]
		protected bool extnCritical;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000046")]
		protected ASN1 extnValue;
	}
}
