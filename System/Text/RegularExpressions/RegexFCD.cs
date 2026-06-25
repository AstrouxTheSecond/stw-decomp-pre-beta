using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	internal sealed class RegexFCD
	{
		// Token: 0x06000328 RID: 808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000328")]
		[Address(RVA = "0x93F6D0", Offset = "0x93EAD0", VA = "0x1093F6D0")]
		internal static RegexPrefix FirstChars(RegexTree t)
		{
			return null;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000329")]
		[Address(RVA = "0x93F8B0", Offset = "0x93ECB0", VA = "0x1093F8B0")]
		internal static RegexPrefix Prefix(RegexTree tree)
		{
			return null;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x600032A")]
		[Address(RVA = "0x93EF40", Offset = "0x93E340", VA = "0x1093EF40")]
		internal static int Anchors(RegexTree tree)
		{
			return 0;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x93EEC0", Offset = "0x93E2C0", VA = "0x1093EEC0")]
		private static int AnchorFromType(int type)
		{
			return 0;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032C")]
		[Address(RVA = "0x93FF20", Offset = "0x93F320", VA = "0x1093FF20")]
		private RegexFCD()
		{
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600032D")]
		[Address(RVA = "0x93FC90", Offset = "0x93F090", VA = "0x1093FC90")]
		private void PushInt(int I)
		{
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x600032E")]
		[Address(RVA = "0x5EE1E0", Offset = "0x5ED5E0", VA = "0x105EE1E0")]
		private bool IntIsEmpty()
		{
			return default(bool);
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00003420 File Offset: 0x00001620
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x93F870", Offset = "0x93EC70", VA = "0x1093F870")]
		private int PopInt()
		{
			return 0;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x93FBD0", Offset = "0x93EFD0", VA = "0x1093FBD0")]
		private void PushFC(RegexFC fc)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00003438 File Offset: 0x00001638
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x93F6C0", Offset = "0x93EAC0", VA = "0x1093F6C0")]
		private bool FCIsEmpty()
		{
			return default(bool);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x93F830", Offset = "0x93EC30", VA = "0x1093F830")]
		private RegexFC PopFC()
		{
			return null;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x93FEF0", Offset = "0x93F2F0", VA = "0x1093FEF0")]
		private RegexFC TopFC()
		{
			return null;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x93FD20", Offset = "0x93F120", VA = "0x1093FD20")]
		private RegexFC RegexFCFromRegexTree(RegexTree tree)
		{
			return null;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x93FEE0", Offset = "0x93F2E0", VA = "0x1093FEE0")]
		private void SkipChild()
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x93F140", Offset = "0x93E540", VA = "0x1093F140")]
		private void CalculateFC(int NodeType, RegexNode node, int CurIndex)
		{
		}

		// Token: 0x04000291 RID: 657
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000291")]
		private int[] _intStack;

		// Token: 0x04000292 RID: 658
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000292")]
		private int _intDepth;

		// Token: 0x04000293 RID: 659
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000293")]
		private RegexFC[] _fcStack;

		// Token: 0x04000294 RID: 660
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000294")]
		private int _fcDepth;

		// Token: 0x04000295 RID: 661
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000295")]
		private bool _skipAllChildren;

		// Token: 0x04000296 RID: 662
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000296")]
		private bool _skipchild;

		// Token: 0x04000297 RID: 663
		[FieldOffset(Offset = "0x1A")]
		[Token(Token = "0x4000297")]
		private bool _failed;
	}
}
