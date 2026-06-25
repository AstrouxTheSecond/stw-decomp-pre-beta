using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	public static class MouseCaptureController
	{
		// Token: 0x06000050 RID: 80 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x36F610", Offset = "0x36EA10", VA = "0x1036F610")]
		public static bool HasMouseCapture(this IEventHandler handler)
		{
			return default(bool);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x36F3A0", Offset = "0x36E7A0", VA = "0x1036F3A0")]
		public static void CaptureMouse(this IEventHandler handler)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x36F740", Offset = "0x36EB40", VA = "0x1036F740")]
		public static void ReleaseMouse(this IEventHandler handler)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x36F8C0", Offset = "0x36ECC0", VA = "0x1036F8C0")]
		static MouseCaptureController()
		{
		}

		// Token: 0x0400003C RID: 60
		[Token(Token = "0x400003C")]
		private static bool m_IsMouseCapturedWarningEmitted;

		// Token: 0x0400003D RID: 61
		[Token(Token = "0x400003D")]
		private static bool m_ReleaseMouseWarningEmitted;
	}
}
