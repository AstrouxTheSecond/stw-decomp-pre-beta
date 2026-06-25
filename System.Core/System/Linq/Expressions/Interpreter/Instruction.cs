using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000157 RID: 343
	[Token(Token = "0x2000157")]
	internal abstract class Instruction
	{
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x170001AB")]
		public virtual int ConsumedStack
		{
			[Token(Token = "0x6000740")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00004458 File Offset: 0x00002658
		[Token(Token = "0x170001AC")]
		public virtual int ProducedStack
		{
			[Token(Token = "0x6000741")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00004470 File Offset: 0x00002670
		[Token(Token = "0x170001AD")]
		public virtual int ConsumedContinuations
		{
			[Token(Token = "0x6000742")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x170001AE")]
		public virtual int ProducedContinuations
		{
			[Token(Token = "0x6000743")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000744 RID: 1860
		[Token(Token = "0x6000744")]
		[Address(Slot = "8")]
		public abstract int Run(InterpretedFrame frame);

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000745 RID: 1861
		[Token(Token = "0x170001AF")]
		public abstract string InstructionName { [Token(Token = "0x6000745")] [Address(Slot = "9")] get; }

		// Token: 0x06000746 RID: 1862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000746")]
		[Address(RVA = "0x6D5220", Offset = "0x6D4620", VA = "0x106D5220", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000747")]
		[Address(RVA = "0x6D5210", Offset = "0x6D4610", VA = "0x106D5210")]
		protected static void NullCheck(object o)
		{
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000748")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected Instruction()
		{
		}
	}
}
