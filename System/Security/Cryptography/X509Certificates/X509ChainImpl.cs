using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014D RID: 333
	[Token(Token = "0x200014D")]
	internal abstract class X509ChainImpl : IDisposable
	{
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600072A RID: 1834
		[Token(Token = "0x1700012B")]
		public abstract bool IsValid { [Token(Token = "0x600072A")] [Address(Slot = "5")] get; }

		// Token: 0x1700012C RID: 300
		// (set) Token: 0x0600072B RID: 1835
		[Token(Token = "0x1700012C")]
		public abstract X509ChainPolicy ChainPolicy { [Token(Token = "0x600072B")] [Address(Slot = "6")] set; }

		// Token: 0x0600072C RID: 1836 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600072C")]
		[Address(RVA = "0x94CB80", Offset = "0x94BF80", VA = "0x1094CB80", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x94CBF0", Offset = "0x94BFF0", VA = "0x1094CBF0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected X509ChainImpl()
		{
		}
	}
}
