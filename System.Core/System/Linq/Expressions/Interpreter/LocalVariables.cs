using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001B0 RID: 432
	[Token(Token = "0x20001B0")]
	internal sealed class LocalVariables
	{
		// Token: 0x06000944 RID: 2372 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Token(Token = "0x6000944")]
		[Address(RVA = "0xA10D30", Offset = "0xA10130", VA = "0x10A10D30")]
		public LocalDefinition DefineLocal(ParameterExpression variable, int start)
		{
			return default(LocalDefinition);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000945")]
		[Address(RVA = "0xA10F70", Offset = "0xA10370", VA = "0x10A10F70")]
		public void UndefineLocal(LocalDefinition definition, int end)
		{
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000946")]
		[Address(RVA = "0xA10C20", Offset = "0xA10020", VA = "0x10A10C20")]
		internal void Box(ParameterExpression variable, InstructionList instructions)
		{
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00004ED8 File Offset: 0x000030D8
		[Token(Token = "0x170001F3")]
		public int LocalCount
		{
			[Token(Token = "0x6000947")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00004EF0 File Offset: 0x000030F0
		[Token(Token = "0x6000948")]
		[Address(RVA = "0xA10ED0", Offset = "0xA102D0", VA = "0x10A10ED0")]
		public bool TryGetLocalOrClosure(ParameterExpression var, out LocalVariable local)
		{
			return default(bool);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F4")]
		internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
		{
			[Token(Token = "0x6000949")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600094A")]
		[Address(RVA = "0xA10B70", Offset = "0xA0FF70", VA = "0x10A10B70")]
		internal LocalVariable AddClosureVariable(ParameterExpression variable)
		{
			return null;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600094B")]
		[Address(RVA = "0xA11010", Offset = "0xA10410", VA = "0x10A11010")]
		public LocalVariables()
		{
		}

		// Token: 0x04000351 RID: 849
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000351")]
		private readonly HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope> _variables;

		// Token: 0x04000352 RID: 850
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000352")]
		private Dictionary<ParameterExpression, LocalVariable> _closureVariables;

		// Token: 0x04000353 RID: 851
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000353")]
		private int _localCount;

		// Token: 0x04000354 RID: 852
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000354")]
		private int _maxLocalCount;

		// Token: 0x020001B1 RID: 433
		[Token(Token = "0x20001B1")]
		private sealed class VariableScope
		{
			// Token: 0x0600094C RID: 2380 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600094C")]
			[Address(RVA = "0xA1F490", Offset = "0xA1E890", VA = "0x10A1F490")]
			public VariableScope(LocalVariable variable, int start, LocalVariables.VariableScope parent)
			{
			}

			// Token: 0x04000355 RID: 853
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000355")]
			public readonly int Start;

			// Token: 0x04000356 RID: 854
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000356")]
			public int Stop;

			// Token: 0x04000357 RID: 855
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000357")]
			public readonly LocalVariable Variable;

			// Token: 0x04000358 RID: 856
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000358")]
			public readonly LocalVariables.VariableScope Parent;

			// Token: 0x04000359 RID: 857
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000359")]
			public List<LocalVariables.VariableScope> ChildScopes;
		}
	}
}
