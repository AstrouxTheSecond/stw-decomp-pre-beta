using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Serializable]
	public class JsonWriterException : JsonException
	{
		// Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x2A2710", Offset = "0x2A1B10", VA = "0x102A2710")]
		public JsonWriterException()
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x2A26B0", Offset = "0x2A1AB0", VA = "0x102A26B0")]
		public JsonWriterException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x2A76D0", Offset = "0x2A6AD0", VA = "0x102A76D0")]
		public JsonWriterException(string message, string path, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception innerException)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x2A7590", Offset = "0x2A6990", VA = "0x102A7590")]
		internal static JsonWriterException Create(JsonWriter writer, string message, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception ex)
		{
			return null;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x2A74D0", Offset = "0x2A68D0", VA = "0x102A74D0")]
		internal static JsonWriterException Create(string path, string message, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception ex)
		{
			return null;
		}

		// Token: 0x040000E1 RID: 225
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000E1")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x1B590", Offset = "0x1A990")]
		private readonly string <Path>k__BackingField;
	}
}
