using System;
using Cpp2IlInjected;

namespace Mono
{
	// Token: 0x02000005 RID: 5
	[Token(Token = "0x2000005")]
	public static class Runtime
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x8A66F0", Offset = "0x8A5AF0", VA = "0x108A66F0")]
		private static void mono_runtime_install_handlers()
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x8A66F0", Offset = "0x8A5AF0", VA = "0x108A66F0")]
		public static void InstallSignalHandlers()
		{
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x8A6700", Offset = "0x8A5B00", VA = "0x108A6700")]
		private static void mono_runtime_cleanup_handlers()
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x8A6700", Offset = "0x8A5B00", VA = "0x108A6700")]
		public static void RemoveSignalHandlers()
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x8A66E0", Offset = "0x8A5AE0", VA = "0x108A66E0")]
		public static string GetDisplayName()
		{
			return null;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x3574A0", Offset = "0x3568A0", VA = "0x103574A0")]
		private static string GetNativeStackTrace(Exception exception)
		{
			return null;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		public static bool SetGCAllowSynchronousMajor(bool flag)
		{
			return default(bool);
		}
	}
}
