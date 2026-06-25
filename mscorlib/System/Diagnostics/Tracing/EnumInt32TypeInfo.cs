using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000605 RID: 1541
	[Token(Token = "0x2000605")]
	internal sealed class EnumInt32TypeInfo<EnumType> : TraceLoggingTypeInfo<EnumType>
	{
		// Token: 0x06002C0A RID: 11274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C0A")]
		[Address(RVA = "0xEDA200", Offset = "0xED9600", VA = "0x10EDA200", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C0B")]
		[Address(RVA = "0xED8ED0", Offset = "0xED82D0", VA = "0x10ED8ED0", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref EnumType value)
		{
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002C0C")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002C0D")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumInt32TypeInfo()
		{
		}
	}
}
