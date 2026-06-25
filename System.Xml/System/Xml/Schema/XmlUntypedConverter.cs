using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000271 RID: 625
	[Token(Token = "0x2000271")]
	internal class XmlUntypedConverter : XmlListConverter
	{
		// Token: 0x060018D1 RID: 6353 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018D1")]
		[Address(RVA = "0x28BF20", Offset = "0x28B320", VA = "0x1028BF20")]
		protected XmlUntypedConverter()
		{
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60018D2")]
		[Address(RVA = "0x28BE80", Offset = "0x28B280", VA = "0x1028BE80")]
		protected XmlUntypedConverter(XmlUntypedConverter atomicConverter, bool allowListToList)
		{
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x0000A710 File Offset: 0x00008910
		[Token(Token = "0x60018D3")]
		[Address(RVA = "0x289E80", Offset = "0x289280", VA = "0x10289E80", Slot = "8")]
		public override bool ToBoolean(string value)
		{
			return default(bool);
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x0000A728 File Offset: 0x00008928
		[Token(Token = "0x60018D4")]
		[Address(RVA = "0x289D10", Offset = "0x289110", VA = "0x10289D10", Slot = "9")]
		public override bool ToBoolean(object value)
		{
			return default(bool);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x0000A740 File Offset: 0x00008940
		[Token(Token = "0x60018D5")]
		[Address(RVA = "0x28A2A0", Offset = "0x2896A0", VA = "0x1028A2A0", Slot = "38")]
		public override DateTime ToDateTime(string value)
		{
			return default(DateTime);
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x0000A758 File Offset: 0x00008958
		[Token(Token = "0x60018D6")]
		[Address(RVA = "0x28A130", Offset = "0x289530", VA = "0x1028A130", Slot = "39")]
		public override DateTime ToDateTime(object value)
		{
			return default(DateTime);
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x0000A770 File Offset: 0x00008970
		[Token(Token = "0x60018D7")]
		[Address(RVA = "0x289F00", Offset = "0x289300", VA = "0x10289F00", Slot = "41")]
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0000A788 File Offset: 0x00008988
		[Token(Token = "0x60018D8")]
		[Address(RVA = "0x289FA0", Offset = "0x2893A0", VA = "0x10289FA0", Slot = "42")]
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return default(DateTimeOffset);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x0000A7A0 File Offset: 0x000089A0
		[Token(Token = "0x60018D9")]
		[Address(RVA = "0x28A4B0", Offset = "0x2898B0", VA = "0x1028A4B0", Slot = "22")]
		public override decimal ToDecimal(string value)
		{
			return 0m;
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x0000A7B8 File Offset: 0x000089B8
		[Token(Token = "0x60018DA")]
		[Address(RVA = "0x28A320", Offset = "0x289720", VA = "0x1028A320", Slot = "23")]
		public override decimal ToDecimal(object value)
		{
			return 0m;
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x0000A7D0 File Offset: 0x000089D0
		[Token(Token = "0x60018DB")]
		[Address(RVA = "0x28A550", Offset = "0x289950", VA = "0x1028A550", Slot = "28")]
		public override double ToDouble(string value)
		{
			return 0.0;
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0000A7E8 File Offset: 0x000089E8
		[Token(Token = "0x60018DC")]
		[Address(RVA = "0x28A5D0", Offset = "0x2899D0", VA = "0x1028A5D0", Slot = "29")]
		public override double ToDouble(object value)
		{
			return 0.0;
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x0000A800 File Offset: 0x00008A00
		[Token(Token = "0x60018DD")]
		[Address(RVA = "0x28A8B0", Offset = "0x289CB0", VA = "0x1028A8B0", Slot = "14")]
		public override int ToInt32(string value)
		{
			return 0;
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x0000A818 File Offset: 0x00008A18
		[Token(Token = "0x60018DE")]
		[Address(RVA = "0x28A740", Offset = "0x289B40", VA = "0x1028A740", Slot = "15")]
		public override int ToInt32(object value)
		{
			return 0;
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x0000A830 File Offset: 0x00008A30
		[Token(Token = "0x60018DF")]
		[Address(RVA = "0x28AAA0", Offset = "0x289EA0", VA = "0x1028AAA0", Slot = "20")]
		public override long ToInt64(string value)
		{
			return 0L;
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0000A848 File Offset: 0x00008A48
		[Token(Token = "0x60018E0")]
		[Address(RVA = "0x28A930", Offset = "0x289D30", VA = "0x1028A930", Slot = "21")]
		public override long ToInt64(object value)
		{
			return 0L;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x0000A860 File Offset: 0x00008A60
		[Token(Token = "0x60018E1")]
		[Address(RVA = "0x28AB20", Offset = "0x289F20", VA = "0x1028AB20", Slot = "31")]
		public override float ToSingle(string value)
		{
			return 0f;
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x0000A878 File Offset: 0x00008A78
		[Token(Token = "0x60018E2")]
		[Address(RVA = "0x28ABA0", Offset = "0x289FA0", VA = "0x1028ABA0", Slot = "32")]
		public override float ToSingle(object value)
		{
			return 0f;
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E3")]
		[Address(RVA = "0x28BCF0", Offset = "0x28B0F0", VA = "0x1028BCF0", Slot = "43")]
		public override string ToString(bool value)
		{
			return null;
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E4")]
		[Address(RVA = "0x28AD10", Offset = "0x28A110", VA = "0x1028AD10", Slot = "49")]
		public override string ToString(DateTime value)
		{
			return null;
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E5")]
		[Address(RVA = "0x28BBE0", Offset = "0x28AFE0", VA = "0x1028BBE0", Slot = "50")]
		public override string ToString(DateTimeOffset value)
		{
			return null;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E6")]
		[Address(RVA = "0x28BB80", Offset = "0x28AF80", VA = "0x1028BB80", Slot = "46")]
		public override string ToString(decimal value)
		{
			return null;
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E7")]
		[Address(RVA = "0x28BC90", Offset = "0x28B090", VA = "0x1028BC90", Slot = "48")]
		public override string ToString(double value)
		{
			return null;
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E8")]
		[Address(RVA = "0x28AD60", Offset = "0x28A160", VA = "0x1028AD60", Slot = "44")]
		public override string ToString(int value)
		{
			return null;
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018E9")]
		[Address(RVA = "0x28BC40", Offset = "0x28B040", VA = "0x1028BC40", Slot = "45")]
		public override string ToString(long value)
		{
			return null;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018EA")]
		[Address(RVA = "0x28ADB0", Offset = "0x28A1B0", VA = "0x1028ADB0", Slot = "47")]
		public override string ToString(float value)
		{
			return null;
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018EB")]
		[Address(RVA = "0x28AE10", Offset = "0x28A210", VA = "0x1028AE10", Slot = "52")]
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018EC")]
		[Address(RVA = "0x289370", Offset = "0x288770", VA = "0x10289370", Slot = "53")]
		public override object ChangeType(bool value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018ED")]
		[Address(RVA = "0x289500", Offset = "0x288900", VA = "0x10289500", Slot = "58")]
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018EE")]
		[Address(RVA = "0x2868D0", Offset = "0x285CD0", VA = "0x102868D0", Slot = "56")]
		public override object ChangeType(decimal value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018EF")]
		[Address(RVA = "0x286730", Offset = "0x285B30", VA = "0x10286730", Slot = "57")]
		public override object ChangeType(double value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F0")]
		[Address(RVA = "0x286A70", Offset = "0x285E70", VA = "0x10286A70", Slot = "54")]
		public override object ChangeType(int value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F1")]
		[Address(RVA = "0x286590", Offset = "0x285990", VA = "0x10286590", Slot = "55")]
		public override object ChangeType(long value, Type destinationType)
		{
			return null;
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F2")]
		[Address(RVA = "0x286C10", Offset = "0x286010", VA = "0x10286C10", Slot = "59")]
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F3")]
		[Address(RVA = "0x287A30", Offset = "0x286E30", VA = "0x10287A30", Slot = "61")]
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F4")]
		[Address(RVA = "0x286360", Offset = "0x285760", VA = "0x10286360")]
		private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F5")]
		[Address(RVA = "0x286450", Offset = "0x285850", VA = "0x10286450")]
		private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018F6")]
		[Address(RVA = "0x2860C0", Offset = "0x2854C0", VA = "0x102860C0", Slot = "62")]
		protected override object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return null;
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x0000A890 File Offset: 0x00008A90
		[Token(Token = "0x60018F7")]
		[Address(RVA = "0x2896A0", Offset = "0x288AA0", VA = "0x102896A0")]
		private bool SupportsType(Type clrType)
		{
			return default(bool);
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60018F8")]
		[Address(RVA = "0x28BD40", Offset = "0x28B140", VA = "0x1028BD40")]
		static XmlUntypedConverter()
		{
		}

		// Token: 0x04000D4C RID: 3404
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D4C")]
		private bool allowListToList;

		// Token: 0x04000D4D RID: 3405
		[Token(Token = "0x4000D4D")]
		public static readonly XmlValueConverter Untyped;

		// Token: 0x04000D4E RID: 3406
		[Token(Token = "0x4000D4E")]
		public static readonly XmlValueConverter UntypedList;
	}
}
