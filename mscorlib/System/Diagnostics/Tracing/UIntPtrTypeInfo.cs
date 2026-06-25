using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005EF RID: 1519
	[Token(Token = "0x20005EF")]
	internal sealed class UIntPtrTypeInfo : TraceLoggingTypeInfo<UIntPtr>
	{
		// Token: 0x06002BC4 RID: 11204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC4")]
		[Address(RVA = "0x3EB740", Offset = "0x3EAB40", VA = "0x103EB740", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC5")]
		[Address(RVA = "0x3EB6C0", Offset = "0x3EAAC0", VA = "0x103EB6C0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr value)
		{
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BC6")]
		[Address(RVA = "0x3EB7C0", Offset = "0x3EABC0", VA = "0x103EB7C0")]
		public UIntPtrTypeInfo()
		{
		}
	}
}
