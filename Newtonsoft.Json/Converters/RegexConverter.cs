using System;
using System.Text.RegularExpressions;
using Cpp2IlInjected;
using Newtonsoft.Json.Bson;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x20000BF")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class RegexConverter : JsonConverter
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046A")]
		[Address(RVA = "0x2AB570", Offset = "0x2AA970", VA = "0x102AB570", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000035E8 File Offset: 0x000017E8
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x2AB310", Offset = "0x2AA710", VA = "0x102AB310")]
		private bool HasFlag(RegexOptions options, RegexOptions flag)
		{
			return default(bool);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046C")]
		[Address(RVA = "0x2AB390", Offset = "0x2AA790", VA = "0x102AB390")]
		private void WriteBson(BsonWriter writer, Regex regex)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x2AB800", Offset = "0x2AAC00", VA = "0x102AB800")]
		private void WriteJson(JsonWriter writer, Regex regex, JsonSerializer serializer)
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00003600 File Offset: 0x00001800
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x2AB2A0", Offset = "0x2AA6A0", VA = "0x102AB2A0", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00003618 File Offset: 0x00001818
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x2AB330", Offset = "0x2AA730", VA = "0x102AB330")]
		private bool IsRegex(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public RegexConverter()
		{
		}
	}
}
