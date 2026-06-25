using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x4D270", Offset = "0x4C670")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x4D270", Offset = "0x4C670")]
	[Attribute(Name = "NullableAttribute", RVA = "0x4D270", Offset = "0x4C670")]
	public abstract class JToken
	{
		// Token: 0x06000443 RID: 1091
		[Token(Token = "0x6000443")]
		[Address(Slot = "4")]
		public abstract void WriteTo(JsonWriter writer, params JsonConverter[] converters);

		// Token: 0x06000444 RID: 1092 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x2A1640", Offset = "0x2A0A40", VA = "0x102A1640")]
		static JToken()
		{
		}

		// Token: 0x0400026D RID: 621
		[Token(Token = "0x400026D")]
		private static readonly JTokenType[] BooleanTypes;

		// Token: 0x0400026E RID: 622
		[Token(Token = "0x400026E")]
		private static readonly JTokenType[] NumberTypes;

		// Token: 0x0400026F RID: 623
		[Token(Token = "0x400026F")]
		private static readonly JTokenType[] BigIntegerTypes;

		// Token: 0x04000270 RID: 624
		[Token(Token = "0x4000270")]
		private static readonly JTokenType[] StringTypes;

		// Token: 0x04000271 RID: 625
		[Token(Token = "0x4000271")]
		private static readonly JTokenType[] GuidTypes;

		// Token: 0x04000272 RID: 626
		[Token(Token = "0x4000272")]
		private static readonly JTokenType[] TimeSpanTypes;

		// Token: 0x04000273 RID: 627
		[Token(Token = "0x4000273")]
		private static readonly JTokenType[] UriTypes;

		// Token: 0x04000274 RID: 628
		[Token(Token = "0x4000274")]
		private static readonly JTokenType[] CharTypes;

		// Token: 0x04000275 RID: 629
		[Token(Token = "0x4000275")]
		private static readonly JTokenType[] DateTimeTypes;

		// Token: 0x04000276 RID: 630
		[Token(Token = "0x4000276")]
		private static readonly JTokenType[] BytesTypes;
	}
}
