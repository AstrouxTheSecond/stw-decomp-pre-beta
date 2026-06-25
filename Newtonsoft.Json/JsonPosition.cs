using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal struct JsonPosition
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x2A2DD0", Offset = "0x2A21D0", VA = "0x102A2DD0")]
		public JsonPosition(JsonContainerType type)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x2A29B0", Offset = "0x2A1DB0", VA = "0x102A29B0")]
		internal int CalculateLength()
		{
			return 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x2A2C10", Offset = "0x2A2010", VA = "0x102A2C10")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		internal void WriteTo([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] StringBuilder sb, ref StringWriter writer, ref char[] buffer)
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000020D0 File Offset: 0x000002D0
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x2A2BF0", Offset = "0x2A1FF0", VA = "0x102A2BF0")]
		internal static bool TypeHasIndex(JsonContainerType type)
		{
			return default(bool);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x2A2770", Offset = "0x2A1B70", VA = "0x102A2770")]
		internal static string BuildPath(List<JsonPosition> positions, JsonPosition? currentPosition)
		{
			return null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x2A2A40", Offset = "0x2A1E40", VA = "0x102A2A40")]
		internal static string FormatMessage([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] IJsonLineInfo lineInfo, string path, string message)
		{
			return null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x2A2D80", Offset = "0x2A2180", VA = "0x102A2D80")]
		static JsonPosition()
		{
		}

		// Token: 0x04000047 RID: 71
		[Token(Token = "0x4000047")]
		private static readonly char[] SpecialCharacters;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		internal JsonContainerType Type;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000049")]
		internal int Position;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004A")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		internal string PropertyName;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004B")]
		internal bool HasIndex;
	}
}
