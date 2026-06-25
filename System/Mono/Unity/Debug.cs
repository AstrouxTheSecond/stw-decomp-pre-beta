using System;
using Cpp2IlInjected;
using Mono.Security.Interface;

namespace Mono.Unity
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	internal static class Debug
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x5D7D80", Offset = "0x5D7180", VA = "0x105D7D80")]
		public static void CheckAndThrow(UnityTls.unitytls_errorstate errorState, string context, AlertDescription defaultAlert = AlertDescription.InternalError)
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x5D7CB0", Offset = "0x5D70B0", VA = "0x105D7CB0")]
		public static void CheckAndThrow(UnityTls.unitytls_errorstate errorState, UnityTls.unitytls_x509verify_result verifyResult, string context, AlertDescription defaultAlert = AlertDescription.InternalError)
		{
		}
	}
}
