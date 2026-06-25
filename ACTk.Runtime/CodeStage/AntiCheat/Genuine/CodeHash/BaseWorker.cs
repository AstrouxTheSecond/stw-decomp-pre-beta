using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000032 RID: 50
	[Token(Token = "0x2000026")]
	internal abstract class BaseWorker
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000028")]
		public HashGeneratorResult Result
		{
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000509C File Offset: 0x0000329C
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000029")]
		public bool IsBusy
		{
			[Token(Token = "0x6000353")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000354")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x6A6670", Offset = "0x6A5A70", VA = "0x106A6670", Slot = "4")]
		public virtual void Execute()
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x90EA50", Offset = "0x90DE50", VA = "0x1090EA50", Slot = "5")]
		protected virtual void Complete(HashGeneratorResult result)
		{
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected BaseWorker()
		{
		}

		// Token: 0x040000DF RID: 223
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000AD")]
		[CompilerGenerated]
		private HashGeneratorResult <Result>k__BackingField;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000AE")]
		[CompilerGenerated]
		private bool <IsBusy>k__BackingField;
	}
}
