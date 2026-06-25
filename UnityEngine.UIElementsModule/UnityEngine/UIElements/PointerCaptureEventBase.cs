using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000030 RID: 48
	[Token(Token = "0x2000030")]
	public abstract class PointerCaptureEventBase<T> : EventBase<T> where T : PointerCaptureEventBase<T>, new()
	{
		// Token: 0x17000059 RID: 89
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		private IEventHandler relatedTarget
		{
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700005A RID: 90
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005A")]
		private int pointerId
		{
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0xFA0EC0", Offset = "0xFA02C0", VA = "0x10FA0EC0")]
		private void LocalInit()
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0xFA0D20", Offset = "0xFA0120", VA = "0x10FA0D20")]
		public static T GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId)
		{
			return null;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0xFA0F50", Offset = "0xFA0350", VA = "0x10FA0F50")]
		protected PointerCaptureEventBase()
		{
		}

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B7")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private IEventHandler <relatedTarget>k__BackingField;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B8")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <pointerId>k__BackingField;
	}
}
