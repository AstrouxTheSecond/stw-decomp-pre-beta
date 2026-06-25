using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x02000173 RID: 371
	[Token(Token = "0x2000173")]
	internal static class NclUtilities
	{
		// Token: 0x060007E9 RID: 2025 RVA: 0x00004E00 File Offset: 0x00003000
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0x73F930", Offset = "0x73ED30", VA = "0x1073F930")]
		internal static bool IsAddressLocal(IPAddress ipAddress)
		{
			return default(bool);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0x73F910", Offset = "0x73ED10", VA = "0x1073F910")]
		private static IPHostEntry GetLocalHost()
		{
			return null;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014C")]
		internal static IPAddress[] LocalAddresses
		{
			[Token(Token = "0x60007EB")]
			[Address(RVA = "0x73FA20", Offset = "0x73EE20", VA = "0x1073FA20")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014D")]
		private static object LocalAddressesLock
		{
			[Token(Token = "0x60007EC")]
			[Address(RVA = "0x73F9B0", Offset = "0x73EDB0", VA = "0x1073F9B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0400057D RID: 1405
		[Token(Token = "0x400057D")]
		private static IPAddress[] _LocalAddresses;

		// Token: 0x0400057E RID: 1406
		[Token(Token = "0x400057E")]
		private static object _LocalAddressesLock;

		// Token: 0x0400057F RID: 1407
		[Token(Token = "0x400057F")]
		internal static string _LocalDomainName;
	}
}
