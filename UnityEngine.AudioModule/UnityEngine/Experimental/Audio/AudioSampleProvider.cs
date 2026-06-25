using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Audio
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[NativeType]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xD890", Offset = "0xCC90")]
	public class AudioSampleProvider
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1070190", Offset = "0x106F590", VA = "0x11070190")]
		[RequiredByNativeCode]
		private void InvokeSampleFramesAvailable(int sampleFrameCount)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x10701B0", Offset = "0x106F5B0", VA = "0x110701B0")]
		[RequiredByNativeCode]
		private void InvokeSampleFramesOverflow(int droppedSampleFrameCount)
		{
		}

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000007")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private AudioSampleProvider.SampleFramesHandler sampleFramesAvailable;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000008")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private AudioSampleProvider.SampleFramesHandler sampleFramesOverflow;

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000023 RID: 35
		[Token(Token = "0x200000E")]
		public delegate void SampleFramesHandler(AudioSampleProvider provider, uint sampleFrameCount);
	}
}
