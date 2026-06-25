using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x20000A4")]
	internal sealed class RegexInterpreter : RegexRunner
	{
		// Token: 0x06000354 RID: 852 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000354")]
		[Address(RVA = "0x9429D0", Offset = "0x941DD0", VA = "0x109429D0")]
		internal RegexInterpreter(RegexCode code, CultureInfo culture)
		{
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x9421A0", Offset = "0x9415A0", VA = "0x109421A0", Slot = "6")]
		protected override void InitTrackCount()
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x940280", Offset = "0x93F680", VA = "0x10940280")]
		private void Advance()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x940220", Offset = "0x93F620", VA = "0x10940220")]
		private void Advance(int i)
		{
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x942130", Offset = "0x941530", VA = "0x10942130")]
		private void Goto(int newpos)
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000359")]
		[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
		private void Textto(int newpos)
		{
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035A")]
		[Address(RVA = "0x9429B0", Offset = "0x941DB0", VA = "0x109429B0")]
		private void Trackto(int newpos)
		{
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		private int Textstart()
		{
			return 0;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		private int Textpos()
		{
			return 0;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x600035D")]
		[Address(RVA = "0x942990", Offset = "0x941D90", VA = "0x10942990")]
		private int Trackpos()
		{
			return 0;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035E")]
		[Address(RVA = "0x942840", Offset = "0x941C40", VA = "0x10942840")]
		private void TrackPush()
		{
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600035F")]
		[Address(RVA = "0x942880", Offset = "0x941C80", VA = "0x10942880")]
		private void TrackPush(int I1)
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x9427B0", Offset = "0x941BB0", VA = "0x109427B0")]
		private void TrackPush(int I1, int I2)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x9428E0", Offset = "0x941CE0", VA = "0x109428E0")]
		private void TrackPush(int I1, int I2, int I3)
		{
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x9426C0", Offset = "0x941AC0", VA = "0x109426C0")]
		private void TrackPush2(int I1)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x942720", Offset = "0x941B20", VA = "0x10942720")]
		private void TrackPush2(int I1, int I2)
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x9402D0", Offset = "0x93F6D0", VA = "0x109402D0")]
		private void Backtrack()
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x942390", Offset = "0x941790", VA = "0x10942390")]
		private void SetOperator(int op)
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x364660", Offset = "0x363A60", VA = "0x10364660")]
		private void TrackPop()
		{
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x9426B0", Offset = "0x941AB0", VA = "0x109426B0")]
		private void TrackPop(int framesize)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x942640", Offset = "0x941A40", VA = "0x10942640")]
		private int TrackPeek()
		{
			return 0;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x942670", Offset = "0x941A70", VA = "0x10942670")]
		private int TrackPeek(int i)
		{
			return 0;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x9424B0", Offset = "0x9418B0", VA = "0x109424B0")]
		private void StackPush(int I1)
		{
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x942450", Offset = "0x941850", VA = "0x10942450")]
		private void StackPush(int I1, int I2)
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x942440", Offset = "0x941840", VA = "0x10942440")]
		private void StackPop()
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x942430", Offset = "0x941830", VA = "0x10942430")]
		private void StackPop(int framesize)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00003558 File Offset: 0x00001758
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x9423C0", Offset = "0x9417C0", VA = "0x109423C0")]
		private int StackPeek()
		{
			return 0;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00003570 File Offset: 0x00001770
		[Token(Token = "0x600036F")]
		[Address(RVA = "0x9423F0", Offset = "0x9417F0", VA = "0x109423F0")]
		private int StackPeek(int i)
		{
			return 0;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
		private int Operator()
		{
			return 0;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x9421D0", Offset = "0x9415D0", VA = "0x109421D0")]
		private int Operand(int i)
		{
			return 0;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x9421C0", Offset = "0x9415C0", VA = "0x109421C0")]
		private int Leftchars()
		{
			return 0;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000035D0 File Offset: 0x000017D0
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x942380", Offset = "0x941780", VA = "0x10942380")]
		private int Rightchars()
		{
			return 0;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x9403A0", Offset = "0x93F7A0", VA = "0x109403A0")]
		private int Bump()
		{
			return 0;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x9407A0", Offset = "0x93FBA0", VA = "0x109407A0")]
		private int Forwardchars()
		{
			return 0;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x940700", Offset = "0x93FB00", VA = "0x10940700")]
		private char Forwardcharnext()
		{
			return '\0';
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00003630 File Offset: 0x00001830
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x9424F0", Offset = "0x9418F0", VA = "0x109424F0")]
		private bool Stringmatch(string str)
		{
			return default(bool);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00003648 File Offset: 0x00001848
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x942210", Offset = "0x941610", VA = "0x10942210")]
		private bool Refmatch(int index, int len)
		{
			return default(bool);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x940380", Offset = "0x93F780", VA = "0x10940380")]
		private void Backwardnext()
		{
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00003660 File Offset: 0x00001860
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x9403C0", Offset = "0x93F7C0", VA = "0x109403C0")]
		private char CharAt(int j)
		{
			return '\0';
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x9403F0", Offset = "0x93F7F0", VA = "0x109403F0", Slot = "5")]
		protected override bool FindFirstChar()
		{
			return default(bool);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x9407C0", Offset = "0x93FBC0", VA = "0x109407C0", Slot = "4")]
		protected override void Go()
		{
		}

		// Token: 0x040002A7 RID: 679
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002A7")]
		internal int runoperator;

		// Token: 0x040002A8 RID: 680
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40002A8")]
		internal int[] runcodes;

		// Token: 0x040002A9 RID: 681
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40002A9")]
		internal int runcodepos;

		// Token: 0x040002AA RID: 682
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40002AA")]
		internal string[] runstrings;

		// Token: 0x040002AB RID: 683
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40002AB")]
		internal RegexCode runcode;

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40002AC")]
		internal RegexPrefix runfcPrefix;

		// Token: 0x040002AD RID: 685
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40002AD")]
		internal RegexBoyerMoore runbmPrefix;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40002AE")]
		internal int runanchors;

		// Token: 0x040002AF RID: 687
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40002AF")]
		internal bool runrtl;

		// Token: 0x040002B0 RID: 688
		[FieldOffset(Offset = "0x71")]
		[Token(Token = "0x40002B0")]
		internal bool runci;

		// Token: 0x040002B1 RID: 689
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40002B1")]
		internal CultureInfo runculture;
	}
}
