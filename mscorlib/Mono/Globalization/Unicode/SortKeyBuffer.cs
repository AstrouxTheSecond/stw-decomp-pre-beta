using System;
using System.Globalization;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	internal class SortKeyBuffer
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x69D3D0", Offset = "0x69C7D0", VA = "0x1069D3D0")]
		public SortKeyBuffer(int lcid)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x8AC520", Offset = "0x8AB920", VA = "0x108AC520")]
		public void Reset()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x8AC3D0", Offset = "0x8AB7D0", VA = "0x108AC3D0")]
		internal void Initialize(CompareOptions options, int lcid, string s, bool frenchSort)
		{
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x8ABAB0", Offset = "0x8AAEB0", VA = "0x108ABAB0")]
		internal void AppendCJKExtension(byte lv1msb, byte lv1lsb)
		{
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x8ABB30", Offset = "0x8AAF30", VA = "0x108ABB30")]
		internal void AppendKana(byte category, byte lv1, byte lv2, byte lv3, bool isSmallKana, byte markType, bool isKatakana, bool isHalfWidth)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x8ABC60", Offset = "0x8AB060", VA = "0x108ABC60")]
		internal void AppendNormal(byte category, byte lv1, byte lv2, byte lv3)
		{
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x8ABBD0", Offset = "0x8AAFD0", VA = "0x108ABBD0")]
		private void AppendLevel5(byte category, byte lv1)
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x8ABA10", Offset = "0x8AAE10", VA = "0x108ABA10")]
		private void AppendBufferPrimitive(byte value, ref byte[] buf, ref int bidx)
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x8ABE60", Offset = "0x8AB260", VA = "0x108ABE60")]
		public SortKey GetResultAndReset()
		{
			return null;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002850 File Offset: 0x00000A50
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x8ABE10", Offset = "0x8AB210", VA = "0x108ABE10")]
		private int GetOptimizedLength(byte[] data, int len, byte defaultValue)
		{
			return 0;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x8ABEC0", Offset = "0x8AB2C0", VA = "0x108ABEC0")]
		public SortKey GetResult()
		{
			return null;
		}

		// Token: 0x040000A4 RID: 164
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000A4")]
		private byte[] l1b;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000A5")]
		private byte[] l2b;

		// Token: 0x040000A6 RID: 166
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000A6")]
		private byte[] l3b;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000A7")]
		private byte[] l4sb;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000A8")]
		private byte[] l4tb;

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000A9")]
		private byte[] l4kb;

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000AA")]
		private byte[] l4wb;

		// Token: 0x040000AB RID: 171
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000AB")]
		private byte[] l5b;

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000AC")]
		private string source;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000AD")]
		private int l1;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000AE")]
		private int l2;

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000AF")]
		private int l3;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000B0")]
		private int l4s;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000B1")]
		private int l4t;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000B2")]
		private int l4k;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000B3")]
		private int l4w;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000B4")]
		private int l5;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000B5")]
		private int lcid;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000B6")]
		private CompareOptions options;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000B7")]
		private bool processLevel2;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x40000B8")]
		private bool frenchSort;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x56")]
		[Token(Token = "0x40000B9")]
		private bool frenchSorted;
	}
}
