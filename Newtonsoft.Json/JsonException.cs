using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Serializable]
	public class JsonException : Exception
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x2A2710", Offset = "0x2A1B10", VA = "0x102A2710")]
		public JsonException()
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x2A2660", Offset = "0x2A1A60", VA = "0x102A2660")]
		public JsonException(string message)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x2A2610", Offset = "0x2A1A10", VA = "0x102A2610")]
		public JsonException(string message, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception innerException)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x2A26B0", Offset = "0x2A1AB0", VA = "0x102A26B0")]
		public JsonException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
