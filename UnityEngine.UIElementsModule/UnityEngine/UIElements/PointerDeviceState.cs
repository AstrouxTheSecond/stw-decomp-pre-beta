using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	internal static class PointerDeviceState
	{
		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x372BC0", Offset = "0x371FC0", VA = "0x10372BC0")]
		public static void SavePointerPosition(int pointerId, Vector2 position, IPanel panel)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x3729C0", Offset = "0x371DC0", VA = "0x103729C0")]
		public static void PressButton(int pointerId, int buttonId)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x372B00", Offset = "0x371F00", VA = "0x10372B00")]
		public static void ReleaseButton(int pointerId, int buttonId)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x372A80", Offset = "0x371E80", VA = "0x10372A80")]
		public static void ReleaseAllButtons(int pointerId)
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x372840", Offset = "0x371C40", VA = "0x10372840")]
		public static Vector2 GetPointerPosition(int pointerId)
		{
			return default(Vector2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x3728D0", Offset = "0x371CD0", VA = "0x103728D0")]
		public static int GetPressedButtons(int pointerId)
		{
			return 0;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x372940", Offset = "0x371D40", VA = "0x10372940")]
		internal static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId)
		{
			return default(bool);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x372C90", Offset = "0x372090", VA = "0x10372C90")]
		static PointerDeviceState()
		{
		}

		// Token: 0x0400010C RID: 268
		[Token(Token = "0x400010C")]
		private static Vector2[] m_Positions;

		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		private static IPanel[] m_Panels;

		// Token: 0x0400010E RID: 270
		[Token(Token = "0x400010E")]
		private static int[] m_PressedButtons;
	}
}
