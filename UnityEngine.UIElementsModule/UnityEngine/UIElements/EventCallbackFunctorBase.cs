using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000047 RID: 71
	[Token(Token = "0x2000047")]
	internal abstract class EventCallbackFunctorBase
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x17000077")]
		public CallbackPhase phase
		{
			[Token(Token = "0x600016B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return (CallbackPhase)0;
			}
		}

		// Token: 0x0600016C RID: 364
		[Token(Token = "0x600016C")]
		[Address(Slot = "4")]
		public abstract void Invoke(EventBase evt);

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E3")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private CallbackPhase <phase>k__BackingField;
	}
}
