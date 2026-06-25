using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005DD RID: 1501
	[Token(Token = "0x20005DD")]
	internal sealed class InvokeTypeInfo<ContainerType> : TraceLoggingTypeInfo<ContainerType>
	{
		// Token: 0x06002B88 RID: 11144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B88")]
		[Address(RVA = "0xC12550", Offset = "0xC11950", VA = "0x10C12550")]
		public InvokeTypeInfo(TypeAnalysis typeAnalysis)
		{
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B89")]
		[Address(RVA = "0xC121A0", Offset = "0xC115A0", VA = "0x10C121A0", Slot = "4")]
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B8A")]
		[Address(RVA = "0xC12130", Offset = "0xC11530", VA = "0x10C12130", Slot = "7")]
		public override void WriteData(TraceLoggingDataCollector collector, ref ContainerType value)
		{
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B8B")]
		[Address(RVA = "0xEE1BA0", Offset = "0xEE0FA0", VA = "0x10EE1BA0", Slot = "6")]
		public override object GetData(object value)
		{
			return null;
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B8C")]
		[Address(RVA = "0xC12240", Offset = "0xC11640", VA = "0x10C12240", Slot = "5")]
		public override void WriteObjectData(TraceLoggingDataCollector collector, object valueObj)
		{
		}

		// Token: 0x0400188A RID: 6282
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400188A")]
		private readonly PropertyAnalysis[] properties;

		// Token: 0x0400188B RID: 6283
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400188B")]
		private readonly PropertyAccessor<ContainerType>[] accessors;
	}
}
