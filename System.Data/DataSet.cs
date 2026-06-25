using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents an in-memory cache of data.</summary>
	// Token: 0x02000037 RID: 55
	[Token(Token = "0x2000037")]
	[XmlRoot]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x3F9A0", Offset = "0x3EDA0")]
	[Attribute(Name = "XmlRootAttribute", RVA = "0x3F9A0", Offset = "0x3EDA0")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x3F9A0", Offset = "0x3EDA0")]
	[Serializable]
	public class DataSet : MarshalByValueComponent, IXmlSerializable, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataSet" /> class.</summary>
		// Token: 0x06000334 RID: 820 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x2CBD30", Offset = "0x2CB130", VA = "0x102CBD30")]
		public DataSet()
		{
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Data.DataSet" /> class with the given name.</summary>
		/// <param name="dataSetName">The name of the <see cref="T:System.Data.DataSet" />.</param>
		// Token: 0x06000335 RID: 821 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x2CBEC0", Offset = "0x2CB2C0", VA = "0x102CBEC0")]
		public DataSet(string dataSetName)
		{
		}

		/// <summary>Gets or sets a <see cref="T:System.Data.SerializationFormat" /> for the <see cref="T:System.Data.DataSet" /> used during remoting.</summary>
		/// <returns>A <see cref="T:System.Data.SerializationFormat" /> object.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00002BDC File Offset: 0x00000DDC
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000084")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3FD50", Offset = "0x3F150")]
		public SerializationFormat RemotingFormat
		{
			[Token(Token = "0x6000336")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return SerializationFormat.Xml;
			}
			[Token(Token = "0x6000337")]
			[Address(RVA = "0x2CCA30", Offset = "0x2CBE30", VA = "0x102CCA30")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Data.SchemaSerializationMode" /> for a <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>A <see cref="T:System.Data.SchemaSerializationMode" /> for a <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00002BF4 File Offset: 0x00000DF4
		[Token(Token = "0x17000085")]
		public virtual SchemaSerializationMode SchemaSerializationMode
		{
			[Token(Token = "0x6000338")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "14")]
			get
			{
				return (SchemaSerializationMode)0;
			}
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Data.DataSet" /> class that has the given serialization information and context.</summary>
		/// <param name="info">The data needed to serialize or deserialize an object.</param>
		/// <param name="context">The source and destination of a given serialized stream.</param>
		// Token: 0x06000339 RID: 825 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x2CBBD0", Offset = "0x2CAFD0", VA = "0x102CBBD0")]
		protected DataSet(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataSet" /> class.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		/// <param name="ConstructSchema">The boolean value.</param>
		// Token: 0x0600033A RID: 826 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x2CBEE0", Offset = "0x2CB2E0", VA = "0x102CBEE0")]
		protected DataSet(SerializationInfo info, StreamingContext context, bool ConstructSchema)
		{
		}

		/// <summary>Populates a serialization information object with the data needed to serialize the <see cref="T:System.Data.DataSet" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized data associated with the <see cref="T:System.Data.DataSet" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the source and destination of the serialized stream associated with the <see cref="T:System.Data.DataSet" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600033B RID: 827 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x2C5880", Offset = "0x2C4C80", VA = "0x102C5880", Slot = "15")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Deserialize all of the tables data of the DataSet from the binary or XML stream.</summary>
		// Token: 0x0600033C RID: 828 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		protected virtual void InitializeDerivedDataSet()
		{
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x2C9AC0", Offset = "0x2C8EC0", VA = "0x102C9AC0")]
		private void SerializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat)
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x2C49D0", Offset = "0x2C3DD0", VA = "0x102C49D0")]
		internal void DeserializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode)
		{
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x2C4540", Offset = "0x2C3940", VA = "0x102C4540")]
		private void DeserializeDataSetSchema(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode)
		{
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x2C4260", Offset = "0x2C3660", VA = "0x102C4260")]
		private void DeserializeDataSetData(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat)
		{
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x2C99A0", Offset = "0x2C8DA0", VA = "0x102C99A0")]
		private void SerializeDataSetProperties(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x2C43C0", Offset = "0x2C37C0", VA = "0x102C43C0")]
		private void DeserializeDataSetProperties(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x2CA1C0", Offset = "0x2C95C0", VA = "0x102CA1C0")]
		private void SerializeRelations(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x2C4B30", Offset = "0x2C3F30", VA = "0x102C4B30")]
		private void DeserializeRelations(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x2C5660", Offset = "0x2C4A60", VA = "0x102C5660")]
		internal void FailedEnableConstraints()
		{
		}

		/// <summary>Gets or sets a value indicating whether string comparisons within <see cref="T:System.Data.DataTable" /> objects are case-sensitive.</summary>
		/// <returns>
		///   <see langword="true" /> if string comparisons are case-sensitive; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00002C0C File Offset: 0x00000E0C
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000086")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C540", Offset = "0x3B940")]
		public bool CaseSensitive
		{
			[Token(Token = "0x6000346")]
			[Address(RVA = "0x2CC040", Offset = "0x2CB440", VA = "0x102CC040")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000347")]
			[Address(RVA = "0x2CC0B0", Offset = "0x2CB4B0", VA = "0x102CC0B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether constraint rules are followed when attempting any update operation.</summary>
		/// <returns>
		///   <see langword="true" /> if rules are enforced; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Data.ConstraintException">One or more constraints cannot be enforced.</exception>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00002C24 File Offset: 0x00000E24
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000087")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C020", Offset = "0x3B420")]
		public bool EnforceConstraints
		{
			[Token(Token = "0x6000348")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000349")]
			[Address(RVA = "0x2CC3C0", Offset = "0x2CB7C0", VA = "0x102CC3C0")]
			set
			{
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x2AFEF0", Offset = "0x2AF2F0", VA = "0x102AFEF0")]
		internal void RestoreEnforceConstraints(bool value)
		{
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x2C5050", Offset = "0x2C4450", VA = "0x102C5050")]
		internal void EnableConstraints()
		{
		}

		/// <summary>Gets or sets the name of the current <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The name of the <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000088")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string DataSetName
		{
			[Token(Token = "0x600034C")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x600034D")]
			[Address(RVA = "0x2CC2C0", Offset = "0x2CB6C0", VA = "0x102CC2C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the namespace of the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The namespace of the <see cref="T:System.Data.DataSet" />.</returns>
		/// <exception cref="T:System.ArgumentException">The namespace already has data.</exception>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000089")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string Namespace
		{
			[Token(Token = "0x600034E")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
			[Token(Token = "0x600034F")]
			[Address(RVA = "0x2CC680", Offset = "0x2CBA80", VA = "0x102CC680")]
			set
			{
			}
		}

		/// <summary>Gets or sets an XML prefix that aliases the namespace of the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The XML prefix for the <see cref="T:System.Data.DataSet" /> namespace.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700008A")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string Prefix
		{
			[Token(Token = "0x6000350")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000351")]
			[Address(RVA = "0x2CC940", Offset = "0x2CBD40", VA = "0x102CC940")]
			set
			{
			}
		}

		/// <summary>Gets the collection of customized user information associated with the <see langword="DataSet" />.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> with all custom user information.</returns>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008B")]
		public PropertyCollection ExtendedProperties
		{
			[Token(Token = "0x6000352")]
			[Address(RVA = "0x2CC050", Offset = "0x2CB450", VA = "0x102CC050")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the locale information used to compare strings within the table.</summary>
		/// <returns>A <see cref="T:System.Globalization.CultureInfo" /> that contains data about the user's machine locale. The default is <see langword="null" />.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700008C")]
		public CultureInfo Locale
		{
			[Token(Token = "0x6000353")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000354")]
			[Address(RVA = "0x2CC510", Offset = "0x2CB910", VA = "0x102CC510")]
			set
			{
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000355")]
		[Address(RVA = "0x2CA570", Offset = "0x2C9970", VA = "0x102CA570")]
		internal void SetLocaleValue(CultureInfo value, bool userSet)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00002C3C File Offset: 0x00000E3C
		[Token(Token = "0x6000356")]
		[Address(RVA = "0x2B0DF0", Offset = "0x2B01F0", VA = "0x102B0DF0")]
		internal bool ShouldSerializeLocale()
		{
			return default(bool);
		}

		/// <summary>Gets or sets an <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.ISite" /> for the <see cref="T:System.Data.DataSet" />.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008D")]
		public override ISite Site
		{
			[Token(Token = "0x6000357")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of relations that link tables and allow navigation from parent tables to child tables.</summary>
		/// <returns>A <see cref="T:System.Data.DataRelationCollection" /> that contains a collection of <see cref="T:System.Data.DataRelation" /> objects. An empty collection is returned if no <see cref="T:System.Data.DataRelation" /> objects exist.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008E")]
		public DataRelationCollection Relations
		{
			[Token(Token = "0x6000358")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of tables contained in the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The <see cref="T:System.Data.DataTableCollection" /> contained by this <see cref="T:System.Data.DataSet" />. An empty collection is returned if no <see cref="T:System.Data.DataTable" /> objects exist.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008F")]
		public DataTableCollection Tables
		{
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Clears the <see cref="T:System.Data.DataSet" /> of any data by removing all rows in all tables.</summary>
		// Token: 0x0600035A RID: 858 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600035A")]
		[Address(RVA = "0x2C3480", Offset = "0x2C2880", VA = "0x102C3480")]
		public void Clear()
		{
		}

		/// <summary>Copies the structure of the <see cref="T:System.Data.DataSet" />, including all <see cref="T:System.Data.DataTable" /> schemas, relations, and constraints. Does not copy any data.</summary>
		/// <returns>A new <see cref="T:System.Data.DataSet" /> with the same schema as the current <see cref="T:System.Data.DataSet" />, but none of the data.</returns>
		// Token: 0x0600035B RID: 859 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x2C3640", Offset = "0x2C2A40", VA = "0x102C3640", Slot = "17")]
		public virtual DataSet Clone()
		{
			return null;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00002C54 File Offset: 0x00000E54
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x2C5530", Offset = "0x2C4930", VA = "0x102C5530")]
		internal int EstimatedXmlStringSize()
		{
			return 0;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035D")]
		[Address(RVA = "0x2C58A0", Offset = "0x2C4CA0", VA = "0x102C58A0")]
		internal string GetRemotingDiffGram(DataTable table)
		{
			return null;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600035E")]
		[Address(RVA = "0x2C5980", Offset = "0x2C4D80", VA = "0x102C5980")]
		internal string GetXmlSchemaForRemoting(DataTable table)
		{
			return null;
		}

		/// <summary>Reads the XML schema from the specified <see cref="T:System.Xml.XmlReader" /> into the <see cref="T:System.Data.DataSet" />.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> from which to read.</param>
		// Token: 0x0600035F RID: 863 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600035F")]
		[Address(RVA = "0x2C7680", Offset = "0x2C6A80", VA = "0x102C7680")]
		public void ReadXmlSchema(XmlReader reader)
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x2C76A0", Offset = "0x2C6AA0", VA = "0x102C76A0")]
		internal void ReadXmlSchema(XmlReader reader, bool denyResolving)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00002C6C File Offset: 0x00000E6C
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x2C6250", Offset = "0x2C5650", VA = "0x102C6250")]
		internal bool MoveToElement(XmlReader reader, int depth)
		{
			return default(bool);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x2C6310", Offset = "0x2C5710", VA = "0x102C6310")]
		private static void MoveToElement(XmlReader reader)
		{
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x2C65B0", Offset = "0x2C59B0", VA = "0x102C65B0")]
		internal void ReadEndElement(XmlReader reader)
		{
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x2C6770", Offset = "0x2C5B70", VA = "0x102C6770")]
		internal void ReadXSDSchema(XmlReader reader, bool denyResolving)
		{
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x2C6650", Offset = "0x2C5A50", VA = "0x102C6650")]
		internal void ReadXDRSchema(XmlReader reader)
		{
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x2CB840", Offset = "0x2CAC40", VA = "0x102CB840")]
		private void WriteXmlSchema(XmlWriter writer, SchemaFormat schemaFormat, Converter<Type, string> multipleTargetConverter)
		{
		}

		/// <summary>Reads XML schema and data into the <see cref="T:System.Data.DataSet" /> using the specified <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> from which to read.</param>
		/// <returns>The <see langword="XmlReadMode" /> used to read the data.</returns>
		// Token: 0x06000367 RID: 871 RVA: 0x00002C84 File Offset: 0x00000E84
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x2C7F90", Offset = "0x2C7390", VA = "0x102C7F90")]
		public XmlReadMode ReadXml(XmlReader reader)
		{
			return XmlReadMode.Auto;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00002C9C File Offset: 0x00000E9C
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x2C7FF0", Offset = "0x2C73F0", VA = "0x102C7FF0")]
		internal XmlReadMode ReadXml(XmlReader reader, bool denyResolving)
		{
			return XmlReadMode.Auto;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x2C5AC0", Offset = "0x2C4EC0", VA = "0x102C5AC0")]
		internal void InferSchema(XmlDocument xdoc, string[] excludedNamespaces, XmlReadMode mode)
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00002CB4 File Offset: 0x00000EB4
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x2C5D30", Offset = "0x2C5130", VA = "0x102C5D30")]
		private bool IsEmpty()
		{
			return default(bool);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x2C6980", Offset = "0x2C5D80", VA = "0x102C6980")]
		private void ReadXmlDiffgram(XmlReader reader)
		{
		}

		/// <summary>Reads XML schema and data into the <see cref="T:System.Data.DataSet" /> using the specified <see cref="T:System.Xml.XmlReader" /> and <see cref="T:System.Data.XmlReadMode" />.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> from which to read.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlReadMode" /> values.</param>
		/// <returns>The <see langword="XmlReadMode" /> used to read the data.</returns>
		// Token: 0x0600036C RID: 876 RVA: 0x00002CCC File Offset: 0x00000ECC
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x2C7FB0", Offset = "0x2C73B0", VA = "0x102C7FB0")]
		public XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode)
		{
			return XmlReadMode.Auto;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002CE4 File Offset: 0x00000EE4
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x2C8D40", Offset = "0x2C8140", VA = "0x102C8D40")]
		internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving)
		{
			return XmlReadMode.Auto;
		}

		/// <summary>Writes the current data, and optionally the schema, for the <see cref="T:System.Data.DataSet" /> using the specified <see cref="T:System.Xml.XmlWriter" /> and <see cref="T:System.Data.XmlWriteMode" />. To write the schema, set the value for the <paramref name="mode" /> parameter to <see langword="WriteSchema" />.</summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> with which to write.</param>
		/// <param name="mode">One of the <see cref="T:System.Data.XmlWriteMode" /> values.</param>
		// Token: 0x0600036E RID: 878 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x2CBA10", Offset = "0x2CAE10", VA = "0x102CBA10")]
		public void WriteXml(XmlWriter writer, XmlWriteMode mode)
		{
		}

		/// <summary>Merges a specified <see cref="T:System.Data.DataSet" /> and its schema into the current <see langword="DataSet" />.</summary>
		/// <param name="dataSet">The <see langword="DataSet" /> whose data and schema will be merged.</param>
		/// <exception cref="T:System.Data.ConstraintException">One or more constraints cannot be enabled.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dataSet" /> is <see langword="null" />.</exception>
		// Token: 0x0600036F RID: 879 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600036F")]
		[Address(RVA = "0x2C60F0", Offset = "0x2C54F0", VA = "0x102C60F0")]
		public void Merge(DataSet dataSet)
		{
		}

		/// <summary>Merges a specified <see cref="T:System.Data.DataSet" /> and its schema with the current <see langword="DataSet" />, preserving or discarding changes in the current <see langword="DataSet" /> and handling an incompatible schema according to the given arguments.</summary>
		/// <param name="dataSet">The <see langword="DataSet" /> whose data and schema will be merged.</param>
		/// <param name="preserveChanges">
		///   <see langword="true" /> to preserve changes in the current <see langword="DataSet" />; otherwise, <see langword="false" />.</param>
		/// <param name="missingSchemaAction">One of the <see cref="T:System.Data.MissingSchemaAction" /> values.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dataSet" /> is <see langword="null" />.</exception>
		// Token: 0x06000370 RID: 880 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x2C5F00", Offset = "0x2C5300", VA = "0x102C5F00")]
		public void Merge(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
		}

		/// <summary>Raises the <see cref="M:System.Data.DataSet.OnPropertyChanging(System.ComponentModel.PropertyChangedEventArgs)" /> event.</summary>
		/// <param name="pcevent">A <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x06000371 RID: 881 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x2C6440", Offset = "0x2C5840", VA = "0x102C6440", Slot = "18")]
		protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x2C63D0", Offset = "0x2C57D0", VA = "0x102C63D0")]
		internal void OnMergeFailed(MergeFailedEventArgs mfevent)
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x2C6490", Offset = "0x2C5890", VA = "0x102C6490")]
		internal void RaiseMergeFailed(DataTable table, string conflict, MissingSchemaAction missingSchemaAction)
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x2C63B0", Offset = "0x2C57B0", VA = "0x102C63B0")]
		internal void OnDataRowCreated(DataRow row)
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x2C6390", Offset = "0x2C5790", VA = "0x102C6390")]
		internal void OnClearFunctionCalled(DataTable table)
		{
		}

		/// <summary>Occurs when a <see cref="T:System.Data.DataTable" /> is removed from a <see cref="T:System.Data.DataSet" />.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> being removed.</param>
		// Token: 0x06000376 RID: 886 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		protected internal virtual void OnRemoveTable(DataTable table)
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x2C6460", Offset = "0x2C5860", VA = "0x102C6460")]
		internal void OnRemovedTable(DataTable table)
		{
		}

		/// <summary>Occurs when a <see cref="T:System.Data.DataRelation" /> object is removed from a <see cref="T:System.Data.DataTable" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> being removed.</param>
		// Token: 0x06000378 RID: 888 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "20")]
		protected virtual void OnRemoveRelation(DataRelation relation)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130")]
		internal void OnRemoveRelationHack(DataRelation relation)
		{
		}

		/// <summary>Sends a notification that the specified <see cref="T:System.Data.DataSet" /> property is about to change.</summary>
		/// <param name="name">The name of the property that is about to change.</param>
		// Token: 0x0600037A RID: 890 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x2C6550", Offset = "0x2C5950", VA = "0x102C6550")]
		protected internal void RaisePropertyChanging(string name)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x2CB180", Offset = "0x2CA580", VA = "0x102CB180")]
		internal DataTable[] TopLevelTables()
		{
			return null;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x2CAFB0", Offset = "0x2CA3B0", VA = "0x102CAFB0")]
		internal DataTable[] TopLevelTables(bool forSchema)
		{
			return null;
		}

		/// <summary>Clears all tables and removes all relations, foreign constraints, and tables from the <see cref="T:System.Data.DataSet" />. Subclasses should override <see cref="M:System.Data.DataSet.Reset" /> to restore a <see cref="T:System.Data.DataSet" /> to its original state.</summary>
		// Token: 0x0600037D RID: 893 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x2C9770", Offset = "0x2C8B70", VA = "0x102C9770", Slot = "21")]
		public virtual void Reset()
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002CFC File Offset: 0x00000EFC
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x2CB1A0", Offset = "0x2CA5A0", VA = "0x102CB1A0")]
		internal bool ValidateCaseConstraint()
		{
			return default(bool);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00002D14 File Offset: 0x00000F14
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x2CB4C0", Offset = "0x2CA8C0", VA = "0x102CB4C0")]
		internal bool ValidateLocaleConstraint()
		{
			return default(bool);
		}

		/// <summary>Ignores attributes and returns an empty DataSet.</summary>
		/// <param name="reader">The specified XML reader.</param>
		// Token: 0x06000380 RID: 896 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x2C7D50", Offset = "0x2C7150", VA = "0x102C7D50", Slot = "22")]
		protected virtual void ReadXmlSerializable(XmlReader reader)
		{
		}

		/// <summary>Gets a copy of <see cref="T:System.Xml.Schema.XmlSchemaSet" /> for the DataSet.</summary>
		/// <param name="schemaSet">The specified schema set.</param>
		/// <returns>A copy of <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000381 RID: 897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x2C56B0", Offset = "0x2C4AB0", VA = "0x102C56B0")]
		public static XmlSchemaComplexType GetDataSetSchema(XmlSchemaSet schemaSet)
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</returns>
		// Token: 0x06000382 RID: 898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x2CAD30", Offset = "0x2CA130", VA = "0x102CAD30", Slot = "10")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="reader">A <see cref="T:System.Xml.XmlReader" />.</param>
		// Token: 0x06000383 RID: 899 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x2CAE80", Offset = "0x2CA280", VA = "0x102CAE80", Slot = "11")]
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">A <see cref="T:System.Xml.XmlWriter" />.</param>
		// Token: 0x06000384 RID: 900 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x2CAF80", Offset = "0x2CA380", VA = "0x102CAF80", Slot = "12")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000386 RID: 902 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000090")]
		internal string MainTableName
		{
			[Token(Token = "0x6000385")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000386")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00002D2C File Offset: 0x00000F2C
		[Token(Token = "0x17000091")]
		internal int ObjectID
		{
			[Token(Token = "0x6000387")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B0")]
		private DataViewManager _defaultViewManager;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000B1")]
		private readonly DataTableCollection _tableCollection;

		// Token: 0x040000B2 RID: 178
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B2")]
		private readonly DataRelationCollection _relationCollection;

		// Token: 0x040000B3 RID: 179
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000B3")]
		internal PropertyCollection _extendedProperties;

		// Token: 0x040000B4 RID: 180
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B4")]
		private string _dataSetName;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000B5")]
		private string _datasetPrefix;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B6")]
		internal string _namespaceURI;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000B7")]
		private bool _enforceConstraints;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x40000B8")]
		private bool _caseSensitive;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000B9")]
		private CultureInfo _culture;

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000BA")]
		private bool _cultureUserSet;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0x35")]
		[Token(Token = "0x40000BB")]
		internal bool _fInReadXml;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x40000BC")]
		internal bool _fInLoadDiffgram;

		// Token: 0x040000BD RID: 189
		[FieldOffset(Offset = "0x37")]
		[Token(Token = "0x40000BD")]
		internal bool _fTopLevelTable;

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000BE")]
		internal bool _fInitInProgress;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x40000BF")]
		internal bool _fEnableCascading;

		// Token: 0x040000C0 RID: 192
		[FieldOffset(Offset = "0x3A")]
		[Token(Token = "0x40000C0")]
		internal bool _fIsSchemaLoading;

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C1")]
		internal string _mainTableName;

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C2")]
		private SerializationFormat _remotingFormat;

		// Token: 0x040000C3 RID: 195
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000C3")]
		private object _defaultViewManagerLock;

		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x40000C4")]
		private static int s_objectTypeCount;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000C5")]
		private readonly int _objectID;

		// Token: 0x040000C6 RID: 198
		[Token(Token = "0x40000C6")]
		private static XmlSchemaComplexType s_schemaTypeForWSDL;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40000C7")]
		internal bool _useDataSetSchemaOnly;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x4D")]
		[Token(Token = "0x40000C8")]
		internal bool _udtIsWrapped;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000C9")]
		[CompilerGenerated]
		private PropertyChangedEventHandler PropertyChanging;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000CA")]
		[CompilerGenerated]
		private MergeFailedEventHandler MergeFailed;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40000CB")]
		[CompilerGenerated]
		private DataRowCreatedEventHandler DataRowCreated;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40000CC")]
		[CompilerGenerated]
		private DataSetClearEventhandler ClearFunctionCalled;
	}
}
