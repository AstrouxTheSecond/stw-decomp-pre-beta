using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	internal enum BinXmlToken
	{
		// Token: 0x040000C3 RID: 195
		[Token(Token = "0x40000C3")]
		Error,
		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x40000C4")]
		NotImpl = -2,
		// Token: 0x040000C5 RID: 197
		[Token(Token = "0x40000C5")]
		EOF,
		// Token: 0x040000C6 RID: 198
		[Token(Token = "0x40000C6")]
		XmlDecl = 254,
		// Token: 0x040000C7 RID: 199
		[Token(Token = "0x40000C7")]
		Encoding = 253,
		// Token: 0x040000C8 RID: 200
		[Token(Token = "0x40000C8")]
		DocType = 252,
		// Token: 0x040000C9 RID: 201
		[Token(Token = "0x40000C9")]
		System = 251,
		// Token: 0x040000CA RID: 202
		[Token(Token = "0x40000CA")]
		Public = 250,
		// Token: 0x040000CB RID: 203
		[Token(Token = "0x40000CB")]
		Subset = 249,
		// Token: 0x040000CC RID: 204
		[Token(Token = "0x40000CC")]
		Element = 248,
		// Token: 0x040000CD RID: 205
		[Token(Token = "0x40000CD")]
		EndElem = 247,
		// Token: 0x040000CE RID: 206
		[Token(Token = "0x40000CE")]
		Attr = 246,
		// Token: 0x040000CF RID: 207
		[Token(Token = "0x40000CF")]
		EndAttrs = 245,
		// Token: 0x040000D0 RID: 208
		[Token(Token = "0x40000D0")]
		PI = 244,
		// Token: 0x040000D1 RID: 209
		[Token(Token = "0x40000D1")]
		Comment = 243,
		// Token: 0x040000D2 RID: 210
		[Token(Token = "0x40000D2")]
		CData = 242,
		// Token: 0x040000D3 RID: 211
		[Token(Token = "0x40000D3")]
		EndCData = 241,
		// Token: 0x040000D4 RID: 212
		[Token(Token = "0x40000D4")]
		Name = 240,
		// Token: 0x040000D5 RID: 213
		[Token(Token = "0x40000D5")]
		QName = 239,
		// Token: 0x040000D6 RID: 214
		[Token(Token = "0x40000D6")]
		XmlText = 237,
		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000D7")]
		Nest = 236,
		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000D8")]
		EndNest = 235,
		// Token: 0x040000D9 RID: 217
		[Token(Token = "0x40000D9")]
		Extn = 234,
		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000DA")]
		NmFlush = 233,
		// Token: 0x040000DB RID: 219
		[Token(Token = "0x40000DB")]
		SQL_BIT = 6,
		// Token: 0x040000DC RID: 220
		[Token(Token = "0x40000DC")]
		SQL_TINYINT,
		// Token: 0x040000DD RID: 221
		[Token(Token = "0x40000DD")]
		SQL_SMALLINT = 1,
		// Token: 0x040000DE RID: 222
		[Token(Token = "0x40000DE")]
		SQL_INT,
		// Token: 0x040000DF RID: 223
		[Token(Token = "0x40000DF")]
		SQL_BIGINT = 8,
		// Token: 0x040000E0 RID: 224
		[Token(Token = "0x40000E0")]
		SQL_REAL = 3,
		// Token: 0x040000E1 RID: 225
		[Token(Token = "0x40000E1")]
		SQL_FLOAT,
		// Token: 0x040000E2 RID: 226
		[Token(Token = "0x40000E2")]
		SQL_MONEY,
		// Token: 0x040000E3 RID: 227
		[Token(Token = "0x40000E3")]
		SQL_SMALLMONEY = 20,
		// Token: 0x040000E4 RID: 228
		[Token(Token = "0x40000E4")]
		SQL_DATETIME = 18,
		// Token: 0x040000E5 RID: 229
		[Token(Token = "0x40000E5")]
		SQL_SMALLDATETIME,
		// Token: 0x040000E6 RID: 230
		[Token(Token = "0x40000E6")]
		SQL_DECIMAL = 10,
		// Token: 0x040000E7 RID: 231
		[Token(Token = "0x40000E7")]
		SQL_NUMERIC,
		// Token: 0x040000E8 RID: 232
		[Token(Token = "0x40000E8")]
		SQL_UUID = 9,
		// Token: 0x040000E9 RID: 233
		[Token(Token = "0x40000E9")]
		SQL_VARBINARY = 15,
		// Token: 0x040000EA RID: 234
		[Token(Token = "0x40000EA")]
		SQL_BINARY = 12,
		// Token: 0x040000EB RID: 235
		[Token(Token = "0x40000EB")]
		SQL_IMAGE = 23,
		// Token: 0x040000EC RID: 236
		[Token(Token = "0x40000EC")]
		SQL_CHAR = 13,
		// Token: 0x040000ED RID: 237
		[Token(Token = "0x40000ED")]
		SQL_VARCHAR = 16,
		// Token: 0x040000EE RID: 238
		[Token(Token = "0x40000EE")]
		SQL_TEXT = 22,
		// Token: 0x040000EF RID: 239
		[Token(Token = "0x40000EF")]
		SQL_NVARCHAR = 17,
		// Token: 0x040000F0 RID: 240
		[Token(Token = "0x40000F0")]
		SQL_NCHAR = 14,
		// Token: 0x040000F1 RID: 241
		[Token(Token = "0x40000F1")]
		SQL_NTEXT = 24,
		// Token: 0x040000F2 RID: 242
		[Token(Token = "0x40000F2")]
		SQL_UDT = 27,
		// Token: 0x040000F3 RID: 243
		[Token(Token = "0x40000F3")]
		XSD_KATMAI_DATE = 127,
		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000F4")]
		XSD_KATMAI_DATETIME = 126,
		// Token: 0x040000F5 RID: 245
		[Token(Token = "0x40000F5")]
		XSD_KATMAI_TIME = 125,
		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000F6")]
		XSD_KATMAI_DATEOFFSET = 124,
		// Token: 0x040000F7 RID: 247
		[Token(Token = "0x40000F7")]
		XSD_KATMAI_DATETIMEOFFSET = 123,
		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000F8")]
		XSD_KATMAI_TIMEOFFSET = 122,
		// Token: 0x040000F9 RID: 249
		[Token(Token = "0x40000F9")]
		XSD_BOOLEAN = 134,
		// Token: 0x040000FA RID: 250
		[Token(Token = "0x40000FA")]
		XSD_TIME = 129,
		// Token: 0x040000FB RID: 251
		[Token(Token = "0x40000FB")]
		XSD_DATETIME,
		// Token: 0x040000FC RID: 252
		[Token(Token = "0x40000FC")]
		XSD_DATE,
		// Token: 0x040000FD RID: 253
		[Token(Token = "0x40000FD")]
		XSD_BINHEX,
		// Token: 0x040000FE RID: 254
		[Token(Token = "0x40000FE")]
		XSD_BASE64,
		// Token: 0x040000FF RID: 255
		[Token(Token = "0x40000FF")]
		XSD_DECIMAL = 135,
		// Token: 0x04000100 RID: 256
		[Token(Token = "0x4000100")]
		XSD_BYTE,
		// Token: 0x04000101 RID: 257
		[Token(Token = "0x4000101")]
		XSD_UNSIGNEDSHORT,
		// Token: 0x04000102 RID: 258
		[Token(Token = "0x4000102")]
		XSD_UNSIGNEDINT,
		// Token: 0x04000103 RID: 259
		[Token(Token = "0x4000103")]
		XSD_UNSIGNEDLONG,
		// Token: 0x04000104 RID: 260
		[Token(Token = "0x4000104")]
		XSD_QNAME
	}
}
