using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014E RID: 334
	[Token(Token = "0x200014E")]
	internal class X509ChainImplMono : X509ChainImpl
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000730")]
		[Address(RVA = "0x94CAB0", Offset = "0x94BEB0", VA = "0x1094CAB0")]
		public X509ChainImplMono(bool useMachineContext)
		{
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00004968 File Offset: 0x00002B68
		[Token(Token = "0x1700012D")]
		public override bool IsValid
		{
			[Token(Token = "0x6000731")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700012E RID: 302
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700012E")]
		public override X509ChainPolicy ChainPolicy
		{
			[Token(Token = "0x6000732")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "6")]
			set
			{
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000733")]
		[Address(RVA = "0x94CA70", Offset = "0x94BE70", VA = "0x1094CA70")]
		static X509ChainImplMono()
		{
		}

		// Token: 0x040004A9 RID: 1193
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004A9")]
		private StoreLocation location;

		// Token: 0x040004AA RID: 1194
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004AA")]
		private X509ChainElementCollection elements;

		// Token: 0x040004AB RID: 1195
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004AB")]
		private X509ChainPolicy policy;

		// Token: 0x040004AC RID: 1196
		[Token(Token = "0x40004AC")]
		private static X509ChainStatus[] Empty;
	}
}
