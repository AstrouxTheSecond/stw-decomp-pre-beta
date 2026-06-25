using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000BD RID: 189
	[Token(Token = "0x20000BD")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class ExpandoObjectConverter : JsonConverter
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000035A0 File Offset: 0x000017A0
		[Token(Token = "0x6000462")]
		[Address(RVA = "0x2A1590", Offset = "0x2A0990", VA = "0x102A1590", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x000035B8 File Offset: 0x000017B8
		[Token(Token = "0x170000DD")]
		public override bool CanWrite
		{
			[Token(Token = "0x6000463")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "6")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ExpandoObjectConverter()
		{
		}
	}
}
