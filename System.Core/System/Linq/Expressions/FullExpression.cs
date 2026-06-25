using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000092 RID: 146
	[Token(Token = "0x2000092")]
	internal sealed class FullExpression<TDelegate> : ExpressionN<TDelegate>
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000440")]
		[Address(RVA = "0xAF1C60", Offset = "0xAF1060", VA = "0x10AF1C60")]
		public FullExpression(Expression body, string name, bool tailCall, IReadOnlyList<ParameterExpression> parameters)
		{
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A8")]
		internal override string NameCore
		{
			[Token(Token = "0x6000441")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "14")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00002D90 File Offset: 0x00000F90
		[Token(Token = "0x170000A9")]
		internal override bool TailCallCore
		{
			[Token(Token = "0x6000442")]
			[Address(RVA = "0x29FC70", Offset = "0x29F070", VA = "0x1029FC70", Slot = "15")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000167 RID: 359
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000167")]
		[CompilerGenerated]
		private readonly string <NameCore>k__BackingField;

		// Token: 0x04000168 RID: 360
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000168")]
		[CompilerGenerated]
		private readonly bool <TailCallCore>k__BackingField;
	}
}
