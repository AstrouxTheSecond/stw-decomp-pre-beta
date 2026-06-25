using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000193 RID: 403
	[Token(Token = "0x2000193")]
	internal class TermInfoReader
	{
		// Token: 0x06000F77 RID: 3959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F77")]
		[Address(RVA = "0xA498C0", Offset = "0xA48CC0", VA = "0x10A498C0")]
		public TermInfoReader(string term, string filename)
		{
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F78")]
		[Address(RVA = "0xA49830", Offset = "0xA48C30", VA = "0x10A49830")]
		public TermInfoReader(string term, byte[] buffer)
		{
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F79")]
		[Address(RVA = "0xA49500", Offset = "0xA48900", VA = "0x10A49500")]
		private void ReadHeader(byte[] buffer, ref int position)
		{
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F7A")]
		[Address(RVA = "0xA497B0", Offset = "0xA48BB0", VA = "0x10A497B0")]
		private void ReadNames(byte[] buffer, ref int position)
		{
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x0000C8E8 File Offset: 0x0000AAE8
		[Token(Token = "0x6000F7B")]
		[Address(RVA = "0xA494A0", Offset = "0xA488A0", VA = "0x10A494A0")]
		public int Get(TermInfoNumbers number)
		{
			return 0;
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F7C")]
		[Address(RVA = "0xA49410", Offset = "0xA48810", VA = "0x10A49410")]
		public string Get(TermInfoStrings tstr)
		{
			return null;
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F7D")]
		[Address(RVA = "0xA492A0", Offset = "0xA486A0", VA = "0x10A492A0")]
		public byte[] GetStringBytes(TermInfoStrings tstr)
		{
			return null;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0000C900 File Offset: 0x0000AB00
		[Token(Token = "0x6000F7E")]
		[Address(RVA = "0xA491C0", Offset = "0xA485C0", VA = "0x10A491C0")]
		private short GetInt16(byte[] buffer, int offset)
		{
			return 0;
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F7F")]
		[Address(RVA = "0xA493A0", Offset = "0xA487A0", VA = "0x10A493A0")]
		private string GetString(byte[] buffer, int offset)
		{
			return null;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F80")]
		[Address(RVA = "0xA49220", Offset = "0xA48620", VA = "0x10A49220")]
		private byte[] GetStringBytes(byte[] buffer, int offset)
		{
			return null;
		}

		// Token: 0x040006B5 RID: 1717
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006B5")]
		private short boolSize;

		// Token: 0x040006B6 RID: 1718
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40006B6")]
		private short numSize;

		// Token: 0x040006B7 RID: 1719
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40006B7")]
		private short strOffsets;

		// Token: 0x040006B8 RID: 1720
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006B8")]
		private byte[] buffer;

		// Token: 0x040006B9 RID: 1721
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006B9")]
		private int booleansOffset;
	}
}
