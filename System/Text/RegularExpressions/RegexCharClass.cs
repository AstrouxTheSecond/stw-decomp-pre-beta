using System;
using System.Collections.Generic;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	internal sealed class RegexCharClass
	{
		// Token: 0x060002FB RID: 763 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x939EE0", Offset = "0x9392E0", VA = "0x10939EE0")]
		static RegexCharClass()
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x93ECF0", Offset = "0x93E0F0", VA = "0x1093ECF0")]
		internal RegexCharClass()
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x93ED60", Offset = "0x93E160", VA = "0x1093ED60")]
		private RegexCharClass(bool negate, List<RegexCharClass.SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction)
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x17000077")]
		internal bool CanMerge
		{
			[Token(Token = "0x60002FE")]
			[Address(RVA = "0x93EDA0", Offset = "0x93E1A0", VA = "0x1093EDA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000078 RID: 120
		// (set) Token: 0x060002FF RID: 767 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000078")]
		internal bool Negate
		{
			[Token(Token = "0x60002FF")]
			[Address(RVA = "0x8E9E60", Offset = "0x8E9260", VA = "0x108E9E60")]
			set
			{
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x938300", Offset = "0x937700", VA = "0x10938300")]
		internal void AddChar(char c)
		{
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x938150", Offset = "0x937550", VA = "0x10938150")]
		internal void AddCharClass(RegexCharClass cc)
		{
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000302")]
		[Address(RVA = "0x9387C0", Offset = "0x937BC0", VA = "0x109387C0")]
		private void AddSet(string set)
		{
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
		internal void AddSubtraction(RegexCharClass sub)
		{
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x938710", Offset = "0x937B10", VA = "0x10938710")]
		internal void AddRange(char first, char last)
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000305")]
		[Address(RVA = "0x937F40", Offset = "0x937340", VA = "0x10937F40")]
		internal void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern)
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x938120", Offset = "0x937520", VA = "0x10938120")]
		private void AddCategory(string category)
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x938620", Offset = "0x937A20", VA = "0x10938620")]
		internal void AddLowercase(CultureInfo culture)
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000308")]
		[Address(RVA = "0x938390", Offset = "0x937790", VA = "0x10938390")]
		private void AddLowercaseRange(char chMin, char chMax, CultureInfo culture)
		{
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x938A40", Offset = "0x937E40", VA = "0x10938A40")]
		internal void AddWord(bool ecma, bool negate)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x938950", Offset = "0x937D50", VA = "0x10938950")]
		internal void AddSpace(bool ecma, bool negate)
		{
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x938320", Offset = "0x937720", VA = "0x10938320")]
		internal void AddDigit(bool ecma, bool negate, string pattern)
		{
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00003240 File Offset: 0x00001440
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x939D00", Offset = "0x939100", VA = "0x10939D00")]
		internal static char SingletonChar(string set)
		{
			return '\0';
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00003258 File Offset: 0x00001458
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x9393C0", Offset = "0x9387C0", VA = "0x109393C0")]
		internal static bool IsMergeable(string charClass)
		{
			return default(bool);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00003270 File Offset: 0x00001470
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x939300", Offset = "0x938700", VA = "0x10939300")]
		internal static bool IsEmpty(string charClass)
		{
			return default(bool);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x9395C0", Offset = "0x9389C0", VA = "0x109395C0")]
		internal static bool IsSingleton(string set)
		{
			return default(bool);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x9394B0", Offset = "0x9388B0", VA = "0x109394B0")]
		internal static bool IsSingletonInverse(string set)
		{
			return default(bool);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x9396D0", Offset = "0x938AD0", VA = "0x109396D0")]
		private static bool IsSubtraction(string charClass)
		{
			return default(bool);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000032D0 File Offset: 0x000014D0
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x939480", Offset = "0x938880", VA = "0x10939480")]
		internal static bool IsNegated(string set)
		{
			return default(bool);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x939260", Offset = "0x938660", VA = "0x10939260")]
		internal static bool IsECMAWordChar(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x939720", Offset = "0x938B20", VA = "0x10939720")]
		internal static bool IsWordChar(char ch)
		{
			return default(bool);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x6000315")]
		[Address(RVA = "0x9391B0", Offset = "0x9385B0", VA = "0x109391B0")]
		internal static bool CharInClass(char ch, string set)
		{
			return default(bool);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x6000316")]
		[Address(RVA = "0x939010", Offset = "0x938410", VA = "0x10939010")]
		internal static bool CharInClassRecursive(char ch, string set, int start)
		{
			return default(bool);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x938F40", Offset = "0x938340", VA = "0x10938F40")]
		private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength)
		{
			return default(bool);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00003360 File Offset: 0x00001560
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x938DD0", Offset = "0x9381D0", VA = "0x10938DD0")]
		private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength)
		{
			return default(bool);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00003378 File Offset: 0x00001578
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x938D30", Offset = "0x938130", VA = "0x10938D30")]
		private static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i)
		{
			return default(bool);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031A")]
		[Address(RVA = "0x9397E0", Offset = "0x938BE0", VA = "0x109397E0")]
		private static string NegateCategory(string category)
		{
			return null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031B")]
		[Address(RVA = "0x939A50", Offset = "0x938E50", VA = "0x10939A50")]
		internal static RegexCharClass Parse(string charClass)
		{
			return null;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031C")]
		[Address(RVA = "0x939890", Offset = "0x938C90", VA = "0x10939890")]
		private static RegexCharClass ParseRecursive(string charClass, int start)
		{
			return null;
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x600031D")]
		[Address(RVA = "0x939AA0", Offset = "0x938EA0", VA = "0x10939AA0")]
		private int RangeCount()
		{
			return 0;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031E")]
		[Address(RVA = "0x939D20", Offset = "0x939120", VA = "0x10939D20")]
		internal string ToStringClass()
		{
			return null;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x939210", Offset = "0x938610", VA = "0x10939210")]
		private RegexCharClass.SingleRange GetRangeAt(int i)
		{
			return null;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x938B30", Offset = "0x937F30", VA = "0x10938B30")]
		private void Canonicalize()
		{
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000321")]
		[Address(RVA = "0x939AE0", Offset = "0x938EE0", VA = "0x10939AE0")]
		private static string SetFromProperty(string capname, bool invert, string pattern)
		{
			return null;
		}

		// Token: 0x0400026F RID: 623
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400026F")]
		private List<RegexCharClass.SingleRange> _rangelist;

		// Token: 0x04000270 RID: 624
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000270")]
		private StringBuilder _categories;

		// Token: 0x04000271 RID: 625
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000271")]
		private bool _canonical;

		// Token: 0x04000272 RID: 626
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000272")]
		private bool _negate;

		// Token: 0x04000273 RID: 627
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000273")]
		private RegexCharClass _subtractor;

		// Token: 0x04000274 RID: 628
		[Token(Token = "0x4000274")]
		private static readonly string InternalRegexIgnoreCase;

		// Token: 0x04000275 RID: 629
		[Token(Token = "0x4000275")]
		private static readonly string Space;

		// Token: 0x04000276 RID: 630
		[Token(Token = "0x4000276")]
		private static readonly string NotSpace;

		// Token: 0x04000277 RID: 631
		[Token(Token = "0x4000277")]
		private static readonly string Word;

		// Token: 0x04000278 RID: 632
		[Token(Token = "0x4000278")]
		private static readonly string NotWord;

		// Token: 0x04000279 RID: 633
		[Token(Token = "0x4000279")]
		internal static readonly string SpaceClass;

		// Token: 0x0400027A RID: 634
		[Token(Token = "0x400027A")]
		internal static readonly string NotSpaceClass;

		// Token: 0x0400027B RID: 635
		[Token(Token = "0x400027B")]
		internal static readonly string WordClass;

		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		internal static readonly string NotWordClass;

		// Token: 0x0400027D RID: 637
		[Token(Token = "0x400027D")]
		internal static readonly string DigitClass;

		// Token: 0x0400027E RID: 638
		[Token(Token = "0x400027E")]
		internal static readonly string NotDigitClass;

		// Token: 0x0400027F RID: 639
		[Token(Token = "0x400027F")]
		private static Dictionary<string, string> _definedCategories;

		// Token: 0x04000280 RID: 640
		[Token(Token = "0x4000280")]
		private static readonly string[,] _propTable;

		// Token: 0x04000281 RID: 641
		[Token(Token = "0x4000281")]
		private static readonly RegexCharClass.LowerCaseMapping[] _lcTable;

		// Token: 0x0200009A RID: 154
		[Token(Token = "0x200009A")]
		private struct LowerCaseMapping
		{
			// Token: 0x06000322 RID: 802 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x936290", Offset = "0x935690", VA = "0x10936290")]
			internal LowerCaseMapping(char chMin, char chMax, int lcOp, int data)
			{
			}

			// Token: 0x04000282 RID: 642
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000282")]
			internal char _chMin;

			// Token: 0x04000283 RID: 643
			[FieldOffset(Offset = "0x2")]
			[Token(Token = "0x4000283")]
			internal char _chMax;

			// Token: 0x04000284 RID: 644
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000284")]
			internal int _lcOp;

			// Token: 0x04000285 RID: 645
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000285")]
			internal int _data;
		}

		// Token: 0x0200009B RID: 155
		[Token(Token = "0x200009B")]
		private sealed class SingleRangeComparer : IComparer<RegexCharClass.SingleRange>
		{
			// Token: 0x06000323 RID: 803 RVA: 0x000033A8 File Offset: 0x000015A8
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x94BC40", Offset = "0x94B040", VA = "0x1094BC40", Slot = "4")]
			public int Compare(RegexCharClass.SingleRange x, RegexCharClass.SingleRange y)
			{
				return 0;
			}

			// Token: 0x06000324 RID: 804 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public SingleRangeComparer()
			{
			}
		}

		// Token: 0x0200009C RID: 156
		[Token(Token = "0x200009C")]
		private sealed class SingleRange
		{
			// Token: 0x06000325 RID: 805 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x94BC70", Offset = "0x94B070", VA = "0x1094BC70")]
			internal SingleRange(char first, char last)
			{
			}

			// Token: 0x04000286 RID: 646
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000286")]
			internal char _first;

			// Token: 0x04000287 RID: 647
			[FieldOffset(Offset = "0xA")]
			[Token(Token = "0x4000287")]
			internal char _last;
		}
	}
}
