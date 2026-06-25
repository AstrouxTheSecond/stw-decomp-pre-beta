using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x2000010")]
	public static class FontUpdateTracker
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x7FBF70", Offset = "0x7FB370", VA = "0x107FBF70")]
		public static void TrackText(Text t)
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x7FBE10", Offset = "0x7FB210", VA = "0x107FBE10")]
		private static void RebuildForFont(Font f)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x7FC140", Offset = "0x7FB540", VA = "0x107FC140")]
		public static void UntrackText(Text t)
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x7FC2E0", Offset = "0x7FB6E0", VA = "0x107FC2E0")]
		static FontUpdateTracker()
		{
		}

		// Token: 0x04000066 RID: 102
		[Token(Token = "0x400004C")]
		private static Dictionary<Font, HashSet<Text>> m_Tracked;
	}
}
