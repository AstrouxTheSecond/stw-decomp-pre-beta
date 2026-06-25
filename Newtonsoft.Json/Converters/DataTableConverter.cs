using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000B7 RID: 183
	[Token(Token = "0x20000B7")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class DataTableConverter : JsonConverter
	{
		// Token: 0x06000450 RID: 1104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000450")]
		[Address(RVA = "0x299050", Offset = "0x298450", VA = "0x10299050", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00003540 File Offset: 0x00001740
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x298FD0", Offset = "0x2983D0", VA = "0x10298FD0", Slot = "5")]
		public override bool CanConvert(Type valueType)
		{
			return default(bool);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DataTableConverter()
		{
		}
	}
}
