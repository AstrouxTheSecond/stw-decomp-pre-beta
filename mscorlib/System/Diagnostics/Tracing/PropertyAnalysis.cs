using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005E3 RID: 1507
	[Token(Token = "0x20005E3")]
	internal sealed class PropertyAnalysis
	{
		// Token: 0x06002BA1 RID: 11169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002BA1")]
		[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
		public PropertyAnalysis(string name, MethodInfo getterInfo, TraceLoggingTypeInfo typeInfo, EventFieldAttribute fieldAttribute)
		{
		}

		// Token: 0x04001895 RID: 6293
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001895")]
		internal readonly string name;

		// Token: 0x04001896 RID: 6294
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001896")]
		internal readonly MethodInfo getterInfo;

		// Token: 0x04001897 RID: 6295
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001897")]
		internal readonly TraceLoggingTypeInfo typeInfo;

		// Token: 0x04001898 RID: 6296
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001898")]
		internal readonly EventFieldAttribute fieldAttribute;
	}
}
