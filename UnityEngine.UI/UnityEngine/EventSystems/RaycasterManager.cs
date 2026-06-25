using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x200006E")]
	internal static class RaycasterManager
	{
		// Token: 0x06000695 RID: 1685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x49E1A0", Offset = "0x49D5A0", VA = "0x1049E1A0")]
		public static void AddRaycaster(BaseRaycaster baseRaycaster)
		{
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0x49E250", Offset = "0x49D650", VA = "0x1049E250")]
		public static List<BaseRaycaster> GetRaycasters()
		{
			return null;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x49E2A0", Offset = "0x49D6A0", VA = "0x1049E2A0")]
		public static void RemoveRaycasters(BaseRaycaster baseRaycaster)
		{
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x49E350", Offset = "0x49D750", VA = "0x1049E350")]
		static RaycasterManager()
		{
		}

		// Token: 0x04000310 RID: 784
		[Token(Token = "0x400021B")]
		private static readonly List<BaseRaycaster> s_Raycasters;
	}
}
