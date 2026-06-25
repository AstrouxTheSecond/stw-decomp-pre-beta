using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class DataSetConverter : JsonConverter
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x298CD0", Offset = "0x2980D0", VA = "0x10298CD0", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00003528 File Offset: 0x00001728
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x298C50", Offset = "0x298050", VA = "0x10298C50", Slot = "5")]
		public override bool CanConvert(Type valueType)
		{
			return default(bool);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public DataSetConverter()
		{
		}
	}
}
