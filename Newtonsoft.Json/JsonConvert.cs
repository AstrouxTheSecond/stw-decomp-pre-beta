using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000017")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public static class JsonConvert
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000008")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11500", Offset = "0x10900")]
		public static Func<JsonSerializerSettings> DefaultSettings
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x2A2580", Offset = "0x2A1980", VA = "0x102A2580")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x2A2160", Offset = "0x2A1560", VA = "0x102A2160")]
		public static string ToString(bool value)
		{
			return null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x2A1E90", Offset = "0x2A1290", VA = "0x102A1E90")]
		public static string ToString(char value)
		{
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x2A22B0", Offset = "0x2A16B0", VA = "0x102A22B0")]
		internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x2A1950", Offset = "0x2A0D50", VA = "0x102A1950")]
		private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x2A2380", Offset = "0x2A1780", VA = "0x102A2380")]
		internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x2A1810", Offset = "0x2A0C10", VA = "0x102A1810")]
		private static string EnsureDecimalPlace(double value, string text)
		{
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x2A1900", Offset = "0x2A0D00", VA = "0x102A1900")]
		private static string EnsureDecimalPlace(string text)
		{
			return null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x2A1FD0", Offset = "0x2A13D0", VA = "0x102A1FD0")]
		public static string ToString(decimal value)
		{
			return null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x2A2090", Offset = "0x2A1490", VA = "0x102A2090")]
		public static string ToString([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string value)
		{
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x2A21E0", Offset = "0x2A15E0", VA = "0x102A21E0")]
		public static string ToString([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string value, char delimiter)
		{
			return null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x2A2450", Offset = "0x2A1850", VA = "0x102A2450")]
		public static string ToString([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] string value, char delimiter, StringEscapeHandling stringEscapeHandling)
		{
			return null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x2A1D60", Offset = "0x2A1160", VA = "0x102A1D60")]
		[DebuggerStepThrough]
		public static string SerializeObject([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value)
		{
			return null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x2A1E10", Offset = "0x2A1210", VA = "0x102A1E10")]
		[DebuggerStepThrough]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x113E0", Offset = "0x107E0")]
		public static string SerializeObject(object value, Type type, JsonSerializerSettings settings)
		{
			return null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x2A1A60", Offset = "0x2A0E60", VA = "0x102A1A60")]
		private static string SerializeObjectInternal([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Type type, JsonSerializer jsonSerializer)
		{
			return null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x2A24F0", Offset = "0x2A18F0", VA = "0x102A24F0")]
		static JsonConvert()
		{
		}

		// Token: 0x04000032 RID: 50
		[Token(Token = "0x4000032")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x11030", Offset = "0x10430")]
		private static Func<JsonSerializerSettings> <DefaultSettings>k__BackingField;

		// Token: 0x04000033 RID: 51
		[Token(Token = "0x4000033")]
		public static readonly string True;

		// Token: 0x04000034 RID: 52
		[Token(Token = "0x4000034")]
		public static readonly string False;

		// Token: 0x04000035 RID: 53
		[Token(Token = "0x4000035")]
		public static readonly string Null;

		// Token: 0x04000036 RID: 54
		[Token(Token = "0x4000036")]
		public static readonly string Undefined;

		// Token: 0x04000037 RID: 55
		[Token(Token = "0x4000037")]
		public static readonly string PositiveInfinity;

		// Token: 0x04000038 RID: 56
		[Token(Token = "0x4000038")]
		public static readonly string NegativeInfinity;

		// Token: 0x04000039 RID: 57
		[Token(Token = "0x4000039")]
		public static readonly string NaN;
	}
}
