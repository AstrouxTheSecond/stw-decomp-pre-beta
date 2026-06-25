using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002E6 RID: 742
	[Token(Token = "0x20002E6")]
	[Serializable]
	internal class CodePageDataItem
	{
		// Token: 0x06001A9A RID: 6810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001A9A")]
		[Address(RVA = "0x3D6820", Offset = "0x3D5C20", VA = "0x103D6820")]
		internal CodePageDataItem(int dataIndex)
		{
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001A9B")]
		[Address(RVA = "0x3D6710", Offset = "0x3D5B10", VA = "0x103D6710")]
		internal static string CreateString(string pStrings, uint index)
		{
			return null;
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000387")]
		public string WebName
		{
			[Token(Token = "0x6001A9C")]
			[Address(RVA = "0x3D68E0", Offset = "0x3D5CE0", VA = "0x103D68E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001A9D")]
		[Address(RVA = "0x3D67B0", Offset = "0x3D5BB0", VA = "0x103D67B0")]
		static CodePageDataItem()
		{
		}

		// Token: 0x04000ECD RID: 3789
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ECD")]
		internal int m_dataIndex;

		// Token: 0x04000ECE RID: 3790
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000ECE")]
		internal int m_uiFamilyCodePage;

		// Token: 0x04000ECF RID: 3791
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000ECF")]
		internal string m_webName;

		// Token: 0x04000ED0 RID: 3792
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000ED0")]
		internal string m_headerName;

		// Token: 0x04000ED1 RID: 3793
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000ED1")]
		internal string m_bodyName;

		// Token: 0x04000ED2 RID: 3794
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000ED2")]
		internal uint m_flags;

		// Token: 0x04000ED3 RID: 3795
		[Token(Token = "0x4000ED3")]
		private static readonly char[] sep;
	}
}
