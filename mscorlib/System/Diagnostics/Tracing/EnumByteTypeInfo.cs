using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000601 RID: 1537
	[Token(Token = "0x2000601")]
	internal sealed class EnumByteTypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002BFA RID: 11258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BFA")]
		[Address(RVA = "0xC59330", Offset = "0xC58730", VA = "0x10C59330", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BFB")]
		[Address(RVA = "0xC58900", Offset = "0xC57D00", VA = "0x10C58900", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002BFC")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BFD")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumByteTypeInfo()
		{
		}
	}
}
