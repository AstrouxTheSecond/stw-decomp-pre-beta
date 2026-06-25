using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x438C0", Offset = "0x42CC0")]
	public struct RaycastHit2D
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x17000003")]
		public Vector2 point
		{
			[Token(Token = "0x600002A")]
			[Address(RVA = "0x106CEB0", Offset = "0x106C2B0", VA = "0x1106CEB0")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x17000004")]
		public Vector2 normal
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0x106CE80", Offset = "0x106C280", VA = "0x1106CE80")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000233C File Offset: 0x0000053C
		[Token(Token = "0x17000005")]
		public float distance
		{
			[Token(Token = "0x600002C")]
			[Address(RVA = "0x8DB570", Offset = "0x8DA970", VA = "0x108DB570")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public Collider2D collider
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0x106CDE0", Offset = "0x106C1E0", VA = "0x1106CDE0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43A50", Offset = "0x42E50")]
		private Vector2 m_Centroid;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000027")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xEFD0", Offset = "0xE3D0")]
		private Vector2 m_Point;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000028")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0xF000", Offset = "0xE400")]
		private Vector2 m_Normal;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000029")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10300", Offset = "0xF700")]
		private float m_Distance;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400002A")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x43DA0", Offset = "0x431A0")]
		private float m_Fraction;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x10430", Offset = "0xF830")]
		private int m_Collider;
	}
}
