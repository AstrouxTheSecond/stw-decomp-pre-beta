using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200041B RID: 1051
	[Token(Token = "0x200041B")]
	internal sealed class SerializationHeaderRecord
	{
		// Token: 0x060021D1 RID: 8657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D1")]
		[Address(RVA = "0x35A480", Offset = "0x359880", VA = "0x1035A480")]
		internal SerializationHeaderRecord()
		{
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D2")]
		[Address(RVA = "0x35A440", Offset = "0x359840", VA = "0x1035A440")]
		internal SerializationHeaderRecord(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion)
		{
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D3")]
		[Address(RVA = "0x35A370", Offset = "0x359770", VA = "0x1035A370", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x000146B8 File Offset: 0x000128B8
		[Token(Token = "0x60021D4")]
		[Address(RVA = "0x35A170", Offset = "0x359570", VA = "0x1035A170")]
		private static int GetInt32(byte[] buffer, int index)
		{
			return 0;
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D5")]
		[Address(RVA = "0x35A210", Offset = "0x359610", VA = "0x1035A210", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021D6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x040012FE RID: 4862
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012FE")]
		internal int binaryFormatterMajorVersion;

		// Token: 0x040012FF RID: 4863
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012FF")]
		internal int binaryFormatterMinorVersion;

		// Token: 0x04001300 RID: 4864
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001300")]
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001301 RID: 4865
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001301")]
		internal int topId;

		// Token: 0x04001302 RID: 4866
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001302")]
		internal int headerId;

		// Token: 0x04001303 RID: 4867
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001303")]
		internal int majorVersion;

		// Token: 0x04001304 RID: 4868
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001304")]
		internal int minorVersion;
	}
}
