using System;
using System.Diagnostics;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C6 RID: 198
	[Token(Token = "0x20000C6")]
	public static class StackTraceUtility
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000578")]
		[Address(RVA = "0xCA4EA0", Offset = "0xCA42A0", VA = "0x10CA4EA0")]
		[RequiredByNativeCode]
		internal static void SetProjectFolder(string folder)
		{
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000579")]
		[Address(RVA = "0xCA4AB0", Offset = "0xCA3EB0", VA = "0x10CA4AB0")]
		[RequiredByNativeCode]
		public static string ExtractStackTrace()
		{
			return null;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057A")]
		[Address(RVA = "0xCA4BE0", Offset = "0xCA3FE0", VA = "0x10CA4BE0")]
		[RequiredByNativeCode]
		internal static void ExtractStringFromExceptionInternal(object exceptiono, out string message, out string stackTrace)
		{
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600057B")]
		[Address(RVA = "0xCA45D0", Offset = "0xCA39D0", VA = "0x10CA45D0")]
		internal static string ExtractFormattedStackTrace(StackTrace stackTrace)
		{
			return null;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600057C")]
		[Address(RVA = "0xCA4F60", Offset = "0xCA4360", VA = "0x10CA4F60")]
		static StackTraceUtility()
		{
		}

		// Token: 0x0400037C RID: 892
		[Token(Token = "0x400037C")]
		private static string projectFolder;
	}
}
