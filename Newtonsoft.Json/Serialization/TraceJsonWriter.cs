using System;
using System.IO;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class TraceJsonWriter : JsonWriter
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x44DB40", Offset = "0x44CF40", VA = "0x1044DB40")]
		public TraceJsonWriter(JsonWriter innerWriter)
		{
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x44C380", Offset = "0x44B780", VA = "0x1044C380")]
		public string GetSerializedJsonMessage()
		{
			return null;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x44D630", Offset = "0x44CA30", VA = "0x1044D630", Slot = "34")]
		public override void WriteValue(decimal value)
		{
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x44CD20", Offset = "0x44C120", VA = "0x1044CD20", Slot = "51")]
		public override void WriteValue(decimal? value)
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x44C7C0", Offset = "0x44BBC0", VA = "0x1044C7C0", Slot = "28")]
		public override void WriteValue(bool value)
		{
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000415")]
		[Address(RVA = "0x44D350", Offset = "0x44C750", VA = "0x1044D350", Slot = "45")]
		public override void WriteValue(bool? value)
		{
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x44CEC0", Offset = "0x44C2C0", VA = "0x1044CEC0", Slot = "32")]
		public override void WriteValue(byte value)
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x44CB90", Offset = "0x44BF90", VA = "0x1044CB90", Slot = "49")]
		public override void WriteValue(byte? value)
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x44D3E0", Offset = "0x44C7E0", VA = "0x1044D3E0", Slot = "31")]
		public override void WriteValue(char value)
		{
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000419")]
		[Address(RVA = "0x44D1B0", Offset = "0x44C5B0", VA = "0x1044D1B0", Slot = "48")]
		public override void WriteValue(char? value)
		{
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041A")]
		[Address(RVA = "0x44CCB0", Offset = "0x44C0B0", VA = "0x1044CCB0", Slot = "56")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(byte[] value)
		{
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041B")]
		[Address(RVA = "0x44D990", Offset = "0x44CD90", VA = "0x1044D990", Slot = "35")]
		public override void WriteValue(DateTime value)
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x44D100", Offset = "0x44C500", VA = "0x1044D100", Slot = "52")]
		public override void WriteValue(DateTime? value)
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041D")]
		[Address(RVA = "0x44CA90", Offset = "0x44BE90", VA = "0x1044CA90", Slot = "36")]
		public override void WriteValue(DateTimeOffset value)
		{
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041E")]
		[Address(RVA = "0x44C880", Offset = "0x44BC80", VA = "0x1044C880", Slot = "53")]
		public override void WriteValue(DateTimeOffset? value)
		{
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041F")]
		[Address(RVA = "0x44CF80", Offset = "0x44C380", VA = "0x1044CF80", Slot = "27")]
		public override void WriteValue(double value)
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000420")]
		[Address(RVA = "0x44D4F0", Offset = "0x44C8F0", VA = "0x1044D4F0", Slot = "44")]
		public override void WriteValue(double? value)
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000421")]
		[Address(RVA = "0x44C6B0", Offset = "0x44BAB0", VA = "0x1044C6B0", Slot = "20")]
		public override void WriteUndefined()
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000422")]
		[Address(RVA = "0x44C500", Offset = "0x44B900", VA = "0x1044C500", Slot = "19")]
		public override void WriteNull()
		{
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x44D5B0", Offset = "0x44C9B0", VA = "0x1044D5B0", Slot = "26")]
		public override void WriteValue(float value)
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x44D060", Offset = "0x44C460", VA = "0x1044D060", Slot = "43")]
		public override void WriteValue(float? value)
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x44CB10", Offset = "0x44BF10", VA = "0x1044CB10", Slot = "37")]
		public override void WriteValue(Guid value)
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x44D8E0", Offset = "0x44CCE0", VA = "0x1044D8E0", Slot = "54")]
		public override void WriteValue(Guid? value)
		{
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000427")]
		[Address(RVA = "0x44C820", Offset = "0x44BC20", VA = "0x1044C820", Slot = "22")]
		public override void WriteValue(int value)
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000428")]
		[Address(RVA = "0x44D850", Offset = "0x44CC50", VA = "0x1044D850", Slot = "39")]
		public override void WriteValue(int? value)
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000429")]
		[Address(RVA = "0x44D2F0", Offset = "0x44C6F0", VA = "0x1044D2F0", Slot = "24")]
		public override void WriteValue(long value)
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042A")]
		[Address(RVA = "0x44D7A0", Offset = "0x44CBA0", VA = "0x1044D7A0", Slot = "41")]
		public override void WriteValue(long? value)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042B")]
		[Address(RVA = "0x44D6B0", Offset = "0x44CAB0", VA = "0x1044D6B0", Slot = "58")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(object value)
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042C")]
		[Address(RVA = "0x44C9A0", Offset = "0x44BDA0", VA = "0x1044C9A0", Slot = "33")]
		public override void WriteValue(sbyte value)
		{
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042D")]
		[Address(RVA = "0x44CC20", Offset = "0x44C020", VA = "0x1044CC20", Slot = "50")]
		public override void WriteValue(sbyte? value)
		{
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042E")]
		[Address(RVA = "0x44D000", Offset = "0x44C400", VA = "0x1044D000", Slot = "29")]
		public override void WriteValue(short value)
		{
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x44CA00", Offset = "0x44BE00", VA = "0x1044CA00", Slot = "46")]
		public override void WriteValue(short? value)
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x44DA50", Offset = "0x44CE50", VA = "0x1044DA50", Slot = "21")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x44C940", Offset = "0x44BD40", VA = "0x1044C940", Slot = "38")]
		public override void WriteValue(TimeSpan value)
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x44D240", Offset = "0x44C640", VA = "0x1044D240", Slot = "55")]
		public override void WriteValue(TimeSpan? value)
		{
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x44CF20", Offset = "0x44C320", VA = "0x1044CF20", Slot = "23")]
		public override void WriteValue(uint value)
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000434")]
		[Address(RVA = "0x44CDD0", Offset = "0x44C1D0", VA = "0x1044CDD0", Slot = "40")]
		public override void WriteValue(uint? value)
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x44D9F0", Offset = "0x44CDF0", VA = "0x1044D9F0", Slot = "25")]
		public override void WriteValue(ulong value)
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x44D440", Offset = "0x44C840", VA = "0x1044D440", Slot = "42")]
		public override void WriteValue(ulong? value)
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000437")]
		[Address(RVA = "0x44C700", Offset = "0x44BB00", VA = "0x1044C700", Slot = "57")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(Uri value)
		{
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x44CE60", Offset = "0x44C260", VA = "0x1044CE60", Slot = "30")]
		public override void WriteValue(ushort value)
		{
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x44DAB0", Offset = "0x44CEB0", VA = "0x1044DAB0", Slot = "47")]
		public override void WriteValue(ushort? value)
		{
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x44C3B0", Offset = "0x44B7B0", VA = "0x1044C3B0", Slot = "59")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x44C610", Offset = "0x44BA10", VA = "0x1044C610", Slot = "9")]
		public override void WriteStartArray()
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x44C410", Offset = "0x44B810", VA = "0x1044C410", Slot = "10")]
		public override void WriteEndArray()
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x44C460", Offset = "0x44B860", VA = "0x1044C460", Slot = "11")]
		public override void WriteEndConstructor()
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x44C5B0", Offset = "0x44B9B0", VA = "0x1044C5B0", Slot = "12")]
		public override void WritePropertyName(string name)
		{
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x44C550", Offset = "0x44B950", VA = "0x1044C550", Slot = "13")]
		public override void WritePropertyName(string name, bool escape)
		{
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x44C660", Offset = "0x44BA60", VA = "0x1044C660", Slot = "7")]
		public override void WriteStartObject()
		{
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x44C4B0", Offset = "0x44B8B0", VA = "0x1044C4B0", Slot = "8")]
		public override void WriteEndObject()
		{
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x44C330", Offset = "0x44B730", VA = "0x1044C330", Slot = "6")]
		public override void Close()
		{
		}

		// Token: 0x0400026A RID: 618
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400026A")]
		private readonly JsonWriter _innerWriter;

		// Token: 0x0400026B RID: 619
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400026B")]
		private readonly JsonTextWriter _textWriter;

		// Token: 0x0400026C RID: 620
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400026C")]
		private readonly StringWriter _sw;
	}
}
