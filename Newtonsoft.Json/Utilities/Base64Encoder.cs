using System;
using System.IO;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003A RID: 58
	[Token(Token = "0x200003A")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal class Base64Encoder
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x4377D0", Offset = "0x436BD0", VA = "0x104377D0")]
		public Base64Encoder(TextWriter writer)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x4376E0", Offset = "0x436AE0", VA = "0x104376E0")]
		private void ValidateEncode(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x4371F0", Offset = "0x4365F0", VA = "0x104371F0")]
		public void Encode(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x437620", Offset = "0x436A20", VA = "0x10437620")]
		private void StoreLeftOverBytes(byte[] buffer, int index, ref int count)
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002400 File Offset: 0x00000600
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x437590", Offset = "0x436990", VA = "0x10437590")]
		private bool FulfillFromLeftover(byte[] buffer, int index, ref int count)
		{
			return default(bool);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x4374F0", Offset = "0x4368F0", VA = "0x104374F0")]
		public void Flush()
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x437790", Offset = "0x436B90", VA = "0x10437790")]
		private void WriteChars(char[] chars, int index, int count)
		{
		}

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000117")]
		private readonly char[] _charsLine;

		// Token: 0x04000118 RID: 280
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000118")]
		private readonly TextWriter _writer;

		// Token: 0x04000119 RID: 281
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000119")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private byte[] _leftOverBytes;

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400011A")]
		private int _leftOverBytesCount;
	}
}
