using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200018D RID: 397
	[Token(Token = "0x200018D")]
	internal class TermInfoDriver : IConsoleDriver
	{
		// Token: 0x06000F3D RID: 3901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F3D")]
		[Address(RVA = "0xA48720", Offset = "0xA47B20", VA = "0x10A48720")]
		private static string TryTermInfoDir(string dir, string term)
		{
			return null;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F3E")]
		[Address(RVA = "0xA48450", Offset = "0xA47850", VA = "0x10A48450")]
		private static string SearchTerminfo(string term)
		{
			return null;
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F3F")]
		[Address(RVA = "0xA48980", Offset = "0xA47D80", VA = "0x10A48980")]
		private void WriteConsole(string str)
		{
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F40")]
		[Address(RVA = "0xA48D60", Offset = "0xA48160", VA = "0x10A48D60")]
		public TermInfoDriver(string term)
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x0000C750 File Offset: 0x0000A950
		[Token(Token = "0x1700016B")]
		public bool Initialized
		{
			[Token(Token = "0x6000F41")]
			[Address(RVA = "0x2FF840", Offset = "0x2FEC40", VA = "0x102FF840", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F42")]
		[Address(RVA = "0xA47370", Offset = "0xA46770", VA = "0x10A47370", Slot = "6")]
		public void Init()
		{
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F43")]
		[Address(RVA = "0xA47060", Offset = "0xA46460", VA = "0x10A47060")]
		private void IncrementX()
		{
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F44")]
		[Address(RVA = "0xA489B0", Offset = "0xA47DB0", VA = "0x10A489B0")]
		public void WriteSpecialKey(ConsoleKeyInfo key)
		{
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F45")]
		[Address(RVA = "0xA48B60", Offset = "0xA47F60", VA = "0x10A48B60")]
		public void WriteSpecialKey(char c)
		{
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0000C768 File Offset: 0x0000A968
		[Token(Token = "0x6000F46")]
		[Address(RVA = "0xA47B20", Offset = "0xA46F20", VA = "0x10A47B20")]
		public bool IsSpecialKey(ConsoleKeyInfo key)
		{
			return default(bool);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0000C780 File Offset: 0x0000A980
		[Token(Token = "0x6000F47")]
		[Address(RVA = "0xA47AD0", Offset = "0xA46ED0", VA = "0x10A47AD0")]
		public bool IsSpecialKey(char c)
		{
			return default(bool);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F48")]
		[Address(RVA = "0xA46A40", Offset = "0xA45E40", VA = "0x10A46A40")]
		private void GetCursorPosition()
		{
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F49")]
		[Address(RVA = "0xA440E0", Offset = "0xA434E0", VA = "0x10A440E0")]
		private void CheckWindowDimensions()
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0000C798 File Offset: 0x0000A998
		[Token(Token = "0x1700016C")]
		public int WindowHeight
		{
			[Token(Token = "0x6000F4A")]
			[Address(RVA = "0xA49160", Offset = "0xA48560", VA = "0x10A49160", Slot = "7")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		[Token(Token = "0x1700016D")]
		public int WindowWidth
		{
			[Token(Token = "0x6000F4B")]
			[Address(RVA = "0xA49190", Offset = "0xA48590", VA = "0x10A49190", Slot = "8")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4C")]
		[Address(RVA = "0xA44010", Offset = "0xA43410", VA = "0x10A44010")]
		private void AddToBuffer(int b)
		{
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F4D")]
		[Address(RVA = "0xA440C0", Offset = "0xA434C0", VA = "0x10A440C0")]
		private void AdjustBuffer()
		{
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
		[Token(Token = "0x6000F4E")]
		[Address(RVA = "0xA442A0", Offset = "0xA436A0", VA = "0x10A442A0")]
		private ConsoleKeyInfo CreateKeyInfoFromInt(int n, bool alt)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F4F")]
		[Address(RVA = "0xA46D20", Offset = "0xA46120", VA = "0x10A46D20")]
		private object GetKeyFromBuffer(bool cooked)
		{
			return null;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		[Token(Token = "0x6000F50")]
		[Address(RVA = "0xA47C80", Offset = "0xA47080", VA = "0x10A47C80")]
		private ConsoleKeyInfo ReadKeyInternal(out bool fresh)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
		[Token(Token = "0x6000F51")]
		[Address(RVA = "0xA47AA0", Offset = "0xA46EA0", VA = "0x10A47AA0")]
		private bool InputPending()
		{
			return default(bool);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F52")]
		[Address(RVA = "0xA47BA0", Offset = "0xA46FA0", VA = "0x10A47BA0")]
		private void QueueEcho(char c)
		{
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F53")]
		[Address(RVA = "0xA468E0", Offset = "0xA45CE0", VA = "0x10A468E0")]
		private void Echo(ConsoleKeyInfo key)
		{
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F54")]
		[Address(RVA = "0xA468A0", Offset = "0xA45CA0", VA = "0x10A468A0")]
		private void EchoFlush()
		{
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0000C810 File Offset: 0x0000AA10
		[Token(Token = "0x6000F55")]
		[Address(RVA = "0xA48160", Offset = "0xA47560", VA = "0x10A48160")]
		public int Read([In] [Out] char[] dest, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0000C828 File Offset: 0x0000AA28
		[Token(Token = "0x6000F56")]
		[Address(RVA = "0xA47E70", Offset = "0xA47270", VA = "0x10A47E70", Slot = "4")]
		public ConsoleKeyInfo ReadKey(bool intercept)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F57")]
		[Address(RVA = "0xA47F20", Offset = "0xA47320", VA = "0x10A47F20", Slot = "9")]
		public string ReadLine()
		{
			return null;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F58")]
		[Address(RVA = "0xA47F40", Offset = "0xA47340", VA = "0x10A47F40")]
		public string ReadToEnd()
		{
			return null;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F59")]
		[Address(RVA = "0xA47F60", Offset = "0xA47360", VA = "0x10A47F60")]
		private string ReadUntilConditionInternal(bool haltOnNewLine)
		{
			return null;
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F5A")]
		[Address(RVA = "0xA485B0", Offset = "0xA479B0", VA = "0x10A485B0", Slot = "10")]
		public void SetCursorPosition(int left, int top)
		{
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F5B")]
		[Address(RVA = "0xA443B0", Offset = "0xA437B0", VA = "0x10A443B0")]
		private void CreateKeyMap()
		{
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F5C")]
		[Address(RVA = "0xA470E0", Offset = "0xA464E0", VA = "0x10A470E0")]
		private void InitKeys()
		{
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F5D")]
		[Address(RVA = "0xA43ED0", Offset = "0xA432D0", VA = "0x10A43ED0")]
		private void AddStringMapping(TermInfoStrings s)
		{
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000F5E")]
		[Address(RVA = "0xA48BB0", Offset = "0xA47FB0", VA = "0x10A48BB0")]
		static TermInfoDriver()
		{
		}

		// Token: 0x0400065F RID: 1631
		[Token(Token = "0x400065F")]
		private unsafe static int* native_terminal_size;

		// Token: 0x04000660 RID: 1632
		[Token(Token = "0x4000660")]
		private static int terminal_size;

		// Token: 0x04000661 RID: 1633
		[Token(Token = "0x4000661")]
		private static readonly string[] locations;

		// Token: 0x04000662 RID: 1634
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000662")]
		private TermInfoReader reader;

		// Token: 0x04000663 RID: 1635
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000663")]
		private int cursorLeft;

		// Token: 0x04000664 RID: 1636
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000664")]
		private int cursorTop;

		// Token: 0x04000665 RID: 1637
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000665")]
		private string title;

		// Token: 0x04000666 RID: 1638
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000666")]
		private string titleFormat;

		// Token: 0x04000667 RID: 1639
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000667")]
		private bool cursorVisible;

		// Token: 0x04000668 RID: 1640
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000668")]
		private string csrVisible;

		// Token: 0x04000669 RID: 1641
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000669")]
		private string csrInvisible;

		// Token: 0x0400066A RID: 1642
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400066A")]
		private string clear;

		// Token: 0x0400066B RID: 1643
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400066B")]
		private string bell;

		// Token: 0x0400066C RID: 1644
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400066C")]
		private string term;

		// Token: 0x0400066D RID: 1645
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400066D")]
		private StreamReader stdin;

		// Token: 0x0400066E RID: 1646
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400066E")]
		private CStreamWriter stdout;

		// Token: 0x0400066F RID: 1647
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400066F")]
		private int windowWidth;

		// Token: 0x04000670 RID: 1648
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000670")]
		private int windowHeight;

		// Token: 0x04000671 RID: 1649
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000671")]
		private int bufferHeight;

		// Token: 0x04000672 RID: 1650
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000672")]
		private int bufferWidth;

		// Token: 0x04000673 RID: 1651
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000673")]
		private char[] buffer;

		// Token: 0x04000674 RID: 1652
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000674")]
		private int readpos;

		// Token: 0x04000675 RID: 1653
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000675")]
		private int writepos;

		// Token: 0x04000676 RID: 1654
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000676")]
		private string keypadXmit;

		// Token: 0x04000677 RID: 1655
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000677")]
		private string keypadLocal;

		// Token: 0x04000678 RID: 1656
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000678")]
		private bool inited;

		// Token: 0x04000679 RID: 1657
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000679")]
		private object initLock;

		// Token: 0x0400067A RID: 1658
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400067A")]
		private bool initKeys;

		// Token: 0x0400067B RID: 1659
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400067B")]
		private string origPair;

		// Token: 0x0400067C RID: 1660
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400067C")]
		private string origColors;

		// Token: 0x0400067D RID: 1661
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400067D")]
		private string cursorAddress;

		// Token: 0x0400067E RID: 1662
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400067E")]
		private ConsoleColor fgcolor;

		// Token: 0x0400067F RID: 1663
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x400067F")]
		private string setfgcolor;

		// Token: 0x04000680 RID: 1664
		[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000680")]
		private string setbgcolor;

		// Token: 0x04000681 RID: 1665
		[Cpp2IlInjected.FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000681")]
		private int maxColors;

		// Token: 0x04000682 RID: 1666
		[Cpp2IlInjected.FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000682")]
		private bool noGetPosition;

		// Token: 0x04000683 RID: 1667
		[Cpp2IlInjected.FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000683")]
		private Hashtable keymap;

		// Token: 0x04000684 RID: 1668
		[Cpp2IlInjected.FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000684")]
		private ByteMatcher rootmap;

		// Token: 0x04000685 RID: 1669
		[Cpp2IlInjected.FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000685")]
		private int rl_startx;

		// Token: 0x04000686 RID: 1670
		[Cpp2IlInjected.FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000686")]
		private int rl_starty;

		// Token: 0x04000687 RID: 1671
		[Cpp2IlInjected.FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000687")]
		private byte[] control_characters;

		// Token: 0x04000688 RID: 1672
		[Token(Token = "0x4000688")]
		private static readonly int[] _consoleColorToAnsiCode;

		// Token: 0x04000689 RID: 1673
		[Cpp2IlInjected.FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000689")]
		private char[] echobuf;

		// Token: 0x0400068A RID: 1674
		[Cpp2IlInjected.FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400068A")]
		private int echon;
	}
}
