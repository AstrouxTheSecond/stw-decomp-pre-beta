using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001AF RID: 431
	[Token(Token = "0x20001AF")]
	internal struct LocalDefinition
	{
		// Token: 0x0600093F RID: 2367 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		internal LocalDefinition(int localIndex, ParameterExpression parameter)
		{
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00004E78 File Offset: 0x00003078
		[Token(Token = "0x170001F1")]
		public int Index
		{
			[Token(Token = "0x6000940")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F2")]
		public ParameterExpression Parameter
		{
			[Token(Token = "0x6000941")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00004E90 File Offset: 0x00003090
		[Token(Token = "0x6000942")]
		[Address(RVA = "0xA109B0", Offset = "0xA0FDB0", VA = "0x10A109B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00004EA8 File Offset: 0x000030A8
		[Token(Token = "0x6000943")]
		[Address(RVA = "0xA10A20", Offset = "0xA0FE20", VA = "0x10A10A20", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0400034F RID: 847
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400034F")]
		[CompilerGenerated]
		private readonly int <Index>k__BackingField;

		// Token: 0x04000350 RID: 848
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000350")]
		[CompilerGenerated]
		private readonly ParameterExpression <Parameter>k__BackingField;
	}
}
