using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200006B RID: 107
	[Token(Token = "0x2000042")]
	[Serializable]
	public class TMP_Style
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000B7")]
		public static TMP_Style NormalStyle
		{
			[Token(Token = "0x60002E3")]
			[Address(RVA = "0x1A9A90", Offset = "0x1A8E90", VA = "0x101A9A90")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public string name
		{
			[Token(Token = "0x60002E4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002E5")]
			[Address(RVA = "0x1A9B40", Offset = "0x1A8F40", VA = "0x101A9B40")]
			set
			{
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B9")]
		public int hashCode
		{
			[Token(Token = "0x60002E6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002E7")]
			[Address(RVA = "0x1A9B20", Offset = "0x1A8F20", VA = "0x101A9B20")]
			set
			{
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000BA")]
		public string styleOpeningDefinition
		{
			[Token(Token = "0x60002E8")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000BB")]
		public string styleClosingDefinition
		{
			[Token(Token = "0x60002E9")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000BC")]
		public int[] styleOpeningTagArray
		{
			[Token(Token = "0x60002EA")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000BD")]
		public int[] styleClosingTagArray
		{
			[Token(Token = "0x60002EB")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x1A9A10", Offset = "0x1A8E10", VA = "0x101A9A10")]
		internal TMP_Style(string styleName, string styleOpeningDefinition, string styleClosingDefinition)
		{
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x1A9850", Offset = "0x1A8C50", VA = "0x101A9850")]
		public void RefreshStyle()
		{
		}

		// Token: 0x0400033B RID: 827
		[Token(Token = "0x40002BA")]
		internal static TMP_Style k_NormalStyle;

		// Token: 0x0400033C RID: 828
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002BB")]
		[SerializeField]
		private string m_Name;

		// Token: 0x0400033D RID: 829
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002BC")]
		[SerializeField]
		private int m_HashCode;

		// Token: 0x0400033E RID: 830
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002BD")]
		[SerializeField]
		private string m_OpeningDefinition;

		// Token: 0x0400033F RID: 831
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002BE")]
		[SerializeField]
		private string m_ClosingDefinition;

		// Token: 0x04000340 RID: 832
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002BF")]
		[SerializeField]
		private int[] m_OpeningTagArray;

		// Token: 0x04000341 RID: 833
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002C0")]
		[SerializeField]
		private int[] m_ClosingTagArray;

		// Token: 0x04000342 RID: 834
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C1")]
		[SerializeField]
		internal uint[] m_OpeningTagUnicodeArray;

		// Token: 0x04000343 RID: 835
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002C2")]
		[SerializeField]
		internal uint[] m_ClosingTagUnicodeArray;
	}
}
