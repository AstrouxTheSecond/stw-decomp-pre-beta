using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200018E RID: 398
	[Token(Token = "0x200018E")]
	internal static class ParameterizedStrings
	{
		// Token: 0x06000F5F RID: 3935 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F5F")]
		[Address(RVA = "0xB08CA0", Offset = "0xB080A0", VA = "0x10B08CA0")]
		public static string Evaluate(string format, params ParameterizedStrings.FormatParam[] args)
		{
			return null;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F60")]
		[Address(RVA = "0xB083E0", Offset = "0xB077E0", VA = "0x10B083E0")]
		private static string EvaluateInternal(string format, ref int pos, ParameterizedStrings.FormatParam[] args, ParameterizedStrings.LowLevelStack stack, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars)
		{
			return null;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0000C840 File Offset: 0x0000AA40
		[Token(Token = "0x6000F61")]
		[Address(RVA = "0x727D10", Offset = "0x727110", VA = "0x10727D10")]
		private static bool AsBool(int i)
		{
			return default(bool);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0000C858 File Offset: 0x0000AA58
		[Token(Token = "0x6000F62")]
		[Address(RVA = "0x729CE0", Offset = "0x7290E0", VA = "0x10729CE0")]
		private static int AsInt(bool b)
		{
			return 0;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F63")]
		[Address(RVA = "0xB090A0", Offset = "0xB084A0", VA = "0x10B090A0")]
		private static string StringFromAsciiBytes(byte[] buffer, int offset, int length)
		{
			return null;
		}

		// Token: 0x06000F64 RID: 3940
		[Token(Token = "0x6000F64")]
		[Address(RVA = "0xB091E0", Offset = "0xB085E0", VA = "0x10B091E0")]
		private unsafe static extern int snprintf(byte* str, IntPtr size, string format, string arg1);

		// Token: 0x06000F65 RID: 3941
		[Token(Token = "0x6000F65")]
		[Address(RVA = "0xB09150", Offset = "0xB08550", VA = "0x10B09150")]
		private unsafe static extern int snprintf(byte* str, IntPtr size, string format, int arg1);

		// Token: 0x06000F66 RID: 3942 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F66")]
		[Address(RVA = "0xB08DD0", Offset = "0xB081D0", VA = "0x10B08DD0")]
		private static string FormatPrintF(string format, object arg)
		{
			return null;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F67")]
		[Address(RVA = "0xB09000", Offset = "0xB08400", VA = "0x10B09000")]
		private static ParameterizedStrings.FormatParam[] GetDynamicOrStaticVariables(char c, ref ParameterizedStrings.FormatParam[] dynamicVars, ref ParameterizedStrings.FormatParam[] staticVars, out int index)
		{
			return null;
		}

		// Token: 0x0400068B RID: 1675
		[Token(Token = "0x400068B")]
		[ThreadStatic]
		private static ParameterizedStrings.LowLevelStack _cachedStack;

		// Token: 0x0200018F RID: 399
		[Token(Token = "0x200018F")]
		public struct FormatParam
		{
			// Token: 0x06000F68 RID: 3944 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F68")]
			[Address(RVA = "0xA219A0", Offset = "0xA20DA0", VA = "0x10A219A0")]
			public FormatParam(int value)
			{
			}

			// Token: 0x06000F69 RID: 3945 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F69")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			private FormatParam(int intValue, string stringValue)
			{
			}

			// Token: 0x06000F6A RID: 3946 RVA: 0x0000C870 File Offset: 0x0000AA70
			[Token(Token = "0x6000F6A")]
			[Address(RVA = "0x3E67B0", Offset = "0x3E5BB0", VA = "0x103E67B0")]
			public static implicit operator ParameterizedStrings.FormatParam(int value)
			{
				return default(ParameterizedStrings.FormatParam);
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0000C888 File Offset: 0x0000AA88
			[Token(Token = "0x1700016E")]
			public int Int32
			{
				[Token(Token = "0x6000F6B")]
				[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
				get
				{
					return 0;
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700016F")]
			public string String
			{
				[Token(Token = "0x6000F6C")]
				[Address(RVA = "0xB00000", Offset = "0xAFF400", VA = "0x10B00000")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000170")]
			public object Object
			{
				[Token(Token = "0x6000F6D")]
				[Address(RVA = "0xAFFFA0", Offset = "0xAFF3A0", VA = "0x10AFFFA0")]
				get
				{
					return null;
				}
			}

			// Token: 0x0400068C RID: 1676
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400068C")]
			private readonly int _int32;

			// Token: 0x0400068D RID: 1677
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400068D")]
			private readonly string _string;
		}

		// Token: 0x02000190 RID: 400
		[Token(Token = "0x2000190")]
		private sealed class LowLevelStack
		{
			// Token: 0x06000F6E RID: 3950 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F6E")]
			[Address(RVA = "0xB00B30", Offset = "0xAFFF30", VA = "0x10B00B30")]
			public LowLevelStack()
			{
			}

			// Token: 0x06000F6F RID: 3951 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
			[Token(Token = "0x6000F6F")]
			[Address(RVA = "0xB00A00", Offset = "0xAFFE00", VA = "0x10B00A00")]
			public ParameterizedStrings.FormatParam Pop()
			{
				return default(ParameterizedStrings.FormatParam);
			}

			// Token: 0x06000F70 RID: 3952 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F70")]
			[Address(RVA = "0xB00A90", Offset = "0xAFFE90", VA = "0x10B00A90")]
			public void Push(ParameterizedStrings.FormatParam item)
			{
			}

			// Token: 0x06000F71 RID: 3953 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F71")]
			[Address(RVA = "0xB009D0", Offset = "0xAFFDD0", VA = "0x10B009D0")]
			public void Clear()
			{
			}

			// Token: 0x0400068E RID: 1678
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400068E")]
			private ParameterizedStrings.FormatParam[] _arr;

			// Token: 0x0400068F RID: 1679
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400068F")]
			private int _count;
		}
	}
}
