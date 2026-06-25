using System;
using System.IO;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x02000029 RID: 41
	[Token(Token = "0x2000029")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	public class JsonTextWriter : JsonWriter
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000038")]
		private Base64Encoder Base64Encoder
		{
			[Token(Token = "0x6000082")]
			[Address(RVA = "0x2A7460", Offset = "0x2A6860", VA = "0x102A7460")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002238 File Offset: 0x00000438
		[Token(Token = "0x17000039")]
		public char QuoteChar
		{
			[Token(Token = "0x6000083")]
			[Address(RVA = "0x2A74C0", Offset = "0x2A68C0", VA = "0x102A74C0")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x2A7340", Offset = "0x2A6740", VA = "0x102A7340")]
		public JsonTextWriter(TextWriter textWriter)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x2A4E90", Offset = "0x2A4290", VA = "0x102A4E90", Slot = "6")]
		public override void Close()
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x2A4E40", Offset = "0x2A4240", VA = "0x102A4E40")]
		private void CloseBufferAndWriter()
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x2A5CA0", Offset = "0x2A50A0", VA = "0x102A5CA0", Slot = "7")]
		public override void WriteStartObject()
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x2A5C60", Offset = "0x2A5060", VA = "0x102A5C60", Slot = "9")]
		public override void WriteStartArray()
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x2A5160", Offset = "0x2A4560", VA = "0x102A5160", Slot = "15")]
		protected override void WriteEnd(JsonToken token)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x2A5C10", Offset = "0x2A5010", VA = "0x102A5C10", Slot = "12")]
		public override void WritePropertyName(string name)
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x2A5B40", Offset = "0x2A4F40", VA = "0x102A5B40", Slot = "13")]
		public override void WritePropertyName(string name, bool escape)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x2A4F60", Offset = "0x2A4360", VA = "0x102A4F60", Slot = "5")]
		internal override void OnStringEscapeHandlingChanged()
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x2A5060", Offset = "0x2A4460", VA = "0x102A5060")]
		private void UpdateCharEscapeFlags()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x2A5330", Offset = "0x2A4730", VA = "0x102A5330", Slot = "16")]
		protected override void WriteIndent()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002250 File Offset: 0x00000450
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x2A4F70", Offset = "0x2A4370", VA = "0x102A4F70")]
		private int SetIndentChars()
		{
			return 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x2A5D70", Offset = "0x2A5170", VA = "0x102A5D70", Slot = "17")]
		protected override void WriteValueDelimiter()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x2A5300", Offset = "0x2A4700", VA = "0x102A5300", Slot = "18")]
		protected override void WriteIndentSpace()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x2A5DA0", Offset = "0x2A51A0", VA = "0x102A5DA0")]
		private void WriteValueInternal(string value, JsonToken token)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x2A6820", Offset = "0x2A5C20", VA = "0x102A6820", Slot = "58")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(object value)
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x2A58C0", Offset = "0x2A4CC0", VA = "0x102A58C0", Slot = "19")]
		public override void WriteNull()
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x2A5CE0", Offset = "0x2A50E0", VA = "0x102A5CE0", Slot = "20")]
		public override void WriteUndefined()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x2A71E0", Offset = "0x2A65E0", VA = "0x102A71E0", Slot = "21")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x2A5260", Offset = "0x2A4660", VA = "0x102A5260")]
		private void WriteEscapedString(string value, bool quote)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x2A6F90", Offset = "0x2A6390", VA = "0x102A6F90", Slot = "22")]
		public override void WriteValue(int value)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x2A6C50", Offset = "0x2A6050", VA = "0x102A6C50", Slot = "23")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public override void WriteValue(uint value)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x2A7090", Offset = "0x2A6490", VA = "0x102A7090", Slot = "24")]
		public override void WriteValue(long value)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x2A72B0", Offset = "0x2A66B0", VA = "0x102A72B0", Slot = "25")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public override void WriteValue(ulong value)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x2A6AD0", Offset = "0x2A5ED0", VA = "0x102A6AD0", Slot = "26")]
		public override void WriteValue(float value)
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x2A6B80", Offset = "0x2A5F80", VA = "0x102A6B80", Slot = "43")]
		public override void WriteValue(float? value)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x2A7130", Offset = "0x2A6530", VA = "0x102A7130", Slot = "27")]
		public override void WriteValue(double value)
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x2A6A00", Offset = "0x2A5E00", VA = "0x102A6A00", Slot = "44")]
		public override void WriteValue(double? value)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x2A6640", Offset = "0x2A5A40", VA = "0x102A6640", Slot = "28")]
		public override void WriteValue(bool value)
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x2A6F60", Offset = "0x2A6360", VA = "0x102A6F60", Slot = "29")]
		public override void WriteValue(short value)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x2A72E0", Offset = "0x2A66E0", VA = "0x102A72E0", Slot = "30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public override void WriteValue(ushort value)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x2A6CC0", Offset = "0x2A60C0", VA = "0x102A6CC0", Slot = "31")]
		public override void WriteValue(char value)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x2A7280", Offset = "0x2A6680", VA = "0x102A7280", Slot = "32")]
		public override void WriteValue(byte value)
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x2A7310", Offset = "0x2A6710", VA = "0x102A7310", Slot = "33")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public override void WriteValue(sbyte value)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x2A6000", Offset = "0x2A5400", VA = "0x102A6000", Slot = "34")]
		public override void WriteValue(decimal value)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x2A6140", Offset = "0x2A5540", VA = "0x102A6140", Slot = "35")]
		public override void WriteValue(DateTime value)
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002268 File Offset: 0x00000468
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x2A5DD0", Offset = "0x2A51D0", VA = "0x102A5DD0")]
		private int WriteValueToBuffer(DateTime value)
		{
			return 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x2A6FC0", Offset = "0x2A63C0", VA = "0x102A6FC0", Slot = "56")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(byte[] value)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x2A6430", Offset = "0x2A5830", VA = "0x102A6430", Slot = "36")]
		public override void WriteValue(DateTimeOffset value)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002280 File Offset: 0x00000480
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x2A5ED0", Offset = "0x2A52D0", VA = "0x102A5ED0")]
		private int WriteValueToBuffer(DateTimeOffset value)
		{
			return 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x2A6740", Offset = "0x2A5B40", VA = "0x102A6740", Slot = "37")]
		public override void WriteValue(Guid value)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x2A6E80", Offset = "0x2A6280", VA = "0x102A6E80", Slot = "38")]
		public override void WriteValue(TimeSpan value)
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x2A6380", Offset = "0x2A5780", VA = "0x102A6380", Slot = "57")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteValue(Uri value)
		{
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x2A50C0", Offset = "0x2A44C0", VA = "0x102A50C0", Slot = "59")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x2A4F30", Offset = "0x2A4330", VA = "0x102A4F30")]
		private void EnsureWriteBuffer()
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x2A5540", Offset = "0x2A4940", VA = "0x102A5540")]
		private void WriteIntegerValue(long value)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x2A5690", Offset = "0x2A4A90", VA = "0x102A5690")]
		private void WriteIntegerValue(ulong value, bool negative)
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002298 File Offset: 0x00000498
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x2A59F0", Offset = "0x2A4DF0", VA = "0x102A59F0")]
		private int WriteNumberToBuffer(ulong value, bool negative)
		{
			return 0;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x2A55C0", Offset = "0x2A49C0", VA = "0x102A55C0")]
		private void WriteIntegerValue(int value)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x2A5840", Offset = "0x2A4C40", VA = "0x102A5840")]
		private void WriteIntegerValue(uint value, bool negative)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x2A5950", Offset = "0x2A4D50", VA = "0x102A5950")]
		private int WriteNumberToBuffer(uint value, bool negative)
		{
			return 0;
		}

		// Token: 0x040000AA RID: 170
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000AA")]
		private readonly bool _safeAsync;

		// Token: 0x040000AB RID: 171
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000AB")]
		private readonly TextWriter _writer;

		// Token: 0x040000AC RID: 172
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000AC")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private Base64Encoder _base64Encoder;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000AD")]
		private char _indentChar;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000AE")]
		private int _indentation;

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000AF")]
		private char _quoteChar;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x56")]
		[Token(Token = "0x40000B0")]
		private bool _quoteName;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000B1")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private bool[] _charEscapeFlags;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000B2")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private char[] _writeBuffer;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000B3")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private IArrayPool<char> _arrayPool;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000B4")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private char[] _indentChars;
	}
}
