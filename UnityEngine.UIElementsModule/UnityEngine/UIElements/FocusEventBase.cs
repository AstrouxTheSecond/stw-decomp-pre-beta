using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004E RID: 78
	[Token(Token = "0x200004E")]
	public abstract class FocusEventBase<T> : EventBase<T> where T : FocusEventBase<T>, new()
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007C")]
		public Focusable relatedTarget
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40", Slot = "15")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700007D RID: 125
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007D")]
		private FocusChangeDirection direction
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000218A File Offset: 0x0000038A
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007E")]
		private protected FocusController focusController
		{
			[Token(Token = "0x600018C")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			[CompilerGenerated]
			protected get
			{
				return null;
			}
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018E")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018F")]
		[Address(RVA = "0xF9C110", Offset = "0xF9B510", VA = "0x10F9C110")]
		private void LocalInit()
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000190")]
		[Address(RVA = "0xF9BF20", Offset = "0xF9B320", VA = "0x10F9BF20")]
		public static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController)
		{
			return null;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0xF9C200", Offset = "0xF9B600", VA = "0x10F9C200")]
		protected FocusEventBase()
		{
		}

		// Token: 0x040000F0 RID: 240
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F0")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Focusable <relatedTarget>k__BackingField;

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F1")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private FocusChangeDirection <direction>k__BackingField;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F2")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private FocusController <focusController>k__BackingField;
	}
}
