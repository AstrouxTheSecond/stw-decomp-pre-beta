using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200015E RID: 350
	[Token(Token = "0x200015E")]
	internal class AxisElement
	{
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003F5")]
		internal DoubleLinkAxis CurNode
		{
			[Token(Token = "0x6000EE0")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE1")]
		[Address(RVA = "0x3BB550", Offset = "0x3BA950", VA = "0x103BB550")]
		internal AxisElement(DoubleLinkAxis node, int depth)
		{
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE2")]
		[Address(RVA = "0x3BB530", Offset = "0x3BA930", VA = "0x103BB530")]
		internal void SetDepth(int depth)
		{
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE3")]
		[Address(RVA = "0x3BB470", Offset = "0x3BA870", VA = "0x103BB470")]
		internal void MoveToParent(int depth, ForwardAxis parent)
		{
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000071D0 File Offset: 0x000053D0
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x3BB340", Offset = "0x3BA740", VA = "0x103BB340")]
		internal bool MoveToChild(string name, string URN, int depth, ForwardAxis parent)
		{
			return default(bool);
		}

		// Token: 0x040007A5 RID: 1957
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007A5")]
		internal DoubleLinkAxis curNode;

		// Token: 0x040007A6 RID: 1958
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007A6")]
		internal int rootDepth;

		// Token: 0x040007A7 RID: 1959
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007A7")]
		internal int curDepth;

		// Token: 0x040007A8 RID: 1960
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007A8")]
		internal bool isMatch;
	}
}
