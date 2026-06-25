using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000014")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x54A90", Offset = "0x53E90")]
	[Serializable]
	public sealed class GUISettings
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x000026CC File Offset: 0x000008CC
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0xBA71A0", Offset = "0xBA65A0", VA = "0x10BA71A0")]
		private static float Internal_GetCursorFlashSpeed()
		{
			return 0f;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000026E4 File Offset: 0x000008E4
		[Token(Token = "0x1700002C")]
		public bool doubleClickSelectsWord
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000026FC File Offset: 0x000008FC
		[Token(Token = "0x1700002D")]
		public bool tripleClickSelectsLine
		{
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002714 File Offset: 0x00000914
		[Token(Token = "0x1700002E")]
		public Color cursorColor
		{
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000272C File Offset: 0x0000092C
		[Token(Token = "0x1700002F")]
		public float cursorFlashSpeed
		{
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0xBA7240", Offset = "0xBA6640", VA = "0x10BA7240")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00002744 File Offset: 0x00000944
		[Token(Token = "0x17000030")]
		public Color selectionColor
		{
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0x2B0E00", Offset = "0x2B0200", VA = "0x102B0E00")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0xBA71D0", Offset = "0xBA65D0", VA = "0x10BA71D0")]
		public GUISettings()
		{
		}

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006F")]
		[SerializeField]
		private bool m_DoubleClickSelectsWord;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000070")]
		[SerializeField]
		private bool m_TripleClickSelectsLine;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000071")]
		[SerializeField]
		private Color m_CursorColor;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000072")]
		[SerializeField]
		private float m_CursorFlashSpeed;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000073")]
		[SerializeField]
		private Color m_SelectionColor;
	}
}
