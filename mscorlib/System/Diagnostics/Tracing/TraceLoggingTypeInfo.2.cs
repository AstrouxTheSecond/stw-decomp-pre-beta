using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200061F RID: 1567
	[Token(Token = "0x200061F")]
	internal abstract class TraceLoggingTypeInfo<DataType> : TraceLoggingTypeInfo
	{
		// Token: 0x06002CFF RID: 11519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CFF")]
		[Address(RVA = "0xC1B1F0", Offset = "0xC1A5F0", VA = "0x10C1B1F0")]
		protected TraceLoggingTypeInfo()
		{
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D00")]
		[Address(RVA = "0xC1AC90", Offset = "0xC1A090", VA = "0x10C1AC90")]
		protected TraceLoggingTypeInfo(string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags)
		{
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006C9")]
		public static TraceLoggingTypeInfo<DataType> Instance
		{
			[Token(Token = "0x6002D01")]
			[Address(RVA = "0xC1C370", Offset = "0xC1B770", VA = "0x10C1C370")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002D02 RID: 11522
		[Token(Token = "0x6002D02")]
		[Address(Slot = "7")]
		public abstract void WriteData(TraceLoggingDataCollector collector, ref DataType value);

		// Token: 0x06002D03 RID: 11523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D03")]
		[Address(RVA = "0xC1AA00", Offset = "0xC19E00", VA = "0x10C1AA00", Slot = "5")]
		public override void WriteObjectData(TraceLoggingDataCollector collector, object value)
		{
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D04")]
		[Address(RVA = "0xC19450", Offset = "0xC18850", VA = "0x10C19450")]
		internal static TraceLoggingTypeInfo<DataType> GetInstance(List<Type> recursionCheck)
		{
			return null;
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D05")]
		[Address(RVA = "0xC1A5A0", Offset = "0xC199A0", VA = "0x10C1A5A0")]
		private static TraceLoggingTypeInfo<DataType> InitInstance()
		{
			return null;
		}

		// Token: 0x04001912 RID: 6418
		[Token(Token = "0x4001912")]
		private static TraceLoggingTypeInfo<DataType> instance;
	}
}
