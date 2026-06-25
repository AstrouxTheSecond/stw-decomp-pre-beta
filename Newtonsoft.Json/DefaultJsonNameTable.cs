using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class DefaultJsonNameTable : JsonNameTable
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x2A00D0", Offset = "0x29F4D0", VA = "0x102A00D0")]
		static DefaultJsonNameTable()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x2A0110", Offset = "0x29F510", VA = "0x102A0110")]
		public DefaultJsonNameTable()
		{
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x29FE70", Offset = "0x29F270", VA = "0x1029FE70")]
		public string Add(string key)
		{
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x29FC90", Offset = "0x29F090", VA = "0x1029FC90")]
		private string AddEntry(string str, int hashCode)
		{
			return null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x29FFC0", Offset = "0x29F3C0", VA = "0x1029FFC0")]
		private void Grow()
		{
		}

		// Token: 0x04000013 RID: 19
		[Token(Token = "0x4000013")]
		private static readonly int HashCodeRandomizer;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000014")]
		private int _count;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000015")]
		private DefaultJsonNameTable.Entry[] _entries;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000016")]
		private int _mask;

		// Token: 0x0200000D RID: 13
		[Token(Token = "0x200000D")]
		[Attribute(Name = "NullableAttribute", RVA = "0x106E0", Offset = "0xFAE0")]
		private class Entry
		{
			// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			internal Entry(string value, int hashCode, DefaultJsonNameTable.Entry next)
			{
			}

			// Token: 0x04000017 RID: 23
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000017")]
			internal readonly string Value;

			// Token: 0x04000018 RID: 24
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000018")]
			internal readonly int HashCode;

			// Token: 0x04000019 RID: 25
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000019")]
			internal DefaultJsonNameTable.Entry Next;
		}
	}
}
