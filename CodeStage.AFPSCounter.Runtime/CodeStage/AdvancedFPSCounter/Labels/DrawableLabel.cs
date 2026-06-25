using System;
using System.Text;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace CodeStage.AdvancedFPSCounter.Labels
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	internal class DrawableLabel
	{
		// Token: 0x06000058 RID: 88 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xE994D0", Offset = "0xE988D0", VA = "0x10E994D0")]
		internal DrawableLabel(GameObject container, LabelAnchor anchor, LabelEffect background, LabelEffect shadow, LabelEffect outline, Font font, int fontSize, float lineSpacing, Vector2 pixelOffset)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xE98890", Offset = "0xE97C90", VA = "0x10E98890")]
		internal void CheckAndUpdate()
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xE98D50", Offset = "0xE98150", VA = "0x10E98D50")]
		internal void Clear()
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xE98E70", Offset = "0xE98270", VA = "0x10E98E70")]
		internal void Destroy()
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xE98560", Offset = "0xE97960", VA = "0x10E98560")]
		internal void ChangeFont(Font labelsFont)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xE984D0", Offset = "0xE978D0", VA = "0x10E984D0")]
		internal void ChangeFontSize(int newSize)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005E")]
		[Address(RVA = "0xE98630", Offset = "0xE97A30", VA = "0x10E98630")]
		internal void ChangeOffset(Vector2 newPixelOffset)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600005F")]
		[Address(RVA = "0xE98590", Offset = "0xE97990", VA = "0x10E98590")]
		internal void ChangeLineSpacing(float newValueLineSpacing)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000060")]
		[Address(RVA = "0xE984A0", Offset = "0xE978A0", VA = "0x10E984A0")]
		internal void ChangeBackground(bool enabled)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000061")]
		[Address(RVA = "0xE98440", Offset = "0xE97840", VA = "0x10E98440")]
		internal void ChangeBackgroundColor(Color color)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000062")]
		[Address(RVA = "0xE98470", Offset = "0xE97870", VA = "0x10E98470")]
		public void ChangeBackgroundPadding(int backgroundPadding)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000063")]
		[Address(RVA = "0xE98860", Offset = "0xE97C60", VA = "0x10E98860")]
		internal void ChangeShadow(bool enabled)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000064")]
		[Address(RVA = "0xE987F0", Offset = "0xE97BF0", VA = "0x10E987F0")]
		internal void ChangeShadowColor(Color color)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000065")]
		[Address(RVA = "0xE98820", Offset = "0xE97C20", VA = "0x10E98820")]
		internal void ChangeShadowDistance(Vector2 distance)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000066")]
		[Address(RVA = "0xE987C0", Offset = "0xE97BC0", VA = "0x10E987C0")]
		internal void ChangeOutline(bool enabled)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000067")]
		[Address(RVA = "0xE98750", Offset = "0xE97B50", VA = "0x10E98750")]
		internal void ChangeOutlineColor(Color color)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000068")]
		[Address(RVA = "0xE98780", Offset = "0xE97B80", VA = "0x10E98780")]
		internal void ChangeOutlineDistance(Vector2 distance)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000069")]
		[Address(RVA = "0xE98F10", Offset = "0xE98310", VA = "0x10E98F10")]
		private void UpdateTextPosition()
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006A")]
		[Address(RVA = "0xE98E90", Offset = "0xE98290", VA = "0x10E98E90")]
		private void NormalizeOffset()
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006B")]
		[Address(RVA = "0xE97CA0", Offset = "0xE970A0", VA = "0x10E97CA0")]
		private void ApplyBackground()
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006C")]
		[Address(RVA = "0xE98280", Offset = "0xE97680", VA = "0x10E98280")]
		private void ApplyShadow()
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006D")]
		[Address(RVA = "0xE980C0", Offset = "0xE974C0", VA = "0x10E980C0")]
		private void ApplyOutline()
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600006E")]
		[Address(RVA = "0xE98000", Offset = "0xE97400", VA = "0x10E98000")]
		private void ApplyFont()
		{
		}

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003C")]
		internal GameObject container;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003D")]
		internal LabelAnchor anchor;

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003E")]
		internal StringBuilder newText;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400003F")]
		internal bool dirty;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000040")]
		private GameObject labelGameObject;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000041")]
		private RectTransform labelTransform;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000042")]
		private ContentSizeFitter labelFitter;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000043")]
		private HorizontalLayoutGroup labelGroup;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000044")]
		private GameObject uiTextGameObject;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000045")]
		private Text uiText;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000046")]
		private Font font;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000047")]
		private int fontSize;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000048")]
		private float lineSpacing;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000049")]
		private Vector2 pixelOffset;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400004A")]
		private readonly LabelEffect background;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400004B")]
		private Image backgroundImage;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400004C")]
		private readonly LabelEffect shadow;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400004D")]
		private Shadow shadowComponent;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400004E")]
		private readonly LabelEffect outline;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400004F")]
		private Outline outlineComponent;
	}
}
