using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x20000AA")]
	internal sealed class RegexNode
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0x943DF0", Offset = "0x9431F0", VA = "0x10943DF0")]
		internal RegexNode(int type, RegexOptions options)
		{
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0x943E50", Offset = "0x943250", VA = "0x10943E50")]
		internal RegexNode(int type, RegexOptions options, char ch)
		{
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x943E20", Offset = "0x943220", VA = "0x10943E20")]
		internal RegexNode(int type, RegexOptions options, string str)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A4")]
		[Address(RVA = "0x943E80", Offset = "0x943280", VA = "0x10943E80")]
		internal RegexNode(int type, RegexOptions options, int m)
		{
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A5")]
		[Address(RVA = "0x943DC0", Offset = "0x9431C0", VA = "0x10943DC0")]
		internal RegexNode(int type, RegexOptions options, int m, int n)
		{
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x60003A6")]
		[Address(RVA = "0x943DB0", Offset = "0x9431B0", VA = "0x10943DB0")]
		internal bool UseOptionR()
		{
			return default(bool);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A7")]
		[Address(RVA = "0x943CB0", Offset = "0x9430B0", VA = "0x10943CB0")]
		internal RegexNode ReverseLeft()
		{
			return null;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003A8")]
		[Address(RVA = "0x943020", Offset = "0x942420", VA = "0x10943020")]
		internal void MakeRep(int type, int min, int max)
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003A9")]
		[Address(RVA = "0x943BD0", Offset = "0x942FD0", VA = "0x10943BD0")]
		internal RegexNode Reduce()
		{
			return null;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AA")]
		[Address(RVA = "0x943D10", Offset = "0x943110", VA = "0x10943D10")]
		internal RegexNode StripEnation(int emptyType)
		{
			return null;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x9436D0", Offset = "0x942AD0", VA = "0x109436D0")]
		internal RegexNode ReduceGroup()
		{
			return null;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AC")]
		[Address(RVA = "0x943740", Offset = "0x942B40", VA = "0x10943740")]
		internal RegexNode ReduceRep()
		{
			return null;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x9438F0", Offset = "0x942CF0", VA = "0x109438F0")]
		internal RegexNode ReduceSet()
		{
			return null;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AE")]
		[Address(RVA = "0x943040", Offset = "0x942440", VA = "0x10943040")]
		internal RegexNode ReduceAlternation()
		{
			return null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003AF")]
		[Address(RVA = "0x9433E0", Offset = "0x9427E0", VA = "0x109433E0")]
		internal RegexNode ReduceConcatenation()
		{
			return null;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x942F30", Offset = "0x942330", VA = "0x10942F30")]
		internal RegexNode MakeQuantifier(bool lazy, int min, int max)
		{
			return null;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x942D60", Offset = "0x942160", VA = "0x10942D60")]
		internal void AddChild(RegexNode newChild)
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x942EE0", Offset = "0x9422E0", VA = "0x10942EE0")]
		internal RegexNode Child(int i)
		{
			return null;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x942EA0", Offset = "0x9422A0", VA = "0x10942EA0")]
		internal int ChildCount()
		{
			return 0;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x60003B4")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal int Type()
		{
			return 0;
		}

		// Token: 0x040002CD RID: 717
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002CD")]
		internal int _type;

		// Token: 0x040002CE RID: 718
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002CE")]
		internal List<RegexNode> _children;

		// Token: 0x040002CF RID: 719
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002CF")]
		internal string _str;

		// Token: 0x040002D0 RID: 720
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002D0")]
		internal char _ch;

		// Token: 0x040002D1 RID: 721
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002D1")]
		internal int _m;

		// Token: 0x040002D2 RID: 722
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002D2")]
		internal int _n;

		// Token: 0x040002D3 RID: 723
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002D3")]
		internal RegexOptions _options;

		// Token: 0x040002D4 RID: 724
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002D4")]
		internal RegexNode _next;
	}
}
