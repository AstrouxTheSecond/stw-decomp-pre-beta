using System;
using Cpp2IlInjected;

namespace System.Security
{
	// Token: 0x0200037C RID: 892
	[Token(Token = "0x200037C")]
	[Serializable]
	internal sealed class SecurityDocument
	{
		// Token: 0x06001E4D RID: 7757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E4D")]
		[Address(RVA = "0xAB8DD0", Offset = "0xAB81D0", VA = "0x10AB8DD0")]
		public SecurityDocument(int numData)
		{
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E4E")]
		[Address(RVA = "0xAB8B40", Offset = "0xAB7F40", VA = "0x10AB8B40")]
		public void GuaranteeSize(int size)
		{
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E4F")]
		[Address(RVA = "0xAB85F0", Offset = "0xAB79F0", VA = "0x10AB85F0")]
		public void AddString(string str, ref int position)
		{
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E50")]
		[Address(RVA = "0xAB8750", Offset = "0xAB7B50", VA = "0x10AB8750")]
		public void AppendString(string str, ref int position)
		{
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x00013488 File Offset: 0x00011688
		[Token(Token = "0x6001E51")]
		[Address(RVA = "0xAB8800", Offset = "0xAB7C00", VA = "0x10AB8800")]
		public static int EncodedStringSize(string str)
		{
			return 0;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E52")]
		[Address(RVA = "0xAB8870", Offset = "0xAB7C70", VA = "0x10AB8870")]
		public string GetString(ref int position, bool bCreate)
		{
			return null;
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E53")]
		[Address(RVA = "0xAB8700", Offset = "0xAB7B00", VA = "0x10AB8700")]
		public void AddToken(byte b, ref int position)
		{
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E54")]
		[Address(RVA = "0xAB8840", Offset = "0xAB7C40", VA = "0x10AB8840")]
		public SecurityElement GetRootElement()
		{
			return null;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E55")]
		[Address(RVA = "0xAB8820", Offset = "0xAB7C20", VA = "0x10AB8820")]
		public SecurityElement GetElement(int position, bool bCreate)
		{
			return null;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E56")]
		[Address(RVA = "0xAB8BC0", Offset = "0xAB7FC0", VA = "0x10AB8BC0")]
		internal SecurityElement InternalGetElement(ref int position, bool bCreate)
		{
			return null;
		}

		// Token: 0x0400110C RID: 4364
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400110C")]
		internal byte[] m_data;
	}
}
