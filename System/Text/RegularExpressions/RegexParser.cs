using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x020000AC RID: 172
	[Token(Token = "0x20000AC")]
	internal sealed class RegexParser
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x945B30", Offset = "0x944F30", VA = "0x10945B30")]
		internal static RegexTree Parse(string re, RegexOptions op)
		{
			return null;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x945910", Offset = "0x944D10", VA = "0x10945910")]
		internal static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op)
		{
			return null;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x9492B0", Offset = "0x9486B0", VA = "0x109492B0")]
		private RegexParser(CultureInfo culture)
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x949090", Offset = "0x948490", VA = "0x10949090")]
		internal void SetPattern(string Re)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x945F20", Offset = "0x945320", VA = "0x10945F20")]
		internal void Reset(RegexOptions topopts)
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x948870", Offset = "0x947C70", VA = "0x10948870")]
		internal RegexNode ScanRegex()
		{
			return null;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x948F70", Offset = "0x948370", VA = "0x10948F70")]
		internal RegexNode ScanReplacement()
		{
			return null;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x946ED0", Offset = "0x9462D0", VA = "0x10946ED0")]
		internal RegexCharClass ScanCharClass(bool caseInsensitive)
		{
			return null;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x946EF0", Offset = "0x9462F0", VA = "0x10946EF0")]
		internal RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly)
		{
			return null;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003BE")]
		[Address(RVA = "0x947D00", Offset = "0x947100", VA = "0x10947D00")]
		internal RegexNode ScanGroupOpen()
		{
			return null;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x946AD0", Offset = "0x945ED0", VA = "0x10946AD0")]
		internal void ScanBlank()
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x946000", Offset = "0x945400", VA = "0x10946000")]
		internal RegexNode ScanBackslash()
		{
			return null;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x946580", Offset = "0x945980", VA = "0x10946580")]
		internal RegexNode ScanBasicBackslash()
		{
			return null;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x947910", Offset = "0x946D10", VA = "0x10947910")]
		internal RegexNode ScanDollar()
		{
			return null;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x946E20", Offset = "0x946220", VA = "0x10946E20")]
		internal string ScanCapname()
		{
			return null;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x948700", Offset = "0x947B00", VA = "0x10948700")]
		internal char ScanOctal()
		{
			return '\0';
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x947850", Offset = "0x946C50", VA = "0x10947850")]
		internal int ScanDecimal()
		{
			return 0;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x948600", Offset = "0x947A00", VA = "0x10948600")]
		internal char ScanHex(int c)
		{
			return '\0';
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x944F60", Offset = "0x944360", VA = "0x10944F60")]
		internal static int HexDigit(char ch)
		{
			return 0;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x9477B0", Offset = "0x946BB0", VA = "0x109477B0")]
		internal char ScanControl()
		{
			return '\0';
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x945040", Offset = "0x944440", VA = "0x10945040")]
		internal bool IsOnlyTopOption(RegexOptions option)
		{
			return default(bool);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x948780", Offset = "0x947B80", VA = "0x10948780")]
		internal void ScanOptions()
		{
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x9474B0", Offset = "0x9468B0", VA = "0x109474B0")]
		internal char ScanCharEscape()
		{
			return '\0';
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x9457D0", Offset = "0x944BD0", VA = "0x109457D0")]
		internal string ParseProperty()
		{
			return null;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x949160", Offset = "0x948560", VA = "0x10949160")]
		internal int TypeFromCode(char ch)
		{
			return 0;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x945730", Offset = "0x944B30", VA = "0x10945730")]
		internal static RegexOptions OptionFromCode(char ch)
		{
			return RegexOptions.None;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x944C30", Offset = "0x944030", VA = "0x10944C30")]
		internal void CountCaptures()
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x945620", Offset = "0x944A20", VA = "0x10945620")]
		internal void NoteCaptureSlot(int i, int pos)
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x945530", Offset = "0x944930", VA = "0x10945530")]
		internal void NoteCaptureName(string name, int pos)
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x945710", Offset = "0x944B10", VA = "0x10945710")]
		internal void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames)
		{
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x944650", Offset = "0x943A50", VA = "0x10944650")]
		internal void AssignNameSlots()
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00003828 File Offset: 0x00001A28
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x944B70", Offset = "0x943F70", VA = "0x10944B70")]
		internal int CaptureSlotFromName(string capname)
		{
			return 0;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00003840 File Offset: 0x00001A40
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0x944FD0", Offset = "0x9443D0", VA = "0x10944FD0")]
		internal bool IsCaptureSlot(int i)
		{
			return default(bool);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00003858 File Offset: 0x00001A58
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x944FA0", Offset = "0x9443A0", VA = "0x10944FA0")]
		internal bool IsCaptureName(string capname)
		{
			return default(bool);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00003870 File Offset: 0x00001A70
		[Token(Token = "0x60003D7")]
		[Address(RVA = "0x949230", Offset = "0x948630", VA = "0x10949230")]
		internal bool UseOptionN()
		{
			return default(bool);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x60003D8")]
		[Address(RVA = "0x949210", Offset = "0x948610", VA = "0x10949210")]
		internal bool UseOptionI()
		{
			return default(bool);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x949220", Offset = "0x948620", VA = "0x10949220")]
		internal bool UseOptionM()
		{
			return default(bool);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0x949240", Offset = "0x948640", VA = "0x10949240")]
		internal bool UseOptionS()
		{
			return default(bool);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0x949250", Offset = "0x948650", VA = "0x10949250")]
		internal bool UseOptionX()
		{
			return default(bool);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x000038E8 File Offset: 0x00001AE8
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0x9491F0", Offset = "0x9485F0", VA = "0x109491F0")]
		internal bool UseOptionE()
		{
			return default(bool);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0x945180", Offset = "0x944580", VA = "0x10945180")]
		internal static bool IsSpecial(char ch)
		{
			return default(bool);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00003918 File Offset: 0x00001B18
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x945210", Offset = "0x944610", VA = "0x10945210")]
		internal static bool IsStopperX(char ch)
		{
			return default(bool);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00003930 File Offset: 0x00001B30
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x945060", Offset = "0x944460", VA = "0x10945060")]
		internal static bool IsQuantifier(char ch)
		{
			return default(bool);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00003948 File Offset: 0x00001B48
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x9452A0", Offset = "0x9446A0", VA = "0x109452A0")]
		internal bool IsTrueQuantifier()
		{
			return default(bool);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00003960 File Offset: 0x00001B60
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x9450F0", Offset = "0x9444F0", VA = "0x109450F0")]
		internal static bool IsSpace(char ch)
		{
			return default(bool);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x943FA0", Offset = "0x9433A0", VA = "0x10943FA0")]
		internal void AddConcatenate(int pos, int cch, bool isReplacement)
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x945E90", Offset = "0x945290", VA = "0x10945E90")]
		internal void PushGroup()
		{
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x945CF0", Offset = "0x9450F0", VA = "0x10945CF0")]
		internal void PopGroup()
		{
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00003978 File Offset: 0x00001B78
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x910240", Offset = "0x90F640", VA = "0x10910240")]
		internal bool EmptyStack()
		{
			return default(bool);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x9490E0", Offset = "0x9484E0", VA = "0x109490E0")]
		internal void StartGroup(RegexNode openGroup)
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x943EB0", Offset = "0x9432B0", VA = "0x10943EB0")]
		internal void AddAlternate()
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x944290", Offset = "0x943690", VA = "0x10944290")]
		internal void AddConcatenate()
		{
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x944180", Offset = "0x943580", VA = "0x10944180")]
		internal void AddConcatenate(bool lazy, int min, int max)
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		internal RegexNode Unit()
		{
			return null;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x9444F0", Offset = "0x9438F0", VA = "0x109444F0")]
		internal void AddUnitOne(char ch)
		{
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x944450", Offset = "0x943850", VA = "0x10944450")]
		internal void AddUnitNotone(char ch)
		{
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x944590", Offset = "0x943990", VA = "0x10944590")]
		internal void AddUnitSet(string cc)
		{
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
		internal void AddUnitNode(RegexNode node)
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x9445F0", Offset = "0x9439F0", VA = "0x109445F0")]
		internal void AddUnitType(int type)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x9442C0", Offset = "0x9436C0", VA = "0x109442C0")]
		internal void AddGroup()
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x945ED0", Offset = "0x9452D0", VA = "0x10945ED0")]
		internal void PushOptions()
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x945E10", Offset = "0x945210", VA = "0x10945E10")]
		internal void PopOptions()
		{
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00003990 File Offset: 0x00001B90
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x944F20", Offset = "0x944320", VA = "0x10944F20")]
		internal bool EmptyOptionsStack()
		{
			return default(bool);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x945DC0", Offset = "0x9451C0", VA = "0x10945DC0")]
		internal void PopKeepOptions()
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x945400", Offset = "0x944800", VA = "0x10945400")]
		internal ArgumentException MakeException(string message)
		{
			return null;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000039A8 File Offset: 0x00001BA8
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
		internal int Textpos()
		{
			return 0;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
		internal void Textto(int pos)
		{
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000039C0 File Offset: 0x00001BC0
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x945500", Offset = "0x944900", VA = "0x10945500")]
		internal char MoveRightGetChar()
		{
			return '\0';
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x364660", Offset = "0x363A60", VA = "0x10364660")]
		internal void MoveRight()
		{
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x9426B0", Offset = "0x941AB0", VA = "0x109426B0")]
		internal void MoveRight(int i)
		{
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x9454F0", Offset = "0x9448F0", VA = "0x109454F0")]
		internal void MoveLeft()
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000039D8 File Offset: 0x00001BD8
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x944BE0", Offset = "0x943FE0", VA = "0x10944BE0")]
		internal char CharAt(int i)
		{
			return '\0';
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000039F0 File Offset: 0x00001BF0
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x945FC0", Offset = "0x9453C0", VA = "0x10945FC0")]
		internal char RightChar()
		{
			return '\0';
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00003A08 File Offset: 0x00001C08
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x945F90", Offset = "0x945390", VA = "0x10945F90")]
		internal char RightChar(int i)
		{
			return '\0';
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00003A20 File Offset: 0x00001C20
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x944C10", Offset = "0x944010", VA = "0x10944C10")]
		internal int CharsRight()
		{
			return 0;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000400")]
		[Address(RVA = "0x949260", Offset = "0x948660", VA = "0x10949260")]
		static RegexParser()
		{
		}

		// Token: 0x040002E0 RID: 736
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002E0")]
		internal RegexNode _stack;

		// Token: 0x040002E1 RID: 737
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002E1")]
		internal RegexNode _group;

		// Token: 0x040002E2 RID: 738
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002E2")]
		internal RegexNode _alternation;

		// Token: 0x040002E3 RID: 739
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40002E3")]
		internal RegexNode _concatenation;

		// Token: 0x040002E4 RID: 740
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002E4")]
		internal RegexNode _unit;

		// Token: 0x040002E5 RID: 741
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002E5")]
		internal string _pattern;

		// Token: 0x040002E6 RID: 742
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002E6")]
		internal int _currentPos;

		// Token: 0x040002E7 RID: 743
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002E7")]
		internal CultureInfo _culture;

		// Token: 0x040002E8 RID: 744
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002E8")]
		internal int _autocap;

		// Token: 0x040002E9 RID: 745
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002E9")]
		internal int _capcount;

		// Token: 0x040002EA RID: 746
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002EA")]
		internal int _captop;

		// Token: 0x040002EB RID: 747
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40002EB")]
		internal int _capsize;

		// Token: 0x040002EC RID: 748
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002EC")]
		internal Hashtable _caps;

		// Token: 0x040002ED RID: 749
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40002ED")]
		internal Hashtable _capnames;

		// Token: 0x040002EE RID: 750
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002EE")]
		internal int[] _capnumlist;

		// Token: 0x040002EF RID: 751
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40002EF")]
		internal List<string> _capnamelist;

		// Token: 0x040002F0 RID: 752
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002F0")]
		internal RegexOptions _options;

		// Token: 0x040002F1 RID: 753
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40002F1")]
		internal List<RegexOptions> _optionsStack;

		// Token: 0x040002F2 RID: 754
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002F2")]
		internal bool _ignoreNextParen;

		// Token: 0x040002F3 RID: 755
		[Token(Token = "0x40002F3")]
		internal static readonly byte[] _category;
	}
}
