using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents one table of in-memory data.</summary>
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x403D0", Offset = "0x3F7D0")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x403D0", Offset = "0x3F7D0")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x403D0", Offset = "0x3F7D0")]
	[Serializable]
	public class DataTable : MarshalByValueComponent, ISerializable, IXmlSerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with no arguments.</summary>
		// Token: 0x06000388 RID: 904 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x2DDC20", Offset = "0x2DD020", VA = "0x102DDC20")]
		public DataTable()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with the specified table name.</summary>
		/// <param name="tableName">The name to give the table. If <paramref name="tableName" /> is <see langword="null" /> or an empty string, a default name is given when added to the <see cref="T:System.Data.DataTableCollection" />.</param>
		// Token: 0x06000389 RID: 905 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x2DDF50", Offset = "0x2DD350", VA = "0x102DDF50")]
		public DataTable(string tableName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTable" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and the <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a given serialized stream.</param>
		// Token: 0x0600038A RID: 906 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x2DDFB0", Offset = "0x2DD3B0", VA = "0x102DDFB0")]
		protected DataTable(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Populates a serialization information object with the data needed to serialize the <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that holds the serialized data associated with the <see cref="T:System.Data.DataTable" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Data.DataTable" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x0600038B RID: 907 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x2D41A0", Offset = "0x2D35A0", VA = "0x102D41A0", Slot = "14")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x2DAA90", Offset = "0x2D9E90", VA = "0x102DAA90")]
		private void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x2D0810", Offset = "0x2CFC10", VA = "0x102D0810")]
		internal void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x2DB3B0", Offset = "0x2DA7B0", VA = "0x102DB3B0")]
		internal void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x2D13A0", Offset = "0x2D07A0", VA = "0x102D13A0")]
		internal void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x2DA5B0", Offset = "0x2D99B0", VA = "0x102DA5B0")]
		internal void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x2D0020", Offset = "0x2CF420", VA = "0x102D0020")]
		internal void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x2DAD50", Offset = "0x2DA150", VA = "0x102DAD50")]
		internal void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x2D0A80", Offset = "0x2CFE80", VA = "0x102D0A80")]
		internal void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x2DAE70", Offset = "0x2DA270", VA = "0x102DAE70")]
		internal void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x2D0BA0", Offset = "0x2CFFA0", VA = "0x102D0BA0")]
		internal void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002D44 File Offset: 0x00000F44
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x2CF6A0", Offset = "0x2CEAA0", VA = "0x102CF6A0")]
		private DataRowState ConvertToRowState(BitArray bitStates, int bitIndex)
		{
			return (DataRowState)0;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x2D44D0", Offset = "0x2D38D0", VA = "0x102D44D0")]
		internal void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x2CF400", Offset = "0x2CE800", VA = "0x102CF400")]
		private void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
		}

		/// <summary>Indicates whether string comparisons within the table are case-sensitive.</summary>
		/// <returns>
		///   <see langword="true" /> if the comparison is case-sensitive; otherwise <see langword="false" />. The default is set to the parent <see cref="T:System.Data.DataSet" /> object's <see cref="P:System.Data.DataSet.CaseSensitive" /> property, or <see langword="false" /> if the <see cref="T:System.Data.DataTable" /> was created independently of a <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00002D5C File Offset: 0x00000F5C
		// (set) Token: 0x0600039A RID: 922 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000092")]
		public bool CaseSensitive
		{
			[Token(Token = "0x6000399")]
			[Address(RVA = "0x2DE110", Offset = "0x2DD510", VA = "0x102DE110")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600039A")]
			[Address(RVA = "0x2DEC20", Offset = "0x2DE020", VA = "0x102DEC20")]
			set
			{
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00002D74 File Offset: 0x00000F74
		[Token(Token = "0x17000093")]
		internal bool AreIndexEventsSuspended
		{
			[Token(Token = "0x600039B")]
			[Address(RVA = "0x2DE0F0", Offset = "0x2DD4F0", VA = "0x102DE0F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x2DA250", Offset = "0x2D9650", VA = "0x102DA250")]
		internal void RestoreIndexEvents(bool forceReset)
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x2DD3E0", Offset = "0x2DC7E0", VA = "0x102DD3E0")]
		internal void SuspendIndexEvents()
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00002D8C File Offset: 0x00000F8C
		[Token(Token = "0x17000094")]
		private bool IsTypedDataTable
		{
			[Token(Token = "0x600039E")]
			[Address(RVA = "0x2DE380", Offset = "0x2DD780", VA = "0x102DE380")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002DA4 File Offset: 0x00000FA4
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x2DBE10", Offset = "0x2DB210", VA = "0x102DBE10")]
		internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes)
		{
			return default(bool);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002DBC File Offset: 0x00000FBC
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x2DD170", Offset = "0x2DC570", VA = "0x102DD170")]
		internal bool ShouldSerializeCaseSensitive()
		{
			return default(bool);
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[Token(Token = "0x17000095")]
		internal bool SelfNested
		{
			[Token(Token = "0x60003A1")]
			[Address(RVA = "0x2DE950", Offset = "0x2DDD50", VA = "0x102DE950")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000096")]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x20920", Offset = "0x1FD20")]
		internal List<Index> LiveIndexes
		{
			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x2DE410", Offset = "0x2DD810", VA = "0x102DE410")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the serialization format.</summary>
		/// <returns>A <see cref="T:System.Data.SerializationFormat" /> enumeration specifying either <see langword="Binary" /> or <see langword="Xml" /> serialization.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00002DEC File Offset: 0x00000FEC
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000097")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x40780", Offset = "0x3FB80")]
		public SerializationFormat RemotingFormat
		{
			[Token(Token = "0x60003A3")]
			[Address(RVA = "0x2DE8D0", Offset = "0x2DDCD0", VA = "0x102DE8D0")]
			get
			{
				return SerializationFormat.Xml;
			}
			[Token(Token = "0x60003A4")]
			[Address(RVA = "0x2DF8B0", Offset = "0x2DECB0", VA = "0x102DF8B0")]
			set
			{
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00002E04 File Offset: 0x00001004
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000098")]
		internal int UKColumnPositionForInference
		{
			[Token(Token = "0x60003A5")]
			[Address(RVA = "0x210AD0", Offset = "0x20FED0", VA = "0x10210AD0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003A6")]
			[Address(RVA = "0x2116A0", Offset = "0x210AA0", VA = "0x102116A0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of child relations for this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataRelationCollection" /> that contains the child relations for the table. An empty collection is returned if no <see cref="T:System.Data.DataRelation" /> objects exist.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000099")]
		public DataRelationCollection ChildRelations
		{
			[Token(Token = "0x60003A7")]
			[Address(RVA = "0x2DE120", Offset = "0x2DD520", VA = "0x102DE120")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of columns that belong to this table.</summary>
		/// <returns>A <see cref="T:System.Data.DataColumnCollection" /> that contains the collection of <see cref="T:System.Data.DataColumn" /> objects for the table. An empty collection is returned if no <see cref="T:System.Data.DataColumn" /> objects exist.</returns>
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009A")]
		public DataColumnCollection Columns
		{
			[Token(Token = "0x60003A8")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009B")]
		private CompareInfo CompareInfo
		{
			[Token(Token = "0x60003A9")]
			[Address(RVA = "0x2DE180", Offset = "0x2DD580", VA = "0x102DE180")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of constraints maintained by this table.</summary>
		/// <returns>A <see cref="T:System.Data.ConstraintCollection" /> that contains the collection of <see cref="T:System.Data.Constraint" /> objects for the table. An empty collection is returned if no <see cref="T:System.Data.Constraint" /> objects exist.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009C")]
		public ConstraintCollection Constraints
		{
			[Token(Token = "0x60003AA")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003AB")]
		[Address(RVA = "0x2D9D90", Offset = "0x2D9190", VA = "0x102D9D90")]
		private void ResetConstraints()
		{
		}

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which this table belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataSet" /> to which this table belongs.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009D")]
		public DataSet DataSet
		{
			[Token(Token = "0x60003AC")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003AD")]
		[Address(RVA = "0x2DC020", Offset = "0x2DB420", VA = "0x102DC020")]
		internal void SetDataSet(DataSet dataSet)
		{
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009E")]
		internal string DisplayExpressionInternal
		{
			[Token(Token = "0x60003AE")]
			[Address(RVA = "0x2DE1C0", Offset = "0x2DD5C0", VA = "0x102DE1C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00002E1C File Offset: 0x0000101C
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700009F")]
		internal bool EnforceConstraints
		{
			[Token(Token = "0x60003AF")]
			[Address(RVA = "0x2DE270", Offset = "0x2DD670", VA = "0x102DE270")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003B0")]
			[Address(RVA = "0x2DED10", Offset = "0x2DE110", VA = "0x102DED10")]
			set
			{
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00002E34 File Offset: 0x00001034
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000A0")]
		internal bool SuspendEnforceConstraints
		{
			[Token(Token = "0x60003B1")]
			[Address(RVA = "0x2DEB80", Offset = "0x2DDF80", VA = "0x102DEB80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003B2")]
			[Address(RVA = "0x2DF930", Offset = "0x2DED30", VA = "0x102DF930")]
			set
			{
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003B3")]
		[Address(RVA = "0x2D21A0", Offset = "0x2D15A0", VA = "0x102D21A0")]
		internal void EnableConstraints()
		{
		}

		/// <summary>Gets the collection of customized user information.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> that contains custom user information.</returns>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A1")]
		public PropertyCollection ExtendedProperties
		{
			[Token(Token = "0x60003B4")]
			[Address(RVA = "0x2DE2A0", Offset = "0x2DD6A0", VA = "0x102DE2A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A2")]
		internal IFormatProvider FormatProvider
		{
			[Token(Token = "0x60003B5")]
			[Address(RVA = "0x2DE2F0", Offset = "0x2DD6F0", VA = "0x102DE2F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the locale information used to compare strings within the table.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> that contains data about the user's machine locale. The default is the <see cref="T:System.Data.DataSet" /> object's <see cref="T:System.Globalization.CultureInfo" /> (returned by the <see cref="P:System.Data.DataSet.Locale" /> property) to which the <see cref="T:System.Data.DataTable" /> belongs; if the table doesn't belong to a <see cref="T:System.Data.DataSet" />, the default is the current system <see cref="T:System.Globalization.CultureInfo" />.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000A3")]
		public CultureInfo Locale
		{
			[Token(Token = "0x60003B6")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003B7")]
			[Address(RVA = "0x2DED50", Offset = "0x2DE150", VA = "0x102DED50")]
			set
			{
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002E4C File Offset: 0x0000104C
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x2DC130", Offset = "0x2DB530", VA = "0x102DC130")]
		internal bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes)
		{
			return default(bool);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002E64 File Offset: 0x00001064
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x2DD180", Offset = "0x2DC580", VA = "0x102DD180")]
		internal bool ShouldSerializeLocale()
		{
			return default(bool);
		}

		/// <summary>Gets or sets the initial starting size for this table.</summary>
		/// <returns>The initial starting size in rows of this table. The default is 50.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00002E7C File Offset: 0x0000107C
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000A4")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x40C60", Offset = "0x40060")]
		public int MinimumCapacity
		{
			[Token(Token = "0x60003BA")]
			[Address(RVA = "0x2DE4F0", Offset = "0x2DD8F0", VA = "0x102DE4F0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003BB")]
			[Address(RVA = "0x2DF180", Offset = "0x2DE580", VA = "0x102DF180")]
			set
			{
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00002E94 File Offset: 0x00001094
		[Token(Token = "0x170000A5")]
		internal int RecordCapacity
		{
			[Token(Token = "0x60003BC")]
			[Address(RVA = "0x2DE8B0", Offset = "0x2DDCB0", VA = "0x102DE8B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00002EAC File Offset: 0x000010AC
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000A6")]
		internal int ElementColumnCount
		{
			[Token(Token = "0x60003BD")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60003BE")]
			[Address(RVA = "0x2DECC0", Offset = "0x2DE0C0", VA = "0x102DECC0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of parent relations for this <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataRelationCollection" /> that contains the parent relations for the table. An empty collection is returned if no <see cref="T:System.Data.DataRelation" /> objects exist.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A7")]
		public DataRelationCollection ParentRelations
		{
			[Token(Token = "0x60003BF")]
			[Address(RVA = "0x2DE7F0", Offset = "0x2DDBF0", VA = "0x102DE7F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00002EC4 File Offset: 0x000010C4
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000A8")]
		internal bool MergingData
		{
			[Token(Token = "0x60003C0")]
			[Address(RVA = "0x2DE4C0", Offset = "0x2DD8C0", VA = "0x102DE4C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003C1")]
			[Address(RVA = "0x2DF140", Offset = "0x2DE540", VA = "0x102DF140")]
			set
			{
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A9")]
		internal DataRelation[] NestedParentRelations
		{
			[Token(Token = "0x60003C2")]
			[Address(RVA = "0x2DE5B0", Offset = "0x2DD9B0", VA = "0x102DE5B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00002EDC File Offset: 0x000010DC
		[Token(Token = "0x170000AA")]
		internal bool SchemaLoading
		{
			[Token(Token = "0x60003C3")]
			[Address(RVA = "0x2DE940", Offset = "0x2DDD40", VA = "0x102DE940")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x2CCED0", Offset = "0x2CC2D0", VA = "0x102CCED0")]
		internal void CacheNestedParent()
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x2D3840", Offset = "0x2D2C40", VA = "0x102D3840")]
		private DataRelation[] FindNestedParentRelations()
		{
			return null;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00002EF4 File Offset: 0x000010F4
		[Token(Token = "0x170000AB")]
		internal int NestedParentsCount
		{
			[Token(Token = "0x60003C6")]
			[Address(RVA = "0x2DE5C0", Offset = "0x2DD9C0", VA = "0x102DE5C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets an array of columns that function as primary keys for the data table.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects.</returns>
		/// <exception cref="T:System.Data.DataException">The key is a foreign key.</exception>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000AC")]
		[TypeConverter]
		public DataColumn[] PrimaryKey
		{
			[Token(Token = "0x60003C7")]
			[Address(RVA = "0x2DE850", Offset = "0x2DDC50", VA = "0x102DE850")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003C8")]
			[Address(RVA = "0x2DF4E0", Offset = "0x2DE8E0", VA = "0x102DF4E0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of rows that belong to this table.</summary>
		/// <returns>A <see cref="T:System.Data.DataRowCollection" /> that contains <see cref="T:System.Data.DataRow" /> objects; otherwise a null value if no <see cref="T:System.Data.DataRow" /> objects exist.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AD")]
		public DataRowCollection Rows
		{
			[Token(Token = "0x60003C9")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.DataTable" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <see langword="null" /> or empty string ("") is passed in and this table belongs to a collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The table belongs to a collection that already has a table with the same name. (Comparison is case-sensitive).</exception>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003CB RID: 971 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000AE")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x40FD0", Offset = "0x403D0")]
		public string TableName
		{
			[Token(Token = "0x60003CA")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003CB")]
			[Address(RVA = "0x2DF950", Offset = "0x2DED50", VA = "0x102DF950")]
			set
			{
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000AF")]
		internal string EncodedTableName
		{
			[Token(Token = "0x60003CC")]
			[Address(RVA = "0x2DE210", Offset = "0x2DD610", VA = "0x102DE210")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x2D3FA0", Offset = "0x2D33A0", VA = "0x102D3FA0")]
		private string GetInheritedNamespace(List<DataTable> visitedTables)
		{
			return null;
		}

		/// <summary>Gets or sets the namespace for the XML representation of the data stored in the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The namespace of the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003CF RID: 975 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B0")]
		public string Namespace
		{
			[Token(Token = "0x60003CE")]
			[Address(RVA = "0x2DE510", Offset = "0x2DD910", VA = "0x102DE510")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003CF")]
			[Address(RVA = "0x2DF1B0", Offset = "0x2DE5B0", VA = "0x102DF1B0")]
			set
			{
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00002F0C File Offset: 0x0000110C
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x2D5630", Offset = "0x2D4A30", VA = "0x102D5630")]
		internal bool IsNamespaceInherited()
		{
			return default(bool);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x2CCF80", Offset = "0x2CC380", VA = "0x102CCF80")]
		internal void CheckCascadingNamespaceConflict(string realNamespace)
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x2CD7D0", Offset = "0x2CCBD0", VA = "0x102CD7D0")]
		internal void CheckNamespaceValidityForNestedRelations(string realNamespace)
		{
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x2CD5A0", Offset = "0x2CC9A0", VA = "0x102CD5A0")]
		internal void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable)
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x2D1D40", Offset = "0x2D1140", VA = "0x102D1D40")]
		internal void DoRaiseNamespaceChange()
		{
		}

		/// <summary>Gets or sets the namespace for the XML representation of the data stored in the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The prefix of the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B1")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string Prefix
		{
			[Token(Token = "0x60003D5")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003D6")]
			[Address(RVA = "0x2DF3D0", Offset = "0x2DE7D0", VA = "0x102DF3D0")]
			set
			{
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B2")]
		internal DataColumn XmlText
		{
			[Token(Token = "0x60003D7")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003D8")]
			[Address(RVA = "0x2DFD50", Offset = "0x2DF150", VA = "0x102DFD50")]
			set
			{
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00002F24 File Offset: 0x00001124
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B3")]
		internal decimal MaxOccurs
		{
			[Token(Token = "0x60003D9")]
			[Address(RVA = "0x2DE4A0", Offset = "0x2DD8A0", VA = "0x102DE4A0")]
			get
			{
				return 0m;
			}
			[Token(Token = "0x60003DA")]
			[Address(RVA = "0x2DF120", Offset = "0x2DE520", VA = "0x102DF120")]
			set
			{
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00002F3C File Offset: 0x0000113C
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B4")]
		internal decimal MinOccurs
		{
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x2DE4D0", Offset = "0x2DD8D0", VA = "0x102DE4D0")]
			get
			{
				return 0m;
			}
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x2DF160", Offset = "0x2DE560", VA = "0x102DF160")]
			set
			{
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003DD")]
		[Address(RVA = "0x2DC0B0", Offset = "0x2DB4B0", VA = "0x102DC0B0")]
		internal void SetKeyValues(DataKey key, object[] keyValues, int record)
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003DE")]
		[Address(RVA = "0x2D3700", Offset = "0x2D2B00", VA = "0x102D3700")]
		internal DataRow FindByIndex(Index ndx, object[] key)
		{
			return null;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x2D3780", Offset = "0x2D2B80", VA = "0x102D3780")]
		internal DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx)
		{
			return null;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003E0")]
		[Address(RVA = "0x2DC5B0", Offset = "0x2DB9B0", VA = "0x102DC5B0")]
		private void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action)
		{
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x2D56A0", Offset = "0x2D4AA0", VA = "0x102D56A0")]
		internal DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch)
		{
			return null;
		}

		/// <summary>Creates a new instance of <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The new expression.</returns>
		// Token: 0x060003E2 RID: 994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x2CF9A0", Offset = "0x2CEDA0", VA = "0x102CF9A0", Slot = "15")]
		protected virtual DataTable CreateInstance()
		{
			return null;
		}

		/// <summary>Clones the structure of the <see cref="T:System.Data.DataTable" />, including all <see cref="T:System.Data.DataTable" /> schemas and constraints.</summary>
		/// <returns>A new <see cref="T:System.Data.DataTable" /> with the same schema as the current <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x060003E3 RID: 995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E3")]
		[Address(RVA = "0x2CEEE0", Offset = "0x2CE2E0", VA = "0x102CEEE0", Slot = "16")]
		public virtual DataTable Clone()
		{
			return null;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E4")]
		[Address(RVA = "0x2CEF00", Offset = "0x2CE300", VA = "0x102CEF00")]
		internal DataTable Clone(DataSet cloneDS)
		{
			return null;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E5")]
		[Address(RVA = "0x2D49B0", Offset = "0x2D3DB0", VA = "0x102D49B0")]
		private DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable)
		{
			return null;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E6")]
		[Address(RVA = "0x2CE130", Offset = "0x2CD530", VA = "0x102CE130")]
		private DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap)
		{
			return null;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E7")]
		[Address(RVA = "0x2CE4E0", Offset = "0x2CD8E0", VA = "0x102CE4E0")]
		private DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns)
		{
			return null;
		}

		/// <summary>Gets or sets an <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B5")]
		public override ISite Site
		{
			[Token(Token = "0x60003E8")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003E9")]
		[Address(RVA = "0x2CCC70", Offset = "0x2CC070", VA = "0x102CCC70")]
		internal void AddRow(DataRow row, int proposedID)
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003EA")]
		[Address(RVA = "0x2D4D30", Offset = "0x2D4130", VA = "0x102D4D30")]
		internal void InsertRow(DataRow row, int proposedID, int pos)
		{
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003EB")]
		[Address(RVA = "0x2D5160", Offset = "0x2D4560", VA = "0x102D5160")]
		internal void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent)
		{
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003EC")]
		[Address(RVA = "0x2CDA90", Offset = "0x2CCE90", VA = "0x102CDA90")]
		internal void CheckNotModifying(DataRow row)
		{
		}

		/// <summary>Clears the <see cref="T:System.Data.DataTable" /> of all data.</summary>
		// Token: 0x060003ED RID: 1005 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003ED")]
		[Address(RVA = "0x2CDAC0", Offset = "0x2CCEC0", VA = "0x102CDAC0")]
		public void Clear()
		{
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x2CDAE0", Offset = "0x2CCEE0", VA = "0x102CDAE0")]
		internal void Clear(bool clearAll)
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x2CCEF0", Offset = "0x2CC2F0", VA = "0x102CCEF0")]
		internal void CascadeAll(DataRow row, DataRowAction action)
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x2CF0C0", Offset = "0x2CE4C0", VA = "0x102CF0C0")]
		internal void CommitRow(DataRow row)
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00002F54 File Offset: 0x00001154
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x2CF2F0", Offset = "0x2CE6F0", VA = "0x102CF2F0")]
		internal int Compare(string s1, string s2)
		{
			return 0;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002F6C File Offset: 0x0000116C
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x2CF1D0", Offset = "0x2CE5D0", VA = "0x102CF1D0")]
		internal int Compare(string s1, string s2, CompareInfo comparer)
		{
			return 0;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00002F84 File Offset: 0x00001184
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x2D4BC0", Offset = "0x2D3FC0", VA = "0x102D4BC0")]
		internal int IndexOf(string s1, string s2)
		{
			return 0;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002F9C File Offset: 0x0000119C
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x2D5640", Offset = "0x2D4A40", VA = "0x102D5640")]
		internal bool IsSuffix(string s1, string s2)
		{
			return default(bool);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x2CFF70", Offset = "0x2CF370", VA = "0x102CFF70")]
		internal void DeleteRow(DataRow row)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x2D3AE0", Offset = "0x2D2EE0", VA = "0x102D3AE0")]
		internal string FormatSortString(IndexField[] indexDesc)
		{
			return null;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x2D3BE0", Offset = "0x2D2FE0", VA = "0x102D3BE0")]
		internal void FreeRecord(ref int record)
		{
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x2D3F70", Offset = "0x2D3370", VA = "0x102D3F70")]
		internal Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter)
		{
			return null;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x2D3DC0", Offset = "0x2D31C0", VA = "0x102D3DC0")]
		internal Index GetIndex(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter)
		{
			return null;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x2D4190", Offset = "0x2D3590", VA = "0x102D4190")]
		internal List<DataViewListener> GetListeners()
		{
			return null;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00002FB4 File Offset: 0x000011B4
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x2D48E0", Offset = "0x2D3CE0", VA = "0x102D48E0")]
		internal int GetSpecialHashCode(string name)
		{
			return 0;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x2D4D50", Offset = "0x2D4150", VA = "0x102D4D50")]
		internal void InsertRow(DataRow row, long proposedID)
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00002FCC File Offset: 0x000011CC
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x2D5DD0", Offset = "0x2D51D0", VA = "0x102D5DD0")]
		internal int NewRecord()
		{
			return 0;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00002FE4 File Offset: 0x000011E4
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x2D61F0", Offset = "0x2D55F0", VA = "0x102D61F0")]
		internal int NewUninitializedRecord()
		{
			return 0;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00002FFC File Offset: 0x000011FC
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x2D5DF0", Offset = "0x2D51F0", VA = "0x102D5DF0")]
		internal int NewRecord(int sourceRecord)
		{
			return 0;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000400")]
		[Address(RVA = "0x2D5D70", Offset = "0x2D5170", VA = "0x102D5D70")]
		internal DataRow NewEmptyRow()
		{
			return null;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x2D6220", Offset = "0x2D5620", VA = "0x102D6220")]
		private DataRow NewUninitializedRow()
		{
			return null;
		}

		/// <summary>Creates a new <see cref="T:System.Data.DataRow" /> with the same schema as the table.</summary>
		/// <returns>A <see cref="T:System.Data.DataRow" /> with the same schema as the <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x06000402 RID: 1026 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000402")]
		[Address(RVA = "0x2D6110", Offset = "0x2D5510", VA = "0x102D6110")]
		public DataRow NewRow()
		{
			return null;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x2CF750", Offset = "0x2CEB50", VA = "0x102CF750")]
		internal DataRow CreateEmptyRow()
		{
			return null;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x2D5FD0", Offset = "0x2D53D0", VA = "0x102D5FD0")]
		private void NewRowCreated(DataRow row)
		{
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x2D6080", Offset = "0x2D5480", VA = "0x102D6080")]
		internal DataRow NewRow(int record)
		{
			return null;
		}

		/// <summary>Creates a new row from an existing row.</summary>
		/// <param name="builder">A <see cref="T:System.Data.DataRowBuilder" /> object.</param>
		/// <returns>A <see cref="T:System.Data.DataRow" /> derived class.</returns>
		// Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x2D6030", Offset = "0x2D5430", VA = "0x102D6030", Slot = "17")]
		protected virtual DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return null;
		}

		/// <summary>Gets the row type.</summary>
		/// <returns>The type of the <see cref="T:System.Data.DataRow" />.</returns>
		// Token: 0x06000407 RID: 1031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000407")]
		[Address(RVA = "0x2D4740", Offset = "0x2D3B40", VA = "0x102D4740", Slot = "18")]
		protected virtual Type GetRowType()
		{
			return null;
		}

		/// <summary>Returns an array of <see cref="T:System.Data.DataRow" />.</summary>
		/// <param name="size">A <see cref="T:System.Int32" /> value that describes the size of the array.</param>
		/// <returns>The new array.</returns>
		// Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000408")]
		[Address(RVA = "0x2D5EC0", Offset = "0x2D52C0", VA = "0x102D5EC0")]
		protected internal DataRow[] NewRowArray(int size)
		{
			return null;
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00003014 File Offset: 0x00001214
		[Token(Token = "0x170000B6")]
		internal bool NeedColumnChangeEvents
		{
			[Token(Token = "0x6000409")]
			[Address(RVA = "0x2DE570", Offset = "0x2DD970", VA = "0x102DE570")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.ColumnChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataColumnChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x0600040A RID: 1034 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x2D62F0", Offset = "0x2D56F0", VA = "0x102D62F0", Slot = "19")]
		protected internal virtual void OnColumnChanging(DataColumnChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.ColumnChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataColumnChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x0600040B RID: 1035 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600040B")]
		[Address(RVA = "0x2D6250", Offset = "0x2D5650", VA = "0x102D6250", Slot = "20")]
		protected internal virtual void OnColumnChanged(DataColumnChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> event.</summary>
		/// <param name="pcevent">A <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x0600040C RID: 1036 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600040C")]
		[Address(RVA = "0x2D6390", Offset = "0x2D5790", VA = "0x102D6390", Slot = "21")]
		protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600040D")]
		[Address(RVA = "0x2D6430", Offset = "0x2D5830", VA = "0x102D6430")]
		internal void OnRemoveColumnInternal(DataColumn column)
		{
		}

		/// <summary>Notifies the <see cref="T:System.Data.DataTable" /> that a <see cref="T:System.Data.DataColumn" /> is being removed.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> being removed.</param>
		// Token: 0x0600040E RID: 1038 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		protected virtual void OnRemoveColumn(DataColumn column)
		{
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x2D6450", Offset = "0x2D5850", VA = "0x102D6450")]
		private DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			return null;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x2D6580", Offset = "0x2D5980", VA = "0x102D6580")]
		private DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			return null;
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000411 RID: 1041 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x2D64E0", Offset = "0x2D58E0", VA = "0x102D64E0", Slot = "23")]
		protected virtual void OnRowChanged(DataRowChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000412 RID: 1042 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x2D6610", Offset = "0x2D5A10", VA = "0x102D6610", Slot = "24")]
		protected virtual void OnRowChanging(DataRowChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowDeleting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000413 RID: 1043 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x2D6750", Offset = "0x2D5B50", VA = "0x102D6750", Slot = "25")]
		protected virtual void OnRowDeleting(DataRowChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.RowDeleted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataRowChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x06000414 RID: 1044 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x2D66B0", Offset = "0x2D5AB0", VA = "0x102D66B0", Slot = "26")]
		protected virtual void OnRowDeleted(DataRowChangeEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableCleared" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableClearEventArgs" /> that contains the event data.</param>
		// Token: 0x06000415 RID: 1045 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000415")]
		[Address(RVA = "0x2D67F0", Offset = "0x2D5BF0", VA = "0x102D67F0", Slot = "27")]
		protected virtual void OnTableCleared(DataTableClearEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableClearing" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableClearEventArgs" /> that contains the event data.</param>
		// Token: 0x06000416 RID: 1046 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x2D6890", Offset = "0x2D5C90", VA = "0x102D6890", Slot = "28")]
		protected virtual void OnTableClearing(DataTableClearEventArgs e)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataTable.TableNewRow" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Data.DataTableNewRowEventArgs" /> that contains the event data.</param>
		// Token: 0x06000417 RID: 1047 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x2D6930", Offset = "0x2D5D30", VA = "0x102D6930", Slot = "29")]
		protected virtual void OnTableNewRow(DataTableNewRowEventArgs e)
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x2D69D0", Offset = "0x2D5DD0", VA = "0x102D69D0")]
		internal IndexField[] ParseSortString(string sortString)
		{
			return null;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000419")]
		[Address(RVA = "0x2D6C50", Offset = "0x2D6050", VA = "0x102D6C50")]
		internal void RaisePropertyChanging(string name)
		{
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600041A")]
		[Address(RVA = "0x2D9460", Offset = "0x2D8860", VA = "0x102D9460")]
		internal void RecordChanged(int record)
		{
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600041B")]
		[Address(RVA = "0x2D95A0", Offset = "0x2D89A0", VA = "0x102D95A0")]
		internal void RecordChanged(int[] oldIndex, int[] newIndex)
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x2D9700", Offset = "0x2D8B00", VA = "0x102D9700")]
		internal void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState)
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600041D")]
		[Address(RVA = "0x2D9840", Offset = "0x2D8C40", VA = "0x102D9840")]
		internal void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2)
		{
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041E")]
		[Address(RVA = "0x2D9A50", Offset = "0x2D8E50", VA = "0x102D9A50")]
		internal int[] RemoveRecordFromIndexes(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041F")]
		[Address(RVA = "0x2D4C20", Offset = "0x2D4020", VA = "0x102D4C20")]
		internal int[] InsertRecordToIndexes(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000420")]
		[Address(RVA = "0x2DD190", Offset = "0x2DC590", VA = "0x102DD190")]
		internal void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, object newValue)
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000421")]
		[Address(RVA = "0x2D9BB0", Offset = "0x2D8FB0", VA = "0x102D9BB0")]
		internal void RemoveRow(DataRow row, bool check)
		{
		}

		/// <summary>Resets the <see cref="T:System.Data.DataTable" /> to its original state. Reset removes all data, indexes, relations, and columns of the table. If a DataSet includes a DataTable, the table will still be part of the DataSet after the table is reset.</summary>
		// Token: 0x06000422 RID: 1058 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000422")]
		[Address(RVA = "0x2D9F80", Offset = "0x2D9380", VA = "0x102D9F80", Slot = "30")]
		public virtual void Reset()
		{
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000423")]
		[Address(RVA = "0x2D9DC0", Offset = "0x2D91C0", VA = "0x102D9DC0")]
		internal void ResetIndexes()
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000424")]
		[Address(RVA = "0x2D9DE0", Offset = "0x2D91E0", VA = "0x102D9DE0")]
		internal void ResetInternalIndexes(DataColumn column)
		{
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000425")]
		[Address(RVA = "0x2DA530", Offset = "0x2D9930", VA = "0x102DA530")]
		internal void RollbackRow(DataRow row)
		{
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000426")]
		[Address(RVA = "0x2D6CB0", Offset = "0x2D60B0", VA = "0x102D6CB0")]
		private DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			return null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000427")]
		[Address(RVA = "0x2D6F20", Offset = "0x2D6320", VA = "0x102D6F20")]
		private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			return null;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000428")]
		[Address(RVA = "0x2D7180", Offset = "0x2D6580", VA = "0x102D7180")]
		private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent)
		{
			return null;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000429")]
		[Address(RVA = "0x2DCE50", Offset = "0x2DC250", VA = "0x102DCE50")]
		internal void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = DataRowAction.Change, bool isInMerge = false, bool fireEvent = true, bool suppressEnsurePropertyChanged = false)
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600042A")]
		[Address(RVA = "0x2DC630", Offset = "0x2DBA30", VA = "0x102DC630")]
		private void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600042B")]
		[Address(RVA = "0x2DCEC0", Offset = "0x2DC2C0", VA = "0x102DCEC0")]
		internal void SetOldRecord(DataRow row, int proposedRecord)
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600042C")]
		[Address(RVA = "0x2DA510", Offset = "0x2D9910", VA = "0x102DA510")]
		private void RestoreShadowIndexes()
		{
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600042D")]
		[Address(RVA = "0x2DD0E0", Offset = "0x2DC4E0", VA = "0x102DD0E0")]
		private void SetShadowIndexes()
		{
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600042E")]
		[Address(RVA = "0x2DD110", Offset = "0x2DC510", VA = "0x102DD110")]
		internal void ShadowIndexCopy()
		{
		}

		/// <summary>Gets the <see cref="P:System.Data.DataTable.TableName" /> and <see cref="P:System.Data.DataTable.DisplayExpression" />, if there is one as a concatenated string.</summary>
		/// <returns>A string consisting of the <see cref="P:System.Data.DataTable.TableName" /> and the <see cref="P:System.Data.DataTable.DisplayExpression" /> values.</returns>
		// Token: 0x0600042F RID: 1071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042F")]
		[Address(RVA = "0x2DD550", Offset = "0x2DC950", VA = "0x102DD550", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000302C File Offset: 0x0000122C
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x2DD600", Offset = "0x2DCA00", VA = "0x102DD600")]
		internal bool UpdatingCurrent(DataRow row, DataRowAction action)
		{
			return default(bool);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x2CCCB0", Offset = "0x2CC0B0", VA = "0x102CCCB0")]
		internal DataColumn AddUniqueKey(int position)
		{
			return null;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x2CCC90", Offset = "0x2CC090", VA = "0x102CCC90")]
		internal DataColumn AddUniqueKey()
		{
			return null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x2CCBF0", Offset = "0x2CBFF0", VA = "0x102CCBF0")]
		internal DataColumn AddForeignKey(DataColumn parentKey)
		{
			return null;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000434")]
		[Address(RVA = "0x2DD5E0", Offset = "0x2DC9E0", VA = "0x102DD5E0")]
		internal void UpdatePropertyDescriptorCollectionCache()
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x2D4260", Offset = "0x2D3660", VA = "0x102D4260")]
		internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000B7")]
		internal XmlQualifiedName TypeName
		{
			[Token(Token = "0x6000436")]
			[Address(RVA = "0x2DEB90", Offset = "0x2DDF90", VA = "0x102DEB90")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000437")]
			[Address(RVA = "0x2C1E40", Offset = "0x2C1240", VA = "0x102C1E40")]
			set
			{
			}
		}

		/// <summary>Merge the specified <see cref="T:System.Data.DataTable" /> with the current <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to be merged with the current <see cref="T:System.Data.DataTable" />.</param>
		// Token: 0x06000438 RID: 1080 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x2D5B60", Offset = "0x2D4F60", VA = "0x102D5B60")]
		public void Merge(DataTable table)
		{
		}

		/// <summary>Merge the specified <see cref="T:System.Data.DataTable" /> with the current <see langword="DataTable" />, indicating whether to preserve changes and how to handle missing schema in the current <see langword="DataTable" />.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to be merged with the current <see cref="T:System.Data.DataTable" />.</param>
		/// <param name="preserveChanges">
		///   <see langword="true" />, to preserve changes in the current <see cref="T:System.Data.DataTable" />; otherwise <see langword="false" />.</param>
		/// <param name="missingSchemaAction">One of the <see cref="T:System.Data.MissingSchemaAction" /> values.</param>
		// Token: 0x06000439 RID: 1081 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x2D5B80", Offset = "0x2D4F80", VA = "0x102D5B80")]
		public void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataTable" /> using the specified <see cref="T:System.Xml.XmlWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />. To save the data for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> used to write the document.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the contents of the current table and all its descendants. If <see langword="false" /> (the default value), write the data for the current table only.</param>
		// Token: 0x0600043A RID: 1082 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x2DD920", Offset = "0x2DCD20", VA = "0x102DD920")]
		public void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy)
		{
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00003044 File Offset: 0x00001244
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x2CD510", Offset = "0x2CC910", VA = "0x102CD510")]
		private bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy)
		{
			return default(bool);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0000305C File Offset: 0x0000125C
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x2CD1F0", Offset = "0x2CC5F0", VA = "0x102CD1F0")]
		private bool CheckForClosureOnExpressionTables(List<DataTable> tableList)
		{
			return default(bool);
		}

		/// <summary>Writes the current data structure of the <see cref="T:System.Data.DataTable" /> as an XML schema using the specified <see cref="T:System.Xml.XmlWriter" />. To save the schema for the table and all its descendants, set the <paramref name="writeHierarchy" /> parameter to <see langword="true" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> used to write the document.</param>
		/// <param name="writeHierarchy">If <see langword="true" />, write the schema of the current table and all its descendants. If <see langword="false" /> (the default value), write the schema for the current table only.</param>
		// Token: 0x0600043D RID: 1085 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x2DD630", Offset = "0x2DCA30", VA = "0x102DD630")]
		public void WriteXmlSchema(XmlWriter writer, bool writeHierarchy)
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x2DA200", Offset = "0x2D9600", VA = "0x102DA200")]
		private void RestoreConstraint(bool originalEnforceConstraint)
		{
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00003074 File Offset: 0x00001274
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x2D54B0", Offset = "0x2D48B0", VA = "0x102D54B0")]
		private bool IsEmptyXml(XmlReader reader)
		{
			return default(bool);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000308C File Offset: 0x0000128C
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x2D89F0", Offset = "0x2D7DF0", VA = "0x102D89F0")]
		internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving)
		{
			return XmlReadMode.Auto;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x2C65B0", Offset = "0x2C59B0", VA = "0x102C65B0")]
		internal void ReadEndElement(XmlReader reader)
		{
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x2D7310", Offset = "0x2D6710", VA = "0x102D7310")]
		internal void ReadXDRSchema(XmlReader reader)
		{
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000030A4 File Offset: 0x000012A4
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x2C6250", Offset = "0x2C5650", VA = "0x102C6250")]
		internal bool MoveToElement(XmlReader reader, int depth)
		{
			return default(bool);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x2D74A0", Offset = "0x2D68A0", VA = "0x102D74A0")]
		private void ReadXmlDiffgram(XmlReader reader)
		{
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x2D7370", Offset = "0x2D6770", VA = "0x102D7370")]
		internal void ReadXSDSchema(XmlReader reader, bool denyResolving)
		{
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x2D7C10", Offset = "0x2D7010", VA = "0x102D7C10")]
		internal void ReadXmlSchema(XmlReader reader, bool denyResolving)
		{
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000447")]
		[Address(RVA = "0x2CFD10", Offset = "0x2CF110", VA = "0x102CFD10")]
		private void CreateTableList(DataTable currentTable, List<DataTable> tableList)
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x2CFA20", Offset = "0x2CEE20", VA = "0x102CFA20")]
		private void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList)
		{
		}

		/// <summary>This method returns an <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance containing the Web Services Description Language (WSDL) that describes the <see cref="T:System.Data.DataTable" /> for Web Services.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instance.</returns>
		// Token: 0x06000449 RID: 1097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000449")]
		[Address(RVA = "0x2D3C10", Offset = "0x2D3010", VA = "0x102D3C10")]
		public static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet)
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x0600044A RID: 1098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044A")]
		[Address(RVA = "0x2DD460", Offset = "0x2DC860", VA = "0x102DD460", Slot = "11")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x0600044B RID: 1099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x2D4790", Offset = "0x2D3B90", VA = "0x102D4790", Slot = "31")]
		protected virtual XmlSchema GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="reader">An XmlReader.</param>
		// Token: 0x0600044C RID: 1100 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x2DD480", Offset = "0x2DC880", VA = "0x102DD480", Slot = "12")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">An XmlWriter.</param>
		// Token: 0x0600044D RID: 1101 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x2DD520", Offset = "0x2DC920", VA = "0x102DD520", Slot = "13")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Reads from an XML stream.</summary>
		/// <param name="reader">A <see cref="T:System.Xml.XmlReader" /> object.</param>
		// Token: 0x0600044E RID: 1102 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x2D89C0", Offset = "0x2D7DC0", VA = "0x102D89C0", Slot = "32")]
		protected virtual void ReadXmlSerializable(XmlReader reader)
		{
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		internal Hashtable RowDiffId
		{
			[Token(Token = "0x600044F")]
			[Address(RVA = "0x2DE8E0", Offset = "0x2DDCE0", VA = "0x102DE8E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000030BC File Offset: 0x000012BC
		[Token(Token = "0x170000B9")]
		internal int ObjectID
		{
			[Token(Token = "0x6000450")]
			[Address(RVA = "0x2DE7E0", Offset = "0x2DDBE0", VA = "0x102DE7E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x2CCB50", Offset = "0x2CBF50", VA = "0x102CCB50")]
		internal void AddDependentColumn(DataColumn expressionColumn)
		{
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x2D99E0", Offset = "0x2D8DE0", VA = "0x102D99E0")]
		internal void RemoveDependentColumn(DataColumn expressionColumn)
		{
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x2D2DC0", Offset = "0x2D21C0", VA = "0x102D2DC0")]
		internal void EvaluateExpressions()
		{
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000454")]
		[Address(RVA = "0x2D3260", Offset = "0x2D2660", VA = "0x102D3260")]
		internal void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows)
		{
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000455")]
		[Address(RVA = "0x2D3000", Offset = "0x2D2400", VA = "0x102D3000")]
		internal void EvaluateExpressions(DataColumn column)
		{
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x2D2590", Offset = "0x2D1990", VA = "0x102D2590")]
		internal void EvaluateDependentExpressions(DataColumn column)
		{
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x2D26D0", Offset = "0x2D1AD0", VA = "0x102D26D0")]
		internal void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows)
		{
		}

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D2")]
		private DataSet _dataSet;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000D3")]
		private DataView _defaultView;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000D4")]
		internal long _nextRowID;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000D5")]
		internal readonly DataRowCollection _rowCollection;

		// Token: 0x040000D6 RID: 214
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000D6")]
		internal readonly DataColumnCollection _columnCollection;

		// Token: 0x040000D7 RID: 215
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000D7")]
		private readonly ConstraintCollection _constraintCollection;

		// Token: 0x040000D8 RID: 216
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000D8")]
		private int _elementColumnCount;

		// Token: 0x040000D9 RID: 217
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D9")]
		internal DataRelationCollection _parentRelationsCollection;

		// Token: 0x040000DA RID: 218
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000DA")]
		internal DataRelationCollection _childRelationsCollection;

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000DB")]
		internal readonly RecordManager _recordManager;

		// Token: 0x040000DC RID: 220
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000DC")]
		internal readonly List<Index> _indexes;

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000DD")]
		private List<Index> _shadowIndexes;

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000DE")]
		private int _shadowCount;

		// Token: 0x040000DF RID: 223
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000DF")]
		internal PropertyCollection _extendedProperties;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000E0")]
		private string _tableName;

		// Token: 0x040000E1 RID: 225
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000E1")]
		internal string _tableNamespace;

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000E2")]
		private string _tablePrefix;

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000E3")]
		internal DataExpression _displayExpression;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000E4")]
		internal bool _fNestedInDataset;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40000E5")]
		private CultureInfo _culture;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40000E6")]
		private bool _cultureUserSet;

		// Token: 0x040000E7 RID: 231
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40000E7")]
		private CompareInfo _compareInfo;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40000E8")]
		private CompareOptions _compareFlags;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40000E9")]
		private IFormatProvider _formatProvider;

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40000EA")]
		private StringComparer _hashCodeProvider;

		// Token: 0x040000EB RID: 235
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40000EB")]
		private bool _caseSensitive;

		// Token: 0x040000EC RID: 236
		[FieldOffset(Offset = "0x79")]
		[Token(Token = "0x40000EC")]
		private bool _caseSensitiveUserSet;

		// Token: 0x040000ED RID: 237
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40000ED")]
		internal string _encodedTableName;

		// Token: 0x040000EE RID: 238
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40000EE")]
		internal DataColumn _xmlText;

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40000EF")]
		internal DataColumn _colUnique;

		// Token: 0x040000F0 RID: 240
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40000F0")]
		internal decimal _minOccurs;

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40000F1")]
		internal decimal _maxOccurs;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40000F2")]
		internal bool _repeatableElement;

		// Token: 0x040000F3 RID: 243
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40000F3")]
		private object _typeName;

		// Token: 0x040000F4 RID: 244
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40000F4")]
		internal UniqueConstraint _primaryKey;

		// Token: 0x040000F5 RID: 245
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40000F5")]
		internal IndexField[] _primaryIndex;

		// Token: 0x040000F6 RID: 246
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40000F6")]
		private DataColumn[] _delayedSetPrimaryKey;

		// Token: 0x040000F7 RID: 247
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x40000F7")]
		private Index _loadIndex;

		// Token: 0x040000F8 RID: 248
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40000F8")]
		private Index _loadIndexwithOriginalAdded;

		// Token: 0x040000F9 RID: 249
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40000F9")]
		private Index _loadIndexwithCurrentDeleted;

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40000FA")]
		private int _suspendIndexEvents;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x40000FB")]
		private bool _inDataLoad;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		private bool _schemaLoading;

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FD")]
		private bool _enforceConstraints;

		// Token: 0x040000FE RID: 254
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FE")]
		internal bool _suspendEnforceConstraints;

		/// <summary>Checks whether initialization is in progress. The initialization occurs at run time.</summary>
		// Token: 0x040000FF RID: 255
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FF")]
		protected internal bool fInitInProgress;

		// Token: 0x04000100 RID: 256
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000100")]
		private bool _inLoad;

		// Token: 0x04000101 RID: 257
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000101")]
		internal bool _fInLoadDiffgram;

		// Token: 0x04000102 RID: 258
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000102")]
		private byte _isTypedDataTable;

		// Token: 0x04000103 RID: 259
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000103")]
		private DataRow[] _emptyDataRowArray;

		// Token: 0x04000104 RID: 260
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000104")]
		private PropertyDescriptorCollection _propertyDescriptorCollectionCache;

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000105")]
		private DataRelation[] _nestedParentRelations;

		// Token: 0x04000106 RID: 262
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000106")]
		internal List<DataColumn> _dependentColumns;

		// Token: 0x04000107 RID: 263
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000107")]
		private bool _mergingData;

		// Token: 0x04000108 RID: 264
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000108")]
		private DataRowChangeEventHandler _onRowChangedDelegate;

		// Token: 0x04000109 RID: 265
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000109")]
		private DataRowChangeEventHandler _onRowChangingDelegate;

		// Token: 0x0400010A RID: 266
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010A")]
		private DataRowChangeEventHandler _onRowDeletingDelegate;

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010B")]
		private DataRowChangeEventHandler _onRowDeletedDelegate;

		// Token: 0x0400010C RID: 268
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010C")]
		private DataColumnChangeEventHandler _onColumnChangedDelegate;

		// Token: 0x0400010D RID: 269
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010D")]
		private DataColumnChangeEventHandler _onColumnChangingDelegate;

		// Token: 0x0400010E RID: 270
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010E")]
		private DataTableClearEventHandler _onTableClearingDelegate;

		// Token: 0x0400010F RID: 271
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400010F")]
		private DataTableClearEventHandler _onTableClearedDelegate;

		// Token: 0x04000110 RID: 272
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000110")]
		private DataTableNewRowEventHandler _onTableNewRowDelegate;

		// Token: 0x04000111 RID: 273
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000111")]
		private PropertyChangedEventHandler _onPropertyChangingDelegate;

		// Token: 0x04000112 RID: 274
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000112")]
		private readonly DataRowBuilder _rowBuilder;

		// Token: 0x04000113 RID: 275
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000113")]
		internal readonly List<DataView> _delayedViews;

		// Token: 0x04000114 RID: 276
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000114")]
		private readonly List<DataViewListener> _dataViewListeners;

		// Token: 0x04000115 RID: 277
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000115")]
		internal Hashtable _rowDiffId;

		// Token: 0x04000116 RID: 278
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000116")]
		internal readonly ReaderWriterLockSlim _indexesLock;

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000117")]
		internal int _ukColumnPositionForInference;

		// Token: 0x04000118 RID: 280
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000118")]
		private SerializationFormat _remotingFormat;

		// Token: 0x04000119 RID: 281
		[Token(Token = "0x4000119")]
		private static int s_objectTypeCount;

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400011A")]
		private readonly int _objectID;

		// Token: 0x0200003A RID: 58
		[Token(Token = "0x200003A")]
		internal struct RowDiffIdUsageSection
		{
			// Token: 0x06000458 RID: 1112 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000458")]
			[Address(RVA = "0x787320", Offset = "0x786720", VA = "0x10787320")]
			internal void Prepare(DataTable table)
			{
			}

			// Token: 0x0400011B RID: 283
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400011B")]
			private DataTable _targetTable;
		}

		// Token: 0x0200003B RID: 59
		[Token(Token = "0x200003B")]
		internal struct DSRowDiffIdUsageSection
		{
			// Token: 0x06000459 RID: 1113 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000459")]
			[Address(RVA = "0x76D120", Offset = "0x76C520", VA = "0x1076D120")]
			internal void Prepare(DataSet ds)
			{
			}

			// Token: 0x0400011C RID: 284
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400011C")]
			private DataSet _targetDS;
		}
	}
}
