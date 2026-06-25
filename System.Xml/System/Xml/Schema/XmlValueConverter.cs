using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000269 RID: 617
	[Token(Token = "0x2000269")]
	internal abstract class XmlValueConverter
	{
		// Token: 0x060017D3 RID: 6099
		[Token(Token = "0x60017D3")]
		[Address(Slot = "4")]
		public abstract bool ToBoolean(long value);

		// Token: 0x060017D4 RID: 6100
		[Token(Token = "0x60017D4")]
		[Address(Slot = "5")]
		public abstract bool ToBoolean(int value);

		// Token: 0x060017D5 RID: 6101
		[Token(Token = "0x60017D5")]
		[Address(Slot = "6")]
		public abstract bool ToBoolean(double value);

		// Token: 0x060017D6 RID: 6102
		[Token(Token = "0x60017D6")]
		[Address(Slot = "7")]
		public abstract bool ToBoolean(DateTime value);

		// Token: 0x060017D7 RID: 6103
		[Token(Token = "0x60017D7")]
		[Address(Slot = "8")]
		public abstract bool ToBoolean(string value);

		// Token: 0x060017D8 RID: 6104
		[Token(Token = "0x60017D8")]
		[Address(Slot = "9")]
		public abstract bool ToBoolean(object value);

		// Token: 0x060017D9 RID: 6105
		[Token(Token = "0x60017D9")]
		[Address(Slot = "10")]
		public abstract int ToInt32(bool value);

		// Token: 0x060017DA RID: 6106
		[Token(Token = "0x60017DA")]
		[Address(Slot = "11")]
		public abstract int ToInt32(long value);

		// Token: 0x060017DB RID: 6107
		[Token(Token = "0x60017DB")]
		[Address(Slot = "12")]
		public abstract int ToInt32(double value);

		// Token: 0x060017DC RID: 6108
		[Token(Token = "0x60017DC")]
		[Address(Slot = "13")]
		public abstract int ToInt32(DateTime value);

		// Token: 0x060017DD RID: 6109
		[Token(Token = "0x60017DD")]
		[Address(Slot = "14")]
		public abstract int ToInt32(string value);

		// Token: 0x060017DE RID: 6110
		[Token(Token = "0x60017DE")]
		[Address(Slot = "15")]
		public abstract int ToInt32(object value);

		// Token: 0x060017DF RID: 6111
		[Token(Token = "0x60017DF")]
		[Address(Slot = "16")]
		public abstract long ToInt64(bool value);

		// Token: 0x060017E0 RID: 6112
		[Token(Token = "0x60017E0")]
		[Address(Slot = "17")]
		public abstract long ToInt64(int value);

		// Token: 0x060017E1 RID: 6113
		[Token(Token = "0x60017E1")]
		[Address(Slot = "18")]
		public abstract long ToInt64(double value);

		// Token: 0x060017E2 RID: 6114
		[Token(Token = "0x60017E2")]
		[Address(Slot = "19")]
		public abstract long ToInt64(DateTime value);

		// Token: 0x060017E3 RID: 6115
		[Token(Token = "0x60017E3")]
		[Address(Slot = "20")]
		public abstract long ToInt64(string value);

		// Token: 0x060017E4 RID: 6116
		[Token(Token = "0x60017E4")]
		[Address(Slot = "21")]
		public abstract long ToInt64(object value);

		// Token: 0x060017E5 RID: 6117
		[Token(Token = "0x60017E5")]
		[Address(Slot = "22")]
		public abstract decimal ToDecimal(string value);

		// Token: 0x060017E6 RID: 6118
		[Token(Token = "0x60017E6")]
		[Address(Slot = "23")]
		public abstract decimal ToDecimal(object value);

		// Token: 0x060017E7 RID: 6119
		[Token(Token = "0x60017E7")]
		[Address(Slot = "24")]
		public abstract double ToDouble(bool value);

		// Token: 0x060017E8 RID: 6120
		[Token(Token = "0x60017E8")]
		[Address(Slot = "25")]
		public abstract double ToDouble(int value);

		// Token: 0x060017E9 RID: 6121
		[Token(Token = "0x60017E9")]
		[Address(Slot = "26")]
		public abstract double ToDouble(long value);

		// Token: 0x060017EA RID: 6122
		[Token(Token = "0x60017EA")]
		[Address(Slot = "27")]
		public abstract double ToDouble(DateTime value);

		// Token: 0x060017EB RID: 6123
		[Token(Token = "0x60017EB")]
		[Address(Slot = "28")]
		public abstract double ToDouble(string value);

		// Token: 0x060017EC RID: 6124
		[Token(Token = "0x60017EC")]
		[Address(Slot = "29")]
		public abstract double ToDouble(object value);

		// Token: 0x060017ED RID: 6125
		[Token(Token = "0x60017ED")]
		[Address(Slot = "30")]
		public abstract float ToSingle(double value);

		// Token: 0x060017EE RID: 6126
		[Token(Token = "0x60017EE")]
		[Address(Slot = "31")]
		public abstract float ToSingle(string value);

		// Token: 0x060017EF RID: 6127
		[Token(Token = "0x60017EF")]
		[Address(Slot = "32")]
		public abstract float ToSingle(object value);

		// Token: 0x060017F0 RID: 6128
		[Token(Token = "0x60017F0")]
		[Address(Slot = "33")]
		public abstract DateTime ToDateTime(bool value);

		// Token: 0x060017F1 RID: 6129
		[Token(Token = "0x60017F1")]
		[Address(Slot = "34")]
		public abstract DateTime ToDateTime(int value);

		// Token: 0x060017F2 RID: 6130
		[Token(Token = "0x60017F2")]
		[Address(Slot = "35")]
		public abstract DateTime ToDateTime(long value);

		// Token: 0x060017F3 RID: 6131
		[Token(Token = "0x60017F3")]
		[Address(Slot = "36")]
		public abstract DateTime ToDateTime(double value);

		// Token: 0x060017F4 RID: 6132
		[Token(Token = "0x60017F4")]
		[Address(Slot = "37")]
		public abstract DateTime ToDateTime(DateTimeOffset value);

		// Token: 0x060017F5 RID: 6133
		[Token(Token = "0x60017F5")]
		[Address(Slot = "38")]
		public abstract DateTime ToDateTime(string value);

		// Token: 0x060017F6 RID: 6134
		[Token(Token = "0x60017F6")]
		[Address(Slot = "39")]
		public abstract DateTime ToDateTime(object value);

		// Token: 0x060017F7 RID: 6135
		[Token(Token = "0x60017F7")]
		[Address(Slot = "40")]
		public abstract DateTimeOffset ToDateTimeOffset(DateTime value);

		// Token: 0x060017F8 RID: 6136
		[Token(Token = "0x60017F8")]
		[Address(Slot = "41")]
		public abstract DateTimeOffset ToDateTimeOffset(string value);

		// Token: 0x060017F9 RID: 6137
		[Token(Token = "0x60017F9")]
		[Address(Slot = "42")]
		public abstract DateTimeOffset ToDateTimeOffset(object value);

		// Token: 0x060017FA RID: 6138
		[Token(Token = "0x60017FA")]
		[Address(Slot = "43")]
		public abstract string ToString(bool value);

		// Token: 0x060017FB RID: 6139
		[Token(Token = "0x60017FB")]
		[Address(Slot = "44")]
		public abstract string ToString(int value);

		// Token: 0x060017FC RID: 6140
		[Token(Token = "0x60017FC")]
		[Address(Slot = "45")]
		public abstract string ToString(long value);

		// Token: 0x060017FD RID: 6141
		[Token(Token = "0x60017FD")]
		[Address(Slot = "46")]
		public abstract string ToString(decimal value);

		// Token: 0x060017FE RID: 6142
		[Token(Token = "0x60017FE")]
		[Address(Slot = "47")]
		public abstract string ToString(float value);

		// Token: 0x060017FF RID: 6143
		[Token(Token = "0x60017FF")]
		[Address(Slot = "48")]
		public abstract string ToString(double value);

		// Token: 0x06001800 RID: 6144
		[Token(Token = "0x6001800")]
		[Address(Slot = "49")]
		public abstract string ToString(DateTime value);

		// Token: 0x06001801 RID: 6145
		[Token(Token = "0x6001801")]
		[Address(Slot = "50")]
		public abstract string ToString(DateTimeOffset value);

		// Token: 0x06001802 RID: 6146
		[Token(Token = "0x6001802")]
		[Address(Slot = "51")]
		public abstract string ToString(object value);

		// Token: 0x06001803 RID: 6147
		[Token(Token = "0x6001803")]
		[Address(Slot = "52")]
		public abstract string ToString(object value, IXmlNamespaceResolver nsResolver);

		// Token: 0x06001804 RID: 6148
		[Token(Token = "0x6001804")]
		[Address(Slot = "53")]
		public abstract object ChangeType(bool value, Type destinationType);

		// Token: 0x06001805 RID: 6149
		[Token(Token = "0x6001805")]
		[Address(Slot = "54")]
		public abstract object ChangeType(int value, Type destinationType);

		// Token: 0x06001806 RID: 6150
		[Token(Token = "0x6001806")]
		[Address(Slot = "55")]
		public abstract object ChangeType(long value, Type destinationType);

		// Token: 0x06001807 RID: 6151
		[Token(Token = "0x6001807")]
		[Address(Slot = "56")]
		public abstract object ChangeType(decimal value, Type destinationType);

		// Token: 0x06001808 RID: 6152
		[Token(Token = "0x6001808")]
		[Address(Slot = "57")]
		public abstract object ChangeType(double value, Type destinationType);

		// Token: 0x06001809 RID: 6153
		[Token(Token = "0x6001809")]
		[Address(Slot = "58")]
		public abstract object ChangeType(DateTime value, Type destinationType);

		// Token: 0x0600180A RID: 6154
		[Token(Token = "0x600180A")]
		[Address(Slot = "59")]
		public abstract object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver);

		// Token: 0x0600180B RID: 6155
		[Token(Token = "0x600180B")]
		[Address(Slot = "60")]
		public abstract object ChangeType(object value, Type destinationType);

		// Token: 0x0600180C RID: 6156
		[Token(Token = "0x600180C")]
		[Address(Slot = "61")]
		public abstract object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver);

		// Token: 0x0600180D RID: 6157 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600180D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected XmlValueConverter()
		{
		}
	}
}
