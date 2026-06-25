using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	internal sealed class RegexWriter
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000422")]
		[Address(RVA = "0xD44820", Offset = "0xD43C20", VA = "0x10D44820")]
		internal static RegexCode Write(RegexTree t)
		{
			return null;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000423")]
		[Address(RVA = "0xD448F0", Offset = "0xD43CF0", VA = "0x10D448F0")]
		private RegexWriter()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000424")]
		[Address(RVA = "0xD442F0", Offset = "0xD436F0", VA = "0x10D442F0")]
		internal void PushInt(int I)
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00003AE0 File Offset: 0x00001CE0
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x5EE1E0", Offset = "0x5ED5E0", VA = "0x105EE1E0")]
		internal bool EmptyStack()
		{
			return default(bool);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00003AF8 File Offset: 0x00001CF8
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x93F870", Offset = "0x93EC70", VA = "0x1093F870")]
		internal int PopInt()
		{
			return 0;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00003B10 File Offset: 0x00001D10
		[Token(Token = "0x6000427")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
		internal int CurPos()
		{
			return 0;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000428")]
		[Address(RVA = "0xD442B0", Offset = "0xD436B0", VA = "0x10D442B0")]
		internal void PatchJump(int Offset, int jumpDest)
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000429")]
		[Address(RVA = "0xD44170", Offset = "0xD43570", VA = "0x10D44170")]
		internal void Emit(int op)
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600042A")]
		[Address(RVA = "0xD44030", Offset = "0xD43430", VA = "0x10D44030")]
		internal void Emit(int op, int opd1)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600042B")]
		[Address(RVA = "0xD440C0", Offset = "0xD434C0", VA = "0x10D440C0")]
		internal void Emit(int op, int opd1, int opd2)
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00003B28 File Offset: 0x00001D28
		[Token(Token = "0x600042C")]
		[Address(RVA = "0xD44750", Offset = "0xD43B50", VA = "0x10D44750")]
		internal int StringCode(string str)
		{
			return 0;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042D")]
		[Address(RVA = "0xD441D0", Offset = "0xD435D0", VA = "0x10D441D0")]
		internal ArgumentException MakeException(string message)
		{
			return null;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00003B40 File Offset: 0x00001D40
		[Token(Token = "0x600042E")]
		[Address(RVA = "0xD44220", Offset = "0xD43620", VA = "0x10D44220")]
		internal int MapCapnum(int capnum)
		{
			return 0;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042F")]
		[Address(RVA = "0xD44380", Offset = "0xD43780", VA = "0x10D44380")]
		internal RegexCode RegexCodeFromRegexTree(RegexTree tree)
		{
			return null;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000430")]
		[Address(RVA = "0xD437A0", Offset = "0xD42BA0", VA = "0x10D437A0")]
		internal void EmitFragment(int nodetype, RegexNode node, int CurIndex)
		{
		}

		// Token: 0x04000310 RID: 784
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000310")]
		internal int[] _intStack;

		// Token: 0x04000311 RID: 785
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000311")]
		internal int _depth;

		// Token: 0x04000312 RID: 786
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000312")]
		internal int[] _emitted;

		// Token: 0x04000313 RID: 787
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000313")]
		internal int _curpos;

		// Token: 0x04000314 RID: 788
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000314")]
		internal Dictionary<string, int> _stringhash;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000315")]
		internal List<string> _stringtable;

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000316")]
		internal bool _counting;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000317")]
		internal int _count;

		// Token: 0x04000318 RID: 792
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000318")]
		internal int _trackcount;

		// Token: 0x04000319 RID: 793
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000319")]
		internal Hashtable _caps;
	}
}
