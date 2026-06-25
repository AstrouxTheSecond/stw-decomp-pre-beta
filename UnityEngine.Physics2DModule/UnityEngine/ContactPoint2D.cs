using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x430E0", Offset = "0x424E0")]
	public struct ContactPoint2D
	{
		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xEFD0", Offset = "0xE3D0")]
		private Vector2 m_Point;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001C")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xF000", Offset = "0xE400")]
		private Vector2 m_Normal;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001D")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x431D0", Offset = "0x425D0")]
		private Vector2 m_RelativeVelocity;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001E")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43230", Offset = "0x42630")]
		private float m_Separation;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001F")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x432C0", Offset = "0x426C0")]
		private float m_NormalImpulse;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000020")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43350", Offset = "0x42750")]
		private float m_TangentImpulse;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000021")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10430", Offset = "0xF830")]
		private int m_Collider;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000022")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43460", Offset = "0x42860")]
		private int m_OtherCollider;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000023")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x434F0", Offset = "0x428F0")]
		private int m_Rigidbody;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000024")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x435D0", Offset = "0x429D0")]
		private int m_OtherRigidbody;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000025")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x436E0", Offset = "0x42AE0")]
		private int m_Enabled;
	}
}
