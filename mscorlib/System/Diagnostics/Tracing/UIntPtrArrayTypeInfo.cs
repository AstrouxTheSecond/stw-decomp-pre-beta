using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005FD RID: 1533
	[Token(Token = "0x20005FD")]
	internal sealed class UIntPtrArrayTypeInfo : TraceLoggingTypeInfo<UIntPtr[]>
	{
		// Token: 0x06002BEE RID: 11246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BEE")]
		[Address(RVA = "0x3EB600", Offset = "0x3EAA00", VA = "0x103EB600", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BEF")]
		[Address(RVA = "0x3EB560", Offset = "0x3EA960", VA = "0x103EB560", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr[] value)
		{
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BF0")]
		[Address(RVA = "0x3EB680", Offset = "0x3EAA80", VA = "0x103EB680")]
		public UIntPtrArrayTypeInfo()
		{
		}
	}
}
