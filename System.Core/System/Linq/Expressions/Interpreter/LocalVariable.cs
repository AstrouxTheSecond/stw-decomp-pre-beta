using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001AE RID: 430
	[Token(Token = "0x20001AE")]
	internal sealed class LocalVariable
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00004E48 File Offset: 0x00003048
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001EF")]
		public bool IsBoxed
		{
			[Token(Token = "0x600093A")]
			[Address(RVA = "0x6A0100", Offset = "0x69F500", VA = "0x106A0100")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600093B")]
			[Address(RVA = "0xA10B50", Offset = "0xA0FF50", VA = "0x10A10B50")]
			set
			{
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00004E60 File Offset: 0x00003060
		[Token(Token = "0x170001F0")]
		public bool InClosure
		{
			[Token(Token = "0x600093C")]
			[Address(RVA = "0xA10B40", Offset = "0xA0FF40", VA = "0x10A10B40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093D")]
		[Address(RVA = "0xA10B10", Offset = "0xA0FF10", VA = "0x10A10B10")]
		internal LocalVariable(int index, bool closure)
		{
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093E")]
		[Address(RVA = "0xA10A60", Offset = "0xA0FE60", VA = "0x10A10A60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400034D RID: 845
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400034D")]
		public readonly int Index;

		// Token: 0x0400034E RID: 846
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400034E")]
		private int _flags;
	}
}
