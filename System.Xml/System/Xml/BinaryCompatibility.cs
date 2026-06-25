using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000033 RID: 51
	[Token(Token = "0x2000033")]
	internal static class BinaryCompatibility
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x1700005E")]
		internal static bool TargetsAtLeast_Desktop_V4_5_2
		{
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x649DC0", Offset = "0x6491C0", VA = "0x10649DC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x649BA0", Offset = "0x648FA0", VA = "0x10649BA0")]
		private static bool RunningOnCheck(string propertyName)
		{
			return default(bool);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x649D80", Offset = "0x649180", VA = "0x10649D80")]
		static BinaryCompatibility()
		{
		}

		// Token: 0x04000187 RID: 391
		[Token(Token = "0x4000187")]
		private static bool _targetsAtLeast_Desktop_V4_5_2;
	}
}
