using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Token(Token = "0x2000004")]
	[Attribute(Name = "StaticAccessorAttribute", RVA = "0xCB20", Offset = "0xBF20")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0xCB20", Offset = "0xBF20")]
	public sealed class AudioClip : Object
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x106FE10", Offset = "0x106F210", VA = "0x1106FE10")]
		private AudioClip()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x106FDD0", Offset = "0x106F1D0", VA = "0x1106FDD0")]
		[RequiredByNativeCode]
		private void InvokePCMReaderCallback_Internal(float[] data)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x106FDF0", Offset = "0x106F1F0", VA = "0x1106FDF0")]
		[RequiredByNativeCode]
		private void InvokePCMSetPositionCallback_Internal(int position)
		{
		}

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private AudioClip.PCMReaderCallback m_PCMReaderCallback;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private AudioClip.PCMSetPositionCallback m_PCMSetPositionCallback;

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600000A RID: 10
		[Token(Token = "0x2000005")]
		public delegate void PCMReaderCallback(float[] data);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600000E RID: 14
		[Token(Token = "0x2000006")]
		public delegate void PCMSetPositionCallback(int position);
	}
}
