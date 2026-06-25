using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Serializable]
	public class JsonSerializationException : JsonException
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x2A2710", Offset = "0x2A1B10", VA = "0x102A2710")]
		public JsonSerializationException()
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x2A2660", Offset = "0x2A1A60", VA = "0x102A2660")]
		public JsonSerializationException(string message)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x2A2610", Offset = "0x2A1A10", VA = "0x102A2610")]
		public JsonSerializationException(string message, Exception innerException)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x2A26B0", Offset = "0x2A1AB0", VA = "0x102A26B0")]
		public JsonSerializationException(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x2A2F80", Offset = "0x2A2380", VA = "0x102A2F80")]
		public JsonSerializationException(string message, string path, int lineNumber, int linePosition, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception innerException)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x2A2E70", Offset = "0x2A2270", VA = "0x102A2E70")]
		internal static JsonSerializationException Create([Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] IJsonLineInfo lineInfo, string path, string message, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] Exception ex)
		{
			return null;
		}

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400005C")]
		[CompilerGenerated]
		private readonly int <LineNumber>k__BackingField;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400005D")]
		[CompilerGenerated]
		private readonly int <LinePosition>k__BackingField;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400005E")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x14610", Offset = "0x13A10")]
		private readonly string <Path>k__BackingField;
	}
}
