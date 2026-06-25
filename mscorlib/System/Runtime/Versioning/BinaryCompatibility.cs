using System;
using Cpp2IlInjected;

namespace System.Runtime.Versioning
{
	// Token: 0x020003EA RID: 1002
	[Token(Token = "0x20003EA")]
	internal static class BinaryCompatibility
	{
		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x000140A0 File Offset: 0x000122A0
		[Token(Token = "0x1700046C")]
		public static bool TargetsAtLeast_Desktop_V4_5_2
		{
			[Token(Token = "0x60020B9")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60020BA")]
		[Address(RVA = "0x349CB0", Offset = "0x3490B0", VA = "0x10349CB0")]
		static BinaryCompatibility()
		{
		}

		// Token: 0x04001282 RID: 4738
		[Token(Token = "0x4001282")]
		public static readonly bool TargetsAtLeast_Desktop_V4_5;

		// Token: 0x04001283 RID: 4739
		[Token(Token = "0x4001283")]
		public static readonly bool TargetsAtLeast_Desktop_V4_5_1;
	}
}
