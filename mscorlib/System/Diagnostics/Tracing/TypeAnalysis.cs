using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000620 RID: 1568
	[Token(Token = "0x2000620")]
	internal sealed class TypeAnalysis
	{
		// Token: 0x06002D06 RID: 11526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D06")]
		[Address(RVA = "0x3EA810", Offset = "0x3E9C10", VA = "0x103EA810")]
		public TypeAnalysis(Type dataType, EventDataAttribute eventAttrib, List<Type> recursionCheck)
		{
		}

		// Token: 0x04001913 RID: 6419
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001913")]
		internal readonly PropertyAnalysis[] properties;

		// Token: 0x04001914 RID: 6420
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001914")]
		internal readonly string name;

		// Token: 0x04001915 RID: 6421
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001915")]
		internal readonly EventKeywords keywords;

		// Token: 0x04001916 RID: 6422
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001916")]
		internal readonly EventLevel level;

		// Token: 0x04001917 RID: 6423
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001917")]
		internal readonly EventOpcode opcode;

		// Token: 0x04001918 RID: 6424
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001918")]
		internal readonly EventTags tags;
	}
}
