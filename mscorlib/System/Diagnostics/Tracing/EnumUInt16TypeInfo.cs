using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000604 RID: 1540
	[Token(Token = "0x2000604")]
	internal sealed class EnumUInt16TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C06 RID: 11270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C06")]
		[Address(RVA = "0xEDDD30", Offset = "0xEDD130", VA = "0x10EDDD30", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C07")]
		[Address(RVA = "0xEDD510", Offset = "0xEDC910", VA = "0x10EDD510", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C08")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C09")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumUInt16TypeInfo()
		{
		}
	}
}
