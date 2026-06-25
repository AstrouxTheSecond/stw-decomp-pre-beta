using System;
using System.Text.RegularExpressions;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngineInternal
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	internal static class WebRequestUtils
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1051970", Offset = "0x1050D70", VA = "0x11051970")]
		[RequiredByNativeCode]
		internal static string RedirectTo(string baseUri, string redirectUri)
		{
			return null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1051360", Offset = "0x1050760", VA = "0x11051360")]
		internal static string MakeInitialUrl(string targetUrl, string localUrl)
		{
			return null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x10516A0", Offset = "0x1050AA0", VA = "0x110516A0")]
		internal static string MakeUriString(Uri targetUri, string targetUrl, bool prependProtocol)
		{
			return null;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x1051A50", Offset = "0x1050E50", VA = "0x11051A50")]
		private static string URLDecode(string encoded)
		{
			return null;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x1051B50", Offset = "0x1050F50", VA = "0x11051B50")]
		static WebRequestUtils()
		{
		}

		// Token: 0x04000001 RID: 1
		[Token(Token = "0x4000001")]
		private static Regex domainRegex;
	}
}
