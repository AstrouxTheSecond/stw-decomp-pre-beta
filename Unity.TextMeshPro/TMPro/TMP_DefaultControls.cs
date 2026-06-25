using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x2000017")]
	public static class TMP_DefaultControls
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x2B7460", Offset = "0x2B6860", VA = "0x102B7460")]
		private static GameObject CreateUIElementRoot(string name, Vector2 size)
		{
			return null;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x2B74D0", Offset = "0x2B68D0", VA = "0x102B74D0")]
		private static GameObject CreateUIObject(string name, GameObject parent)
		{
			return null;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x2B7610", Offset = "0x2B6A10", VA = "0x102B7610")]
		private static void SetDefaultTextValues(TMP_Text lbl)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x2B7560", Offset = "0x2B6960", VA = "0x102B7560")]
		private static void SetDefaultColorTransitionValues(Selectable slider)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x2B7760", Offset = "0x2B6B60", VA = "0x102B7760")]
		private static void SetParentAndAlign(GameObject child, GameObject parent)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x2B76A0", Offset = "0x2B6AA0", VA = "0x102B76A0")]
		private static void SetLayerRecursively(GameObject go, int layer)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x2B7130", Offset = "0x2B6530", VA = "0x102B7130")]
		public static GameObject CreateScrollbar(TMP_DefaultControls.Resources resources)
		{
			return null;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x2B5830", Offset = "0x2B4C30", VA = "0x102B5830")]
		public static GameObject CreateButton(TMP_DefaultControls.Resources resources)
		{
			return null;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x2B73C0", Offset = "0x2B67C0", VA = "0x102B73C0")]
		public static GameObject CreateText(TMP_DefaultControls.Resources resources)
		{
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x2B6B20", Offset = "0x2B5F20", VA = "0x102B6B20")]
		public static GameObject CreateInputField(TMP_DefaultControls.Resources resources)
		{
			return null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x2B5A90", Offset = "0x2B4E90", VA = "0x102B5A90")]
		public static GameObject CreateDropdown(TMP_DefaultControls.Resources resources)
		{
			return null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x2B7830", Offset = "0x2B6C30", VA = "0x102B7830")]
		static TMP_DefaultControls()
		{
		}

		// Token: 0x04000080 RID: 128
		[Token(Token = "0x400006C")]
		private const float kWidth = 160f;

		// Token: 0x04000081 RID: 129
		[Token(Token = "0x400006D")]
		private const float kThickHeight = 30f;

		// Token: 0x04000082 RID: 130
		[Token(Token = "0x400006E")]
		private const float kThinHeight = 20f;

		// Token: 0x04000083 RID: 131
		[Token(Token = "0x400006F")]
		private static Vector2 s_TextElementSize;

		// Token: 0x04000084 RID: 132
		[Token(Token = "0x4000070")]
		private static Vector2 s_ThickElementSize;

		// Token: 0x04000085 RID: 133
		[Token(Token = "0x4000071")]
		private static Vector2 s_ThinElementSize;

		// Token: 0x04000086 RID: 134
		[Token(Token = "0x4000072")]
		private static Color s_DefaultSelectableColor;

		// Token: 0x04000087 RID: 135
		[Token(Token = "0x4000073")]
		private static Color s_TextColor;

		// Token: 0x0200001D RID: 29
		[Token(Token = "0x200007B")]
		public struct Resources
		{
			// Token: 0x04000088 RID: 136
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000583")]
			public Sprite standard;

			// Token: 0x04000089 RID: 137
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000584")]
			public Sprite background;

			// Token: 0x0400008A RID: 138
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000585")]
			public Sprite inputField;

			// Token: 0x0400008B RID: 139
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000586")]
			public Sprite knob;

			// Token: 0x0400008C RID: 140
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000587")]
			public Sprite checkmark;

			// Token: 0x0400008D RID: 141
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000588")]
			public Sprite dropdown;

			// Token: 0x0400008E RID: 142
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000589")]
			public Sprite mask;
		}
	}
}
