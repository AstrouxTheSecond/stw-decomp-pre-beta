using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2BC70", Offset = "0x2B070")]
	public struct AnimatorStateInfo
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x17000001")]
		public int fullPathHash
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x17000002")]
		public float normalizedTime
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x1A63C0", Offset = "0x1A57C0", VA = "0x101A63C0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		private int m_Name;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400000E")]
		private int m_Path;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000F")]
		private int m_FullPath;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000010")]
		private float m_NormalizedTime;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000011")]
		private float m_Length;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000012")]
		private float m_Speed;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000013")]
		private float m_SpeedMultiplier;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000014")]
		private int m_Tag;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000015")]
		private int m_Loop;
	}
}
