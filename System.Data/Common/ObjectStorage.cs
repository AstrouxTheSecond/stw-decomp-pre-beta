using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.Common
{
	// Token: 0x020000C2 RID: 194
	[Token(Token = "0x20000C2")]
	internal sealed class ObjectStorage : DataStorage
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B0E")]
		[Address(RVA = "0x7CFED0", Offset = "0x7CF2D0", VA = "0x107CFED0")]
		internal ObjectStorage(DataColumn column, Type type)
		{
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0F")]
		[Address(RVA = "0x7CCFD0", Offset = "0x7CC3D0", VA = "0x107CCFD0", Slot = "4")]
		public override object Aggregate(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x00006B84 File Offset: 0x00004D84
		[Token(Token = "0x6000B10")]
		[Address(RVA = "0x7CD6A0", Offset = "0x7CCAA0", VA = "0x107CD6A0", Slot = "5")]
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00006B9C File Offset: 0x00004D9C
		[Token(Token = "0x6000B11")]
		[Address(RVA = "0x7CD1E0", Offset = "0x7CC5E0", VA = "0x107CD1E0", Slot = "6")]
		public override int CompareValueTo(int recordNo1, object value)
		{
			return 0;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00006BB4 File Offset: 0x00004DB4
		[Token(Token = "0x6000B12")]
		[Address(RVA = "0x7CD020", Offset = "0x7CC420", VA = "0x107CD020")]
		private int CompareTo(object valueNo1, object valueNo2)
		{
			return 0;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00006BCC File Offset: 0x00004DCC
		[Token(Token = "0x6000B13")]
		[Address(RVA = "0x7CD330", Offset = "0x7CC730", VA = "0x107CD330")]
		private int CompareWithFamilies(object valueNo1, object valueNo2)
		{
			return 0;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B14")]
		[Address(RVA = "0x7CEAB0", Offset = "0x7CDEB0", VA = "0x107CEAB0", Slot = "8")]
		public override void Copy(int recordNo1, int recordNo2)
		{
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0x7CF1B0", Offset = "0x7CE5B0", VA = "0x107CF1B0", Slot = "9")]
		public override object Get(int recordNo)
		{
			return null;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00006BE4 File Offset: 0x00004DE4
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0x7CEB60", Offset = "0x7CDF60", VA = "0x107CEB60")]
		private ObjectStorage.Families GetFamily(Type dataType)
		{
			return ObjectStorage.Families.DATETIME;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00006BFC File Offset: 0x00004DFC
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0x7CF1F0", Offset = "0x7CE5F0", VA = "0x107CF1F0", Slot = "11")]
		public override bool IsNull(int record)
		{
			return default(bool);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B18")]
		[Address(RVA = "0x7CF4A0", Offset = "0x7CE8A0", VA = "0x107CF4A0", Slot = "12")]
		public override void Set(int recordNo, object value)
		{
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B19")]
		[Address(RVA = "0x7CF230", Offset = "0x7CE630", VA = "0x107CF230", Slot = "13")]
		public override void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1A")]
		[Address(RVA = "0x7CDE50", Offset = "0x7CD250", VA = "0x107CDE50", Slot = "14")]
		public override object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1B")]
		[Address(RVA = "0x7CE220", Offset = "0x7CD620", VA = "0x107CE220", Slot = "15")]
		public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			return null;
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1C")]
		[Address(RVA = "0x7CD940", Offset = "0x7CCD40", VA = "0x107CD940", Slot = "16")]
		public override string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0x7CD860", Offset = "0x7CCC60", VA = "0x107CD860", Slot = "17")]
		public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B1E")]
		[Address(RVA = "0x7CEB20", Offset = "0x7CDF20", VA = "0x107CEB20", Slot = "18")]
		protected override object GetEmptyStorage(int recordCount)
		{
			return null;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0x7CE890", Offset = "0x7CDC90", VA = "0x107CE890", Slot = "19")]
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0x7CF2C0", Offset = "0x7CE6C0", VA = "0x107CF2C0", Slot = "20")]
		protected override void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x7CFD40", Offset = "0x7CF140", VA = "0x107CFD40")]
		internal static void VerifyIDynamicMetaObjectProvider(Type type)
		{
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x7CEC70", Offset = "0x7CE070", VA = "0x107CEC70")]
		internal static XmlSerializer GetXmlSerializer(Type type)
		{
			return null;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B23")]
		[Address(RVA = "0x7CECE0", Offset = "0x7CE0E0", VA = "0x107CECE0")]
		internal static XmlSerializer GetXmlSerializer(Type type, XmlRootAttribute attribute)
		{
			return null;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B24")]
		[Address(RVA = "0x7CFE50", Offset = "0x7CF250", VA = "0x107CFE50")]
		static ObjectStorage()
		{
		}

		// Token: 0x0400044E RID: 1102
		[Token(Token = "0x400044E")]
		private static readonly object s_defaultValue;

		// Token: 0x0400044F RID: 1103
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400044F")]
		private object[] _values;

		// Token: 0x04000450 RID: 1104
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000450")]
		private readonly bool _implementsIXmlSerializable;

		// Token: 0x04000451 RID: 1105
		[Token(Token = "0x4000451")]
		private static readonly object s_tempAssemblyCacheLock;

		// Token: 0x04000452 RID: 1106
		[Token(Token = "0x4000452")]
		private static Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> s_tempAssemblyCache;

		// Token: 0x04000453 RID: 1107
		[Token(Token = "0x4000453")]
		private static readonly XmlSerializerFactory s_serializerFactory;

		// Token: 0x020000C3 RID: 195
		[Token(Token = "0x20000C3")]
		private enum Families
		{
			// Token: 0x04000455 RID: 1109
			[Token(Token = "0x4000455")]
			DATETIME,
			// Token: 0x04000456 RID: 1110
			[Token(Token = "0x4000456")]
			NUMBER,
			// Token: 0x04000457 RID: 1111
			[Token(Token = "0x4000457")]
			STRING,
			// Token: 0x04000458 RID: 1112
			[Token(Token = "0x4000458")]
			BOOLEAN,
			// Token: 0x04000459 RID: 1113
			[Token(Token = "0x4000459")]
			ARRAY
		}

		// Token: 0x020000C4 RID: 196
		[Token(Token = "0x20000C4")]
		private class TempAssemblyComparer : IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>>
		{
			// Token: 0x06000B25 RID: 2853 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000B25")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			private TempAssemblyComparer()
			{
			}

			// Token: 0x06000B26 RID: 2854 RVA: 0x00006C14 File Offset: 0x00004E14
			[Token(Token = "0x6000B26")]
			[Address(RVA = "0x7D21A0", Offset = "0x7D15A0", VA = "0x107D21A0", Slot = "4")]
			public bool Equals(KeyValuePair<Type, XmlRootAttribute> x, KeyValuePair<Type, XmlRootAttribute> y)
			{
				return default(bool);
			}

			// Token: 0x06000B27 RID: 2855 RVA: 0x00006C2C File Offset: 0x00004E2C
			[Token(Token = "0x6000B27")]
			[Address(RVA = "0x7D2280", Offset = "0x7D1680", VA = "0x107D2280", Slot = "5")]
			public int GetHashCode(KeyValuePair<Type, XmlRootAttribute> obj)
			{
				return 0;
			}

			// Token: 0x06000B28 RID: 2856 RVA: 0x0000206A File Offset: 0x0000026A
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000B28")]
			[Address(RVA = "0x7D2300", Offset = "0x7D1700", VA = "0x107D2300")]
			static TempAssemblyComparer()
			{
			}

			// Token: 0x0400045A RID: 1114
			[Token(Token = "0x400045A")]
			internal static readonly IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>> s_default;
		}
	}
}
