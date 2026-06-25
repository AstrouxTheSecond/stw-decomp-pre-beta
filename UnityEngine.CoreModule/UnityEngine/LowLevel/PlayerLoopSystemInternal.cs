using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.LowLevel
{
	// Token: 0x02000141 RID: 321
	[Token(Token = "0x2000141")]
	[NativeType]
	[RequiredByNativeCode]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x25AC0", Offset = "0x24EC0")]
	internal struct PlayerLoopSystemInternal
	{
		// Token: 0x0400047D RID: 1149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400047D")]
		public Type type;

		// Token: 0x0400047E RID: 1150
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400047E")]
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x0400047F RID: 1151
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400047F")]
		public IntPtr updateFunction;

		// Token: 0x04000480 RID: 1152
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000480")]
		public IntPtr loopConditionFunction;

		// Token: 0x04000481 RID: 1153
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000481")]
		public int numSubSystems;
	}
}
