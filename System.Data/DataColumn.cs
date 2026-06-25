using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the schema of a column in a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x3BD30", Offset = "0x3B130")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3BD30", Offset = "0x3B130")]
	public class DataColumn : MarshalByValueComponent
	{
		/// <summary>Initializes a new instance of a <see cref="T:System.Data.DataColumn" /> class as type string.</summary>
		// Token: 0x0600005F RID: 95 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x9654A0", Offset = "0x9648A0", VA = "0x109654A0")]
		public DataColumn()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataColumn" /> class using the specified name, data type, expression, and value that determines whether the column is an attribute.</summary>
		/// <param name="columnName">A string that represents the name of the column to be created. If set to <see langword="null" /> or an empty string (""), a default name will be specified when added to the columns collection.</param>
		/// <param name="dataType">A supported <see cref="P:System.Data.DataColumn.DataType" />.</param>
		/// <param name="expr">The expression used to create this column. For more information, see the <see cref="P:System.Data.DataColumn.Expression" /> property.</param>
		/// <param name="type">One of the <see cref="T:System.Data.MappingType" /> values.</param>
		/// <exception cref="T:System.ArgumentNullException">No <paramref name="dataType" /> was specified.</exception>
		// Token: 0x06000060 RID: 96 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x965510", Offset = "0x964910", VA = "0x10965510")]
		public DataColumn(string columnName, Type dataType, string expr, MappingType type)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x9653C0", Offset = "0x9647C0", VA = "0x109653C0")]
		private void UpdateColumnType(Type type, StorageType typeCode)
		{
		}

		/// <summary>Gets or sets a value that indicates whether null values are allowed in this column for rows that belong to the table.</summary>
		/// <returns>
		///   <see langword="true" /> if null values values are allowed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000221C File Offset: 0x0000041C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700000F")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C020", Offset = "0x3B420")]
		public bool AllowDBNull
		{
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000063")]
			[Address(RVA = "0x965E70", Offset = "0x965270", VA = "0x10965E70")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that indicates whether the column automatically increments the value of the column for new rows added to the table.</summary>
		/// <returns>
		///   <see langword="true" /> if the value of the column increments automatically; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The column is a computed column.</exception>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000010")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C070", Offset = "0x3B470")]
		public bool AutoIncrement
		{
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x965910", Offset = "0x964D10", VA = "0x10965910")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x966290", Offset = "0x965690", VA = "0x10966290")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000011")]
		internal object AutoIncrementCurrent
		{
			[Token(Token = "0x6000066")]
			[Address(RVA = "0x965840", Offset = "0x964C40", VA = "0x10965840")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x965FF0", Offset = "0x9653F0", VA = "0x10965FF0")]
			set
			{
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000012")]
		internal AutoIncrementValue AutoInc
		{
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x965780", Offset = "0x964B80", VA = "0x10965780")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the starting value for a column that has its <see cref="P:System.Data.DataColumn.AutoIncrement" /> property set to <see langword="true" />. The default is 0.</summary>
		/// <returns>The starting value for the <see cref="P:System.Data.DataColumn.AutoIncrement" /> feature.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000224C File Offset: 0x0000044C
		// (set) Token: 0x0600006A RID: 106 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000013")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C0F0", Offset = "0x3B4F0")]
		public long AutoIncrementSeed
		{
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x9658B0", Offset = "0x964CB0", VA = "0x109658B0")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x9660E0", Offset = "0x9654E0", VA = "0x109660E0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the increment used by a column with its <see cref="P:System.Data.DataColumn.AutoIncrement" /> property set to <see langword="true" />.</summary>
		/// <returns>The number by which the value of the column is automatically incremented. The default is 1.</returns>
		/// <exception cref="T:System.ArgumentException">The value set is zero.</exception>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002264 File Offset: 0x00000464
		// (set) Token: 0x0600006C RID: 108 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000014")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C110", Offset = "0x3B510")]
		public long AutoIncrementStep
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x9658E0", Offset = "0x964CE0", VA = "0x109658E0")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x9661C0", Offset = "0x9655C0", VA = "0x109661C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the caption for the column.</summary>
		/// <returns>The caption of the column. If not set, returns the <see cref="P:System.Data.DataColumn.ColumnName" /> value.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600006E RID: 110 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000015")]
		public string Caption
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x965930", Offset = "0x964D30", VA = "0x10965930")]
			get
			{
				return null;
			}
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x9663F0", Offset = "0x9657F0", VA = "0x109663F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the column in the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <returns>The name of the column.</returns>
		/// <exception cref="T:System.ArgumentException">The property is set to <see langword="null" /> or an empty string and the column belongs to a collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">A column with the same name already exists in the collection. The name comparison is not case sensitive.</exception>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000070 RID: 112 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000016")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C130", Offset = "0x3B530")]
		public string ColumnName
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x966670", Offset = "0x965A70", VA = "0x10966670")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		internal string EncodedColumnName
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x965A60", Offset = "0x964E60", VA = "0x10965A60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		internal IFormatProvider FormatProvider
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x965B90", Offset = "0x964F90", VA = "0x10965B90")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		internal CultureInfo Locale
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x965CF0", Offset = "0x9650F0", VA = "0x10965CF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x1700001A")]
		internal int ObjectID
		{
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x1AA070", Offset = "0x1A9470", VA = "0x101AA070")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets an XML prefix that aliases the namespace of the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>The XML prefix for the <see cref="T:System.Data.DataTable" /> namespace.</returns>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000076 RID: 118 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700001B")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string Prefix
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x1AAB40", Offset = "0x1A9F40", VA = "0x101AAB40")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000076")]
			[Address(RVA = "0x968300", Offset = "0x967700", VA = "0x10968300")]
			set
			{
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x9640A0", Offset = "0x9634A0", VA = "0x109640A0")]
		internal string GetColumnValueAsString(DataRow row, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x1700001C")]
		internal bool Computed
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x965950", Offset = "0x964D50", VA = "0x10965950")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001D")]
		internal DataExpression DataExpression
		{
			[Token(Token = "0x6000079")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the type of data stored in the column.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the column data type.</returns>
		/// <exception cref="T:System.ArgumentException">The column already has data stored.</exception>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700001E")]
		[TypeConverter]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C1F0", Offset = "0x3B5F0")]
		[TypeConverter(typeof(ColumnTypeConverter))]
		public Type DataType
		{
			[Token(Token = "0x600007A")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x600007B")]
			[Address(RVA = "0x9669A0", Offset = "0x965DA0", VA = "0x109669A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="DateTimeMode" /> for the column.</summary>
		/// <returns>The <see cref="T:System.Data.DataSetDateTime" /> for the specified column.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000022AC File Offset: 0x000004AC
		// (set) Token: 0x0600007D RID: 125 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700001F")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C300", Offset = "0x3B700")]
		public DataSetDateTime DateTimeMode
		{
			[Token(Token = "0x600007C")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return (DataSetDateTime)0;
			}
			[Token(Token = "0x600007D")]
			[Address(RVA = "0x9672D0", Offset = "0x9666D0", VA = "0x109672D0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the default value for the column when you are creating new rows.</summary>
		/// <returns>A value appropriate to the column's <see cref="P:System.Data.DataColumn.DataType" />.</returns>
		/// <exception cref="T:System.InvalidCastException">When you are adding a row, the default value is not an instance of the column's data type.</exception>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600007F RID: 127 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000020")]
		[TypeConverter]
		public object DefaultValue
		{
			[Token(Token = "0x600007E")]
			[Address(RVA = "0x965970", Offset = "0x964D70", VA = "0x10965970")]
			get
			{
				return null;
			}
			[Token(Token = "0x600007F")]
			[Address(RVA = "0x9673E0", Offset = "0x9667E0", VA = "0x109673E0")]
			set
			{
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x17000021")]
		internal bool DefaultValueIsNull
		{
			[Token(Token = "0x6000080")]
			[Address(RVA = "0x965960", Offset = "0x964D60", VA = "0x10965960")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the expression used to filter rows, calculate the values in a column, or create an aggregate column.</summary>
		/// <returns>An expression to calculate the value of a column, or create an aggregate column. The return type of an expression is determined by the <see cref="P:System.Data.DataColumn.DataType" /> of the column.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Data.DataColumn.AutoIncrement" /> or <see cref="P:System.Data.DataColumn.Unique" /> property is set to <see langword="true" />.</exception>
		/// <exception cref="T:System.FormatException">When you are using the CONVERT function, the expression evaluates to a string, but the string does not contain a representation that can be converted to the type parameter.</exception>
		/// <exception cref="T:System.InvalidCastException">When you are using the CONVERT function, the requested cast is not possible. See the Conversion function in the following section for detailed information about possible casts.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">When you use the SUBSTRING function, the start argument is out of range.  
		///  -Or-  
		///  When you use the SUBSTRING function, the length argument is out of range.</exception>
		/// <exception cref="T:System.Exception">When you use the LEN function or the TRIM function, the expression does not evaluate to a string. This includes expressions that evaluate to <see cref="T:System.Char" />.</exception>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000082 RID: 130 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000022")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C130", Offset = "0x3B530")]
		public string Expression
		{
			[Token(Token = "0x6000081")]
			[Address(RVA = "0x965AD0", Offset = "0x964ED0", VA = "0x10965AD0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000082")]
			[Address(RVA = "0x9676D0", Offset = "0x966AD0", VA = "0x109676D0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of custom user information associated with a <see cref="T:System.Data.DataColumn" />.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> of custom information.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000023")]
		public PropertyCollection ExtendedProperties
		{
			[Token(Token = "0x6000083")]
			[Address(RVA = "0x965B40", Offset = "0x964F40", VA = "0x10965B40")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000022DC File Offset: 0x000004DC
		[Token(Token = "0x17000024")]
		internal bool HasData
		{
			[Token(Token = "0x6000084")]
			[Address(RVA = "0x965C00", Offset = "0x965000", VA = "0x10965C00")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000022F4 File Offset: 0x000004F4
		[Token(Token = "0x17000025")]
		internal bool ImplementsINullable
		{
			[Token(Token = "0x6000085")]
			[Address(RVA = "0x965C20", Offset = "0x965020", VA = "0x10965C20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000230C File Offset: 0x0000050C
		[Token(Token = "0x17000026")]
		internal bool ImplementsIChangeTracking
		{
			[Token(Token = "0x6000086")]
			[Address(RVA = "0x965C10", Offset = "0x965010", VA = "0x10965C10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002324 File Offset: 0x00000524
		[Token(Token = "0x17000027")]
		internal bool ImplementsIRevertibleChangeTracking
		{
			[Token(Token = "0x6000087")]
			[Address(RVA = "0x965C30", Offset = "0x965030", VA = "0x10965C30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000233C File Offset: 0x0000053C
		[Token(Token = "0x17000028")]
		internal bool IsValueType
		{
			[Token(Token = "0x6000088")]
			[Address(RVA = "0x965CA0", Offset = "0x9650A0", VA = "0x10965CA0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002354 File Offset: 0x00000554
		[Token(Token = "0x17000029")]
		internal bool IsSqlType
		{
			[Token(Token = "0x6000089")]
			[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x964FA0", Offset = "0x9643A0", VA = "0x10964FA0")]
		private void SetMaxLengthSimpleType()
		{
		}

		/// <summary>Gets or sets the maximum length of a text column.</summary>
		/// <returns>The maximum length of the column in characters. If the column has no maximum length, the value is -1 (default).</returns>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600008B RID: 139 RVA: 0x0000236C File Offset: 0x0000056C
		// (set) Token: 0x0600008C RID: 140 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700002A")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C480", Offset = "0x3B880")]
		public int MaxLength
		{
			[Token(Token = "0x600008B")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600008C")]
			[Address(RVA = "0x967EE0", Offset = "0x9672E0", VA = "0x10967EE0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the namespace of the <see cref="T:System.Data.DataColumn" />.</summary>
		/// <returns>The namespace of the <see cref="T:System.Data.DataColumn" />.</returns>
		/// <exception cref="T:System.ArgumentException">The namespace already has data.</exception>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700002B")]
		public string Namespace
		{
			[Token(Token = "0x600008D")]
			[Address(RVA = "0x965D50", Offset = "0x965150", VA = "0x10965D50")]
			get
			{
				return null;
			}
			[Token(Token = "0x600008E")]
			[Address(RVA = "0x968220", Offset = "0x967620", VA = "0x10968220")]
			set
			{
			}
		}

		/// <summary>Gets the (zero-based) position of the column in the <see cref="T:System.Data.DataColumnCollection" /> collection.</summary>
		/// <returns>The position of the column. Gets -1 if the column is not a member of a collection.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002384 File Offset: 0x00000584
		[Token(Token = "0x1700002C")]
		public int Ordinal
		{
			[Token(Token = "0x600008F")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x965040", Offset = "0x964440", VA = "0x10965040")]
		internal void SetOrdinalInternal(int ordinal)
		{
		}

		/// <summary>Gets or sets a value that indicates whether the column allows for changes as soon as a row has been added to the table.</summary>
		/// <returns>
		///   <see langword="true" /> if the column is read only; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The property is set to <see langword="false" /> on a computed column.</exception>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700002D")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C540", Offset = "0x3B940")]
		public bool ReadOnly
		{
			[Token(Token = "0x6000091")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000092")]
			[Address(RVA = "0x968410", Offset = "0x967810", VA = "0x10968410")]
			set
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002E")]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x20920", Offset = "0x1FD20")]
		private Index SortIndex
		{
			[Token(Token = "0x6000093")]
			[Address(RVA = "0x965DB0", Offset = "0x9651B0", VA = "0x10965DB0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> to which the column belongs to.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> that the <see cref="T:System.Data.DataColumn" /> belongs to.</returns>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002F")]
		public DataTable Table
		{
			[Token(Token = "0x6000094")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x965180", Offset = "0x964580", VA = "0x10965180")]
		internal void SetTable(DataTable table)
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x964170", Offset = "0x963570", VA = "0x10964170")]
		private DataRow GetDataRow(int index)
		{
			return null;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000098 RID: 152 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000030")]
		internal object Item
		{
			[Token(Token = "0x6000097")]
			[Address(RVA = "0x965CC0", Offset = "0x9650C0", VA = "0x10965CC0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000098")]
			[Address(RVA = "0x967D20", Offset = "0x967120", VA = "0x10967D20")]
			set
			{
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x9644A0", Offset = "0x9638A0", VA = "0x109644A0")]
		internal void InitializeRecord(int record)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x965230", Offset = "0x964630", VA = "0x10965230")]
		internal void SetValue(int record, object value)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x963FC0", Offset = "0x9633C0", VA = "0x10963FC0")]
		internal void FreeRecord(int record)
		{
		}

		/// <summary>Gets or sets a value that indicates whether the values in each row of the column must be unique.</summary>
		/// <returns>
		///   <see langword="true" /> if the value must be unique; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The column is a calculated column.</exception>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000031")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C650", Offset = "0x3BA50")]
		public bool Unique
		{
			[Token(Token = "0x600009C")]
			[Address(RVA = "0x34AE80", Offset = "0x34A280", VA = "0x1034AE80")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600009D")]
			[Address(RVA = "0x9684F0", Offset = "0x9678F0", VA = "0x109684F0")]
			set
			{
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x34AF40", Offset = "0x34A340", VA = "0x1034AF40")]
		internal void InternalUnique(bool value)
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000032")]
		internal string XmlDataType
		{
			[Token(Token = "0x600009F")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60000A0")]
			[Address(RVA = "0x1A9110", Offset = "0x1A8510", VA = "0x101A9110")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000033")]
		internal SimpleType SimpleType
		{
			[Token(Token = "0x60000A1")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000A2")]
			[Address(RVA = "0x9684B0", Offset = "0x9678B0", VA = "0x109684B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.MappingType" /> of the column.</summary>
		/// <returns>One of the <see cref="T:System.Data.MappingType" /> values.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000034")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C6F0", Offset = "0x3BAF0")]
		public virtual MappingType ColumnMapping
		{
			[Token(Token = "0x60000A3")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "10")]
			get
			{
				return (MappingType)0;
			}
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0x966460", Offset = "0x965860", VA = "0x10966460", Slot = "11")]
			set
			{
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x963110", Offset = "0x962510", VA = "0x10963110")]
		internal void CheckColumnConstraint(DataRow row, DataRowAction action)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000023E4 File Offset: 0x000005E4
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x9632D0", Offset = "0x9626D0", VA = "0x109632D0")]
		internal bool CheckMaxLength()
		{
			return default(bool);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x963240", Offset = "0x962640", VA = "0x10963240")]
		internal void CheckMaxLength(DataRow dr)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x060000A8 RID: 168 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x963520", Offset = "0x962920", VA = "0x10963520")]
		protected internal void CheckNotAllowNull()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x963770", Offset = "0x962B70", VA = "0x10963770")]
		internal void CheckNullable(DataRow row)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x060000AA RID: 170 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x963800", Offset = "0x962C00", VA = "0x10963800")]
		protected void CheckUnique()
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000023FC File Offset: 0x000005FC
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x963E00", Offset = "0x963200", VA = "0x10963E00")]
		internal int Compare(int record1, int record2)
		{
			return 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002414 File Offset: 0x00000614
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x963C30", Offset = "0x963030", VA = "0x10963C30")]
		internal bool CompareValueTo(int record1, object value, bool checkType)
		{
			return default(bool);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000242C File Offset: 0x0000062C
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x963C00", Offset = "0x963000", VA = "0x10963C00")]
		internal int CompareValueTo(int record1, object value)
		{
			return 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x963EB0", Offset = "0x9632B0", VA = "0x10963EB0")]
		internal object ConvertValue(object value)
		{
			return null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x963F90", Offset = "0x963390", VA = "0x10963F90")]
		internal void Copy(int srcRecordNo, int dstRecordNo)
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x963870", Offset = "0x962C70", VA = "0x10963870")]
		internal DataColumn Clone()
		{
			return null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x964000", Offset = "0x963400", VA = "0x10964000")]
		internal object GetAggregateValue(int[] records, AggregateType kind)
		{
			return null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002444 File Offset: 0x00000644
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x9641D0", Offset = "0x9635D0", VA = "0x109641D0")]
		private int GetStringLength(int record)
		{
			return 0;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x964410", Offset = "0x963810", VA = "0x10964410")]
		internal void Init(int record)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000245C File Offset: 0x0000065C
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x964550", Offset = "0x963950", VA = "0x10964550")]
		internal static bool IsAutoIncrementType(Type dataType)
		{
			return default(bool);
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x17000035")]
		internal bool IsCustomType
		{
			[Token(Token = "0x60000B5")]
			[Address(RVA = "0x965C40", Offset = "0x965040", VA = "0x10965C40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x964D90", Offset = "0x964190", VA = "0x10964D90")]
		internal bool IsValueCustomTypeInstance(object value)
		{
			return default(bool);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x17000036")]
		internal bool ImplementsIXMLSerializable
		{
			[Token(Token = "0x60000B7")]
			[Address(RVA = "0x1DD410", Offset = "0x1DC810", VA = "0x101DD410")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x9647B0", Offset = "0x963BB0", VA = "0x109647B0")]
		internal bool IsInRelation()
		{
			return default(bool);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x9648F0", Offset = "0x963CF0", VA = "0x109648F0")]
		internal bool IsMaxLengthViolated()
		{
			return default(bool);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000024EC File Offset: 0x000006EC
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x964C70", Offset = "0x964070", VA = "0x10964C70")]
		internal bool IsNotAllowDBNullViolated()
		{
			return default(bool);
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="pcevent">Parameter reference.</param>
		// Token: 0x060000BB RID: 187 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x964E50", Offset = "0x964250", VA = "0x10964E50", Slot = "12")]
		protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="name">Parameter reference.</param>
		// Token: 0x060000BC RID: 188 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x964E80", Offset = "0x964280", VA = "0x10964E80")]
		protected internal void RaisePropertyChanging(string name)
		{
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x9644E0", Offset = "0x9638E0", VA = "0x109644E0")]
		private void InsureStorage()
		{
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x964F60", Offset = "0x964360", VA = "0x10964F60")]
		internal void SetCapacity(int capacity)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void OnSetDataSet()
		{
		}

		/// <summary>Gets the <see cref="P:System.Data.DataColumn.Expression" /> of the column, if one exists.</summary>
		/// <returns>The <see cref="P:System.Data.DataColumn.Expression" /> value, if the property is set; otherwise, the <see cref="P:System.Data.DataColumn.ColumnName" /> property.</returns>
		// Token: 0x060000C0 RID: 192 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x965370", Offset = "0x964770", VA = "0x10965370", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x963EE0", Offset = "0x9632E0", VA = "0x10963EE0")]
		internal object ConvertXmlToObject(string s)
		{
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x963F20", Offset = "0x963320", VA = "0x10963F20")]
		internal object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			return null;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x963E30", Offset = "0x963230", VA = "0x10963E30")]
		internal string ConvertObjectToXml(object value)
		{
			return null;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x963E70", Offset = "0x963270", VA = "0x10963E70")]
		internal void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x9641A0", Offset = "0x9635A0", VA = "0x109641A0")]
		internal object GetEmptyColumnStore(int recordCount)
		{
			return null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x963F60", Offset = "0x963360", VA = "0x10963F60")]
		internal void CopyValueIntoStore(int record, object store, BitArray nullbits, int storeIndex)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x965150", Offset = "0x964550", VA = "0x10965150")]
		internal void SetStorage(object store, BitArray nullbits)
		{
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x963080", Offset = "0x962480", VA = "0x10963080")]
		internal void AddDependentColumn(DataColumn expressionColumn)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x964EE0", Offset = "0x9642E0", VA = "0x10964EE0")]
		internal void RemoveDependentColumn(DataColumn expressionColumn)
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x964200", Offset = "0x963600", VA = "0x10964200")]
		internal void HandleDependentColumnList(DataExpression oldExpression, DataExpression newExpression)
		{
		}

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000022")]
		private bool _allowNull;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000023")]
		private string _caption;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000024")]
		private string _columnName;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000025")]
		private Type _dataType;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000026")]
		private StorageType _storageType;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000027")]
		internal object _defaultValue;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000028")]
		private DataSetDateTime _dateTimeMode;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000029")]
		private DataExpression _expression;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400002A")]
		private int _maxLength;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400002B")]
		private int _ordinal;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400002C")]
		private bool _readOnly;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400002D")]
		internal Index _sortIndex;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400002E")]
		internal DataTable _table;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400002F")]
		private bool _unique;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000030")]
		internal MappingType _columnMapping;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000031")]
		internal int _hashCode;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000032")]
		internal int _errors;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000033")]
		private bool _isSqlType;

		// Token: 0x04000034 RID: 52
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x4000034")]
		private bool _implementsINullable;

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0x56")]
		[Token(Token = "0x4000035")]
		private bool _implementsIChangeTracking;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x57")]
		[Token(Token = "0x4000036")]
		private bool _implementsIRevertibleChangeTracking;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000037")]
		private bool _implementsIXMLSerializable;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x4000038")]
		private bool _defaultValueIsNull;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000039")]
		internal List<DataColumn> _dependentColumns;

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400003A")]
		internal PropertyCollection _extendedProperties;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400003B")]
		private DataStorage _storage;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400003C")]
		private AutoIncrementValue _autoInc;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400003D")]
		internal string _columnUri;

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400003E")]
		private string _columnPrefix;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400003F")]
		internal string _encodedColumnName;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000040")]
		internal SimpleType _simpleType;

		// Token: 0x04000041 RID: 65
		[Token(Token = "0x4000041")]
		private static int s_objectTypeCount;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000042")]
		private readonly int _objectID;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000043")]
		[CompilerGenerated]
		private string <XmlDataType>k__BackingField;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000044")]
		[CompilerGenerated]
		private PropertyChangedEventHandler PropertyChanging;
	}
}
