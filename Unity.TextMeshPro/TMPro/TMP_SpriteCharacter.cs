using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000040")]
	[Serializable]
	public class TMP_SpriteCharacter : TMP_TextElement
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B5")]
		public string name
		{
			[Token(Token = "0x60002D9")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002DA")]
			[Address(RVA = "0x1A9280", Offset = "0x1A8680", VA = "0x101A9280")]
			set
			{
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x170000B6")]
		public int hashCode
		{
			[Token(Token = "0x60002DB")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x1A9250", Offset = "0x1A8650", VA = "0x101A9250")]
		public TMP_SpriteCharacter()
		{
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x1A9200", Offset = "0x1A8600", VA = "0x101A9200")]
		public TMP_SpriteCharacter(uint unicode, TMP_SpriteGlyph glyph)
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x1A9170", Offset = "0x1A8570", VA = "0x101A9170")]
		public TMP_SpriteCharacter(uint unicode, TMP_SpriteAsset spriteAsset, TMP_SpriteGlyph glyph)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x1A91C0", Offset = "0x1A85C0", VA = "0x101A91C0")]
		internal TMP_SpriteCharacter(uint unicode, uint glyphIndex)
		{
		}

		// Token: 0x04000338 RID: 824
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002B7")]
		[SerializeField]
		private string m_Name;

		// Token: 0x04000339 RID: 825
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002B8")]
		[SerializeField]
		private int m_HashCode;
	}
}
