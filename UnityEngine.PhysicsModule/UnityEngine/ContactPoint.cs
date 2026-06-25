using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[UsedByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x10C90", Offset = "0x10090")]
	public struct ContactPoint
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x1700001B")]
		public Vector3 point
		{
			[Token(Token = "0x6000045")]
			[Address(RVA = "0xA2B590", Offset = "0xA2A990", VA = "0x10A2B590")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x1700001C")]
		public Vector3 normal
		{
			[Token(Token = "0x6000046")]
			[Address(RVA = "0x3B9460", Offset = "0x3B8860", VA = "0x103B9460")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000021")]
		internal Vector3 m_Point;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000022")]
		internal Vector3 m_Normal;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000023")]
		internal int m_ThisColliderInstanceID;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000024")]
		internal int m_OtherColliderInstanceID;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000025")]
		internal float m_Separation;
	}
}
