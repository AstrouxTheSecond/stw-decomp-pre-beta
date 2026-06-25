using System;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class EntityKeyMemberConverter : JsonConverter
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045D")]
		[Address(RVA = "0x2A1160", Offset = "0x2A0560", VA = "0x102A1160", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045E")]
		[Address(RVA = "0x2A1060", Offset = "0x2A0460", VA = "0x102A1060")]
		private static void EnsureReflectionObject(Type objectType)
		{
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00003588 File Offset: 0x00001788
		[Token(Token = "0x600045F")]
		[Address(RVA = "0x2A1020", Offset = "0x2A0420", VA = "0x102A1020", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000460")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EntityKeyMemberConverter()
		{
		}

		// Token: 0x04000295 RID: 661
		[Token(Token = "0x4000295")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private static ReflectionObject _reflectionObject;
	}
}
