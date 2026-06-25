using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005DF RID: 1503
	[Token(Token = "0x20005DF")]
	internal abstract class PropertyAccessor<ContainerType>
	{
		// Token: 0x06002B93 RID: 11155
		[Token(Token = "0x6002B93")]
		[Address(Slot = "4")]
		public abstract void Write(TraceLoggingDataCollector collector, ref ContainerType value);

		// Token: 0x06002B94 RID: 11156
		[Token(Token = "0x6002B94")]
		[Address(Slot = "5")]
		public abstract object GetData(ContainerType value);

		// Token: 0x06002B95 RID: 11157 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B95")]
		[Address(RVA = "0xC15FD0", Offset = "0xC153D0", VA = "0x10C15FD0")]
		public static PropertyAccessor<ContainerType> Create(PropertyAnalysis property)
		{
			return null;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B96")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected PropertyAccessor()
		{
		}
	}
}
