using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AdvancedFPSCounter
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public static class AFPSInputProxy
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x600004A")]
		[Address(RVA = "0xE8AD00", Offset = "0xE8A100", VA = "0x10E8AD00")]
		public static bool GetHotKeyDown(KeyCode key)
		{
			return default(bool);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x600004B")]
		[Address(RVA = "0xE8ACB0", Offset = "0xE8A0B0", VA = "0x10E8ACB0")]
		public static bool GetControlKey()
		{
			return default(bool);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x600004C")]
		[Address(RVA = "0xE8AC80", Offset = "0xE8A080", VA = "0x10E8AC80")]
		public static bool GetAltKey()
		{
			return default(bool);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x600004D")]
		[Address(RVA = "0xE8AD20", Offset = "0xE8A120", VA = "0x10E8AD20")]
		public static bool GetShiftKey()
		{
			return default(bool);
		}
	}
}
