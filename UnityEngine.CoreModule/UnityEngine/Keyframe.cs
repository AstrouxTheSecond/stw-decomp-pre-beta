using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200002A")]
	[RequiredByNativeCode]
	public struct Keyframe
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xA945D0", Offset = "0xA939D0", VA = "0x10A945D0")]
		public Keyframe(float time, float value, float inTangent, float outTangent)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000021C0 File Offset: 0x000003C0
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public float time
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x1A6600", Offset = "0x1A5A00", VA = "0x101A6600")]
			set
			{
			}
		}

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005B")]
		private float m_Time;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400005C")]
		private float m_Value;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005D")]
		private float m_InTangent;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400005E")]
		private float m_OutTangent;

		// Token: 0x0400005F RID: 95
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005F")]
		private int m_WeightedMode;

		// Token: 0x04000060 RID: 96
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000060")]
		private float m_InWeight;

		// Token: 0x04000061 RID: 97
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000061")]
		private float m_OutWeight;
	}
}
