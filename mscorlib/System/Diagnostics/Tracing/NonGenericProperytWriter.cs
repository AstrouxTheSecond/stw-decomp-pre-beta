using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E0 RID: 1504
	[Token(Token = "0x20005E0")]
	internal class NonGenericProperytWriter<ContainerType> : PropertyAccessor<ContainerType>
	{
		// Token: 0x06002B97 RID: 11159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B97")]
		[Address(RVA = "0xC12E70", Offset = "0xC12270", VA = "0x10C12E70")]
		public NonGenericProperytWriter(PropertyAnalysis property)
		{
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B98")]
		[Address(RVA = "0xC12AE0", Offset = "0xC11EE0", VA = "0x10C12AE0", Slot = "4")]
		public override void Write(TraceLoggingDataCollector collector, ref ContainerType container)
		{
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B99")]
		[Address(RVA = "0xC12960", Offset = "0xC11D60", VA = "0x10C12960", Slot = "5")]
		public override object GetData(ContainerType container)
		{
			return null;
		}

		// Token: 0x04001891 RID: 6289
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001891")]
		private readonly TraceLoggingTypeInfo typeInfo;

		// Token: 0x04001892 RID: 6290
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001892")]
		private readonly MethodInfo getterInfo;
	}
}
