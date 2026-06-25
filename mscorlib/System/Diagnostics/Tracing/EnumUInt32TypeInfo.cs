using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000606 RID: 1542
	[Token(Token = "0x2000606")]
	internal sealed class EnumUInt32TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C0E RID: 11278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C0E")]
		[Address(RVA = "0xEDF4D0", Offset = "0xEDE8D0", VA = "0x10EDF4D0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C0F")]
		[Address(RVA = "0xEDEB10", Offset = "0xEDDF10", VA = "0x10EDEB10", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C10")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C11")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumUInt32TypeInfo()
		{
		}
	}
}
