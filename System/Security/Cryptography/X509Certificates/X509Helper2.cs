using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000154 RID: 340
	[Token(Token = "0x2000154")]
	internal static class X509Helper2
	{
		// Token: 0x06000741 RID: 1857 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000741")]
		[Address(RVA = "0x94DC70", Offset = "0x94D070", VA = "0x1094DC70")]
		internal static void Initialize()
		{
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000742")]
		[Address(RVA = "0x94DD50", Offset = "0x94D150", VA = "0x1094DD50")]
		internal static void ThrowIfContextInvalid(X509CertificateImpl impl)
		{
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000743")]
		[Address(RVA = "0x94DC00", Offset = "0x94D000", VA = "0x1094DC00")]
		internal static X509Certificate2Impl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags, bool disableProvider = false)
		{
			return null;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000744")]
		[Address(RVA = "0x94DAD0", Offset = "0x94CED0", VA = "0x1094DAD0")]
		internal static X509Certificate2Impl Import(X509Certificate cert, bool disableProvider = false)
		{
			return null;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000745")]
		[Address(RVA = "0x94D990", Offset = "0x94CD90", VA = "0x1094D990")]
		internal static X509ChainImpl CreateChainImpl(bool useMachineContext)
		{
			return null;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x000049B0 File Offset: 0x00002BB0
		[Token(Token = "0x6000746")]
		[Address(RVA = "0x94DCC0", Offset = "0x94D0C0", VA = "0x1094DCC0")]
		public static bool IsValid(X509ChainImpl impl)
		{
			return default(bool);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000747")]
		[Address(RVA = "0x94DCF0", Offset = "0x94D0F0", VA = "0x1094DCF0")]
		internal static void ThrowIfContextInvalid(X509ChainImpl impl)
		{
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000748")]
		[Address(RVA = "0x94DA80", Offset = "0x94CE80", VA = "0x1094DA80")]
		internal static Exception GetInvalidChainContextException()
		{
			return null;
		}

		// Token: 0x02000155 RID: 341
		[Token(Token = "0x2000155")]
		private class MyNativeHelper : INativeCertificateHelper
		{
			// Token: 0x06000749 RID: 1865 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000749")]
			[Address(RVA = "0x937520", Offset = "0x936920", VA = "0x10937520", Slot = "4")]
			public X509CertificateImpl Import(X509Certificate cert)
			{
				return null;
			}

			// Token: 0x0600074A RID: 1866 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600074A")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public MyNativeHelper()
			{
			}
		}
	}
}
