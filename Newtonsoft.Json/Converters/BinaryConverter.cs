using System;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x20000B4")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class BinaryConverter : JsonConverter
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x2982E0", Offset = "0x2976E0", VA = "0x102982E0", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x298000", Offset = "0x297400", VA = "0x10298000")]
		private byte[] GetByteArray(object value)
		{
			return null;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000447")]
		[Address(RVA = "0x297EA0", Offset = "0x2972A0", VA = "0x10297EA0")]
		private static void EnsureReflectionObject(Type t)
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000034F8 File Offset: 0x000016F8
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x297DC0", Offset = "0x2971C0", VA = "0x10297DC0", Slot = "5")]
		public override bool CanConvert(Type objectType)
		{
			return default(bool);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000449")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public BinaryConverter()
		{
		}

		// Token: 0x0400028A RID: 650
		[Token(Token = "0x400028A")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private static ReflectionObject _reflectionObject;
	}
}
