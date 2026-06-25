using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E1 RID: 1505
	[Token(Token = "0x20005E1")]
	internal class ClassPropertyWriter<ContainerType, ValueType> : PropertyAccessor<ContainerType>
	{
		// Token: 0x06002B9A RID: 11162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B9A")]
		[Address(RVA = "0xC53380", Offset = "0xC52780", VA = "0x10C53380")]
		public ClassPropertyWriter(PropertyAnalysis property)
		{
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B9B")]
		[Address(RVA = "0xC52CA0", Offset = "0xC520A0", VA = "0x10C52CA0", Slot = "4")]
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B9C")]
		[Address(RVA = "0xC526F0", Offset = "0xC51AF0", VA = "0x10C526F0", Slot = "5")]
		public override object GetData(ContainerType container)
		{
			return null;
		}

		// Token: 0x04001893 RID: 6291
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001893")]
		private readonly TraceLoggingTypeInfo<ValueType> valueTypeInfo;

		// Token: 0x04001894 RID: 6292
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001894")]
		private readonly ClassPropertyWriter<ContainerType, ValueType>.Getter getter;

		// Token: 0x020005E2 RID: 1506
		// (Invoke) Token: 0x06002B9E RID: 11166
		[Token(Token = "0x20005E2")]
		private delegate ValueType Getter(ContainerType container);
	}
}
