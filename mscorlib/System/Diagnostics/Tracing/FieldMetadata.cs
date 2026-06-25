using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005DC RID: 1500
	[Token(Token = "0x20005DC")]
	internal class FieldMetadata
	{
		// Token: 0x06002B84 RID: 11140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B84")]
		[Address(RVA = "0x3E0920", Offset = "0x3DFD20", VA = "0x103E0920")]
		public FieldMetadata(string name, TraceLoggingDataType type, EventFieldTags tags, bool variableCount)
		{
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B85")]
		[Address(RVA = "0x3E06F0", Offset = "0x3DFAF0", VA = "0x103E06F0")]
		private FieldMetadata(string name, TraceLoggingDataType dataType, EventFieldTags tags, byte countFlags, ushort fixedCount = 0, [Optional] byte[] custom)
		{
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B86")]
		[Address(RVA = "0x3E0680", Offset = "0x3DFA80", VA = "0x103E0680")]
		public void IncrementStructFieldCount()
		{
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B87")]
		[Address(RVA = "0x3E04F0", Offset = "0x3DF8F0", VA = "0x103E04F0")]
		public void Encode(ref int pos, byte[] metadata)
		{
		}

		// Token: 0x04001883 RID: 6275
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001883")]
		private readonly string name;

		// Token: 0x04001884 RID: 6276
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001884")]
		private readonly int nameSize;

		// Token: 0x04001885 RID: 6277
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001885")]
		private readonly EventFieldTags tags;

		// Token: 0x04001886 RID: 6278
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001886")]
		private readonly byte[] custom;

		// Token: 0x04001887 RID: 6279
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001887")]
		private readonly ushort fixedCount;

		// Token: 0x04001888 RID: 6280
		[Cpp2IlInjected.FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4001888")]
		private byte inType;

		// Token: 0x04001889 RID: 6281
		[Cpp2IlInjected.FieldOffset(Offset = "0x1B")]
		[Token(Token = "0x4001889")]
		private byte outType;
	}
}
