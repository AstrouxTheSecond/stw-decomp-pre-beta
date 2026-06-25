using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x2000043")]
	[ExcludeFromPreset]
	[Serializable]
	public class TMP_StyleSheet : ScriptableObject
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x170000BE")]
		internal List<TMP_Style> styles
		{
			[Token(Token = "0x60002EE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x1A97E0", Offset = "0x1A8BE0", VA = "0x101A97E0")]
		private void Reset()
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x1A94B0", Offset = "0x1A88B0", VA = "0x101A94B0")]
		public TMP_Style GetStyle(int hashCode)
		{
			return null;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1A9410", Offset = "0x1A8810", VA = "0x101A9410")]
		public TMP_Style GetStyle(string name)
		{
			return null;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x1A97E0", Offset = "0x1A8BE0", VA = "0x101A97E0")]
		public void RefreshStyles()
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1A9530", Offset = "0x1A8930", VA = "0x101A9530")]
		private void LoadStyleDictionaryInternal()
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1A97F0", Offset = "0x1A8BF0", VA = "0x101A97F0")]
		public TMP_StyleSheet()
		{
		}

		// Token: 0x04000344 RID: 836
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002C3")]
		[SerializeField]
		private List<TMP_Style> m_StyleList;

		// Token: 0x04000345 RID: 837
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C4")]
		private Dictionary<int, TMP_Style> m_StyleLookupDictionary;
	}
}
