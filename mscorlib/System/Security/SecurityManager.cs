using System;
using Cpp2IlInjected;

namespace System.Security
{
	/// <summary>Provides the main access point for classes interacting with the security system. This class cannot be inherited.</summary>
	// Token: 0x02000382 RID: 898
	[Token(Token = "0x2000382")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class SecurityManager
	{
		// Token: 0x06001E7F RID: 7807 RVA: 0x00013518 File Offset: 0x00011718
		[Token(Token = "0x6001E7F")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
		internal static bool CheckElevatedPermissions()
		{
			return default(bool);
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E80")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal static void EnsureElevatedPermissions()
		{
		}
	}
}
