using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200007F RID: 127
	[Token(Token = "0x200007F")]
	internal class PropagationPaths
	{
		// Token: 0x0600027A RID: 634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027A")]
		[Address(RVA = "0x374D80", Offset = "0x374180", VA = "0x10374D80")]
		public PropagationPaths()
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x374BB0", Offset = "0x373FB0", VA = "0x10374BB0")]
		internal static PropagationPaths Copy(PropagationPaths paths)
		{
			return null;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x374980", Offset = "0x373D80", VA = "0x10374980")]
		public static PropagationPaths Build(VisualElement elem, PropagationPaths.Type pathTypesRequested)
		{
			return null;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x374C80", Offset = "0x374080", VA = "0x10374C80")]
		public void Release()
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x374D30", Offset = "0x374130", VA = "0x10374D30")]
		static PropagationPaths()
		{
		}

		// Token: 0x0400012E RID: 302
		[Token(Token = "0x400012E")]
		private static readonly ObjectPool<PropagationPaths> s_Pool;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400012F")]
		public readonly List<VisualElement> trickleDownPath;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000130")]
		public readonly List<VisualElement> targetElements;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000131")]
		public readonly List<VisualElement> bubbleUpPath;

		// Token: 0x02000080 RID: 128
		[Token(Token = "0x2000080")]
		[Flags]
		public enum Type
		{
			// Token: 0x04000133 RID: 307
			[Token(Token = "0x4000133")]
			None = 0,
			// Token: 0x04000134 RID: 308
			[Token(Token = "0x4000134")]
			TrickleDown = 1,
			// Token: 0x04000135 RID: 309
			[Token(Token = "0x4000135")]
			BubbleUp = 2
		}
	}
}
