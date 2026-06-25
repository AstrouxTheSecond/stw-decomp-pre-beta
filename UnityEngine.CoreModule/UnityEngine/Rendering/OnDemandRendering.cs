using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001E9 RID: 489
	[Token(Token = "0x20001E9")]
	[RequiredByNativeCode]
	public class OnDemandRendering
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000064F8 File Offset: 0x000046F8
		[Token(Token = "0x170001A2")]
		public static int renderFrameInterval
		{
			[Token(Token = "0x600084A")]
			[Address(RVA = "0xA25A10", Offset = "0xA24E10", VA = "0x10A25A10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084B")]
		[Address(RVA = "0xA25950", Offset = "0xA24D50", VA = "0x10A25950")]
		[RequiredByNativeCode]
		internal static void GetRenderFrameInterval(out int frameInterval)
		{
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600084C")]
		[Address(RVA = "0xA259E0", Offset = "0xA24DE0", VA = "0x10A259E0")]
		static OnDemandRendering()
		{
		}

		// Token: 0x04000592 RID: 1426
		[Token(Token = "0x4000592")]
		private static int m_RenderFrameInterval;
	}
}
