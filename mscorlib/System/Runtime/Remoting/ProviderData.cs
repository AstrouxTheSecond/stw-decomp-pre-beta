using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	// Token: 0x02000460 RID: 1120
	[Token(Token = "0x2000460")]
	internal class ProviderData
	{
		// Token: 0x060023A7 RID: 9127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A7")]
		[Address(RVA = "0x5F8250", Offset = "0x5F7650", VA = "0x105F8250")]
		public void CopyFrom(ProviderData other)
		{
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A8")]
		[Address(RVA = "0x5EFCD0", Offset = "0x5EF0D0", VA = "0x105EFCD0")]
		public ProviderData()
		{
		}

		// Token: 0x04001529 RID: 5417
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001529")]
		internal string Ref;

		// Token: 0x0400152A RID: 5418
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400152A")]
		internal string Type;

		// Token: 0x0400152B RID: 5419
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400152B")]
		internal string Id;

		// Token: 0x0400152C RID: 5420
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400152C")]
		internal Hashtable CustomProperties;

		// Token: 0x0400152D RID: 5421
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400152D")]
		internal IList CustomData;
	}
}
