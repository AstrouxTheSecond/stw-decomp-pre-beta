using System;
using Cpp2IlInjected;

namespace UnityEngine.LowLevel
{
	// Token: 0x02000142 RID: 322
	[Token(Token = "0x2000142")]
	[Attribute(Name = "MovedFromAttribute", RVA = "0x25BA0", Offset = "0x24FA0")]
	public struct PlayerLoopSystem
	{
		// Token: 0x04000482 RID: 1154
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000482")]
		public Type type;

		// Token: 0x04000483 RID: 1155
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000483")]
		public PlayerLoopSystem[] subSystemList;

		// Token: 0x04000484 RID: 1156
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000484")]
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x04000485 RID: 1157
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000485")]
		public IntPtr updateFunction;

		// Token: 0x04000486 RID: 1158
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000486")]
		public IntPtr loopConditionFunction;

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x06000801 RID: 2049
		[Token(Token = "0x2000143")]
		public delegate void UpdateFunction();
	}
}
