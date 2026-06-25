using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x2BC70", Offset = "0x2B070")]
	public struct AnimatorTransitionInfo
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x17000003")]
		public int fullPathHash
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000016")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2BD50", Offset = "0x2B150")]
		private int m_FullPath;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000017")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2BE60", Offset = "0x2B260")]
		private int m_UserName;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000018")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2BF30", Offset = "0x2B330")]
		private int m_Name;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000019")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C010", Offset = "0x2B410")]
		private bool m_HasFixedDuration;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001A")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C040", Offset = "0x2B440")]
		private float m_Duration;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400001B")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C150", Offset = "0x2B550")]
		private float m_NormalizedTime;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001C")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C200", Offset = "0x2B600")]
		private bool m_AnyState;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001D")]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x2C2B0", Offset = "0x2B6B0")]
		private int m_TransitionType;
	}
}
