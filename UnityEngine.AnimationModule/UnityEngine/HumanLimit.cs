using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	[NativeType]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E650", Offset = "0x2DA50")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2E650", Offset = "0x2DA50")]
	[Attribute(Name = "NativeTypeAttribute", RVA = "0x2E650", Offset = "0x2DA50")]
	public struct HumanLimit
	{
		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		private Vector3 m_Min;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002A")]
		private Vector3 m_Max;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002B")]
		private Vector3 m_Center;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400002C")]
		private float m_AxisLength;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002D")]
		private int m_UseDefaultValues;
	}
}
