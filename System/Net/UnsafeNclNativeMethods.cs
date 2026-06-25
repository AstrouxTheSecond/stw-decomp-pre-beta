using System;
using System.Security;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001AF RID: 431
	[Token(Token = "0x20001AF")]
	internal static class UnsafeNclNativeMethods
	{
		// Token: 0x020001B0 RID: 432
		[Token(Token = "0x20001B0")]
		internal static class HttpApi
		{
			// Token: 0x0600096B RID: 2411 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600096B")]
			[Address(RVA = "0x547450", Offset = "0x546850", VA = "0x10547450")]
			static HttpApi()
			{
			}

			// Token: 0x04000686 RID: 1670
			[Token(Token = "0x4000686")]
			private static string[] m_Strings;

			// Token: 0x020001B1 RID: 433
			[Token(Token = "0x20001B1")]
			internal static class HTTP_REQUEST_HEADER_ID
			{
				// Token: 0x0600096C RID: 2412 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600096C")]
				[Address(RVA = "0x546710", Offset = "0x545B10", VA = "0x10546710")]
				internal static string ToString(int position)
				{
					return null;
				}

				// Token: 0x0600096D RID: 2413 RVA: 0x00002053 File Offset: 0x00000253
				// Note: this type is marked as 'beforefieldinit'.
				[Token(Token = "0x600096D")]
				[Address(RVA = "0x546780", Offset = "0x545B80", VA = "0x10546780")]
				static HTTP_REQUEST_HEADER_ID()
				{
				}

				// Token: 0x04000687 RID: 1671
				[Token(Token = "0x4000687")]
				private static string[] m_Strings;
			}
		}

		// Token: 0x020001B2 RID: 434
		[Token(Token = "0x20001B2")]
		internal static class SecureStringHelper
		{
			// Token: 0x0600096E RID: 2414 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600096E")]
			[Address(RVA = "0x5492B0", Offset = "0x5486B0", VA = "0x105492B0")]
			internal static string CreateString(SecureString secureString)
			{
				return null;
			}

			// Token: 0x0600096F RID: 2415 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600096F")]
			[Address(RVA = "0x549230", Offset = "0x548630", VA = "0x10549230")]
			internal static SecureString CreateSecureString(string plainString)
			{
				return null;
			}
		}
	}
}
