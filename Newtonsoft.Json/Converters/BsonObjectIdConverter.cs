using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	[Obsolete]
	public class BsonObjectIdConverter : JsonConverter
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044A")]
		[Address(RVA = "0x298410", Offset = "0x297810", VA = "0x10298410", Slot = "4")]
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00003510 File Offset: 0x00001710
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x2983B0", Offset = "0x2977B0", VA = "0x102983B0", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BsonObjectIdConverter()
		{
		}
	}
}
