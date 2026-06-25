using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004CF RID: 1231
	[Token(Token = "0x20004CF")]
	internal class MethodReturnDictionary : MessageDictionary
	{
		// Token: 0x060025FC RID: 9724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025FC")]
		[Address(RVA = "0x5F6CC0", Offset = "0x5F60C0", VA = "0x105F6CC0")]
		public MethodReturnDictionary(IMethodReturnMessage message)
		{
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60025FD")]
		[Address(RVA = "0x5F69E0", Offset = "0x5F5DE0", VA = "0x105F69E0")]
		static MethodReturnDictionary()
		{
		}

		// Token: 0x04001624 RID: 5668
		[Token(Token = "0x4001624")]
		public static string[] InternalReturnKeys;

		// Token: 0x04001625 RID: 5669
		[Token(Token = "0x4001625")]
		public static string[] InternalExceptionKeys;
	}
}
