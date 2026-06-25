using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000059")]
	public abstract class KeyboardEventBase<T> : EventBase<T>, IKeyboardEvent where T : KeyboardEventBase<T>, new()
	{
		// Token: 0x1700007F RID: 127
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		protected EventModifiers modifiers
		{
			[Token(Token = "0x60001A7")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000080 RID: 128
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		protected char character
		{
			[Token(Token = "0x60001A8")]
			[Address(RVA = "0xF9ED30", Offset = "0xF9E130", VA = "0x10F9ED30")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000081 RID: 129
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		protected KeyCode keyCode
		{
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0xF9B560", Offset = "0xF9A960", VA = "0x10F9B560", Slot = "12")]
		protected override void Init()
		{
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0xF9ECD0", Offset = "0xF9E0D0", VA = "0x10F9ECD0")]
		private void LocalInit()
		{
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0xF9E8C0", Offset = "0xF9DCC0", VA = "0x10F9E8C0")]
		public static T GetPooled(char c, KeyCode keyCode, EventModifiers modifiers)
		{
			return null;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0xF9EAA0", Offset = "0xF9DEA0", VA = "0x10F9EAA0")]
		public static T GetPooled(Event systemEvent)
		{
			return null;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0xF9C200", Offset = "0xF9B600", VA = "0x10F9C200")]
		protected KeyboardEventBase()
		{
		}

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FA")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private EventModifiers <modifiers>k__BackingField;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FB")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private char <character>k__BackingField;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private KeyCode <keyCode>k__BackingField;
	}
}
