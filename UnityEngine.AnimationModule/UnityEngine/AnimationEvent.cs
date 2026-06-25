using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	[RequiredByNativeCode]
	[Serializable]
	[StructLayout(0)]
	public sealed class AnimationEvent
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x1057CC0", Offset = "0x10570C0", VA = "0x11057CC0")]
		public AnimationEvent()
		{
		}

		// Token: 0x04000035 RID: 53
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000035")]
		internal float m_Time;

		// Token: 0x04000036 RID: 54
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000036")]
		internal string m_FunctionName;

		// Token: 0x04000037 RID: 55
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000037")]
		internal string m_StringParameter;

		// Token: 0x04000038 RID: 56
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000038")]
		internal Object m_ObjectReferenceParameter;

		// Token: 0x04000039 RID: 57
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000039")]
		internal float m_FloatParameter;

		// Token: 0x0400003A RID: 58
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400003A")]
		internal int m_IntParameter;

		// Token: 0x0400003B RID: 59
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400003B")]
		internal int m_MessageOptions;

		// Token: 0x0400003C RID: 60
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400003C")]
		internal AnimationEventSource m_Source;

		// Token: 0x0400003D RID: 61
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400003D")]
		internal AnimationState m_StateSender;

		// Token: 0x0400003E RID: 62
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400003E")]
		internal AnimatorStateInfo m_AnimatorStateInfo;

		// Token: 0x0400003F RID: 63
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400003F")]
		internal AnimatorClipInfo m_AnimatorClipInfo;
	}
}
