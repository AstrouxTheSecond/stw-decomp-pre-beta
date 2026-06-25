using System;
using System.Collections;
using System.Xml;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	internal sealed class XmlToDatasetMap
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000788")]
		[Address(RVA = "0xCD5100", Offset = "0xCD4500", VA = "0x10CD5100")]
		public XmlToDatasetMap(DataSet dataSet, XmlNameTable nameTable)
		{
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000789")]
		[Address(RVA = "0xCD50A0", Offset = "0xCD44A0", VA = "0x10CD50A0")]
		public XmlToDatasetMap(XmlNameTable nameTable, DataSet dataSet)
		{
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600078A")]
		[Address(RVA = "0xCD50E0", Offset = "0xCD44E0", VA = "0x10CD50E0")]
		public XmlToDatasetMap(DataTable dataTable, XmlNameTable nameTable)
		{
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600078B")]
		[Address(RVA = "0xCD50C0", Offset = "0xCD44C0", VA = "0x10CD50C0")]
		public XmlToDatasetMap(XmlNameTable nameTable, DataTable dataTable)
		{
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0000488C File Offset: 0x00002A8C
		[Token(Token = "0x600078C")]
		[Address(RVA = "0xCD5070", Offset = "0xCD4470", VA = "0x10CD5070")]
		internal static bool IsMappedColumn(DataColumn c)
		{
			return default(bool);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078D")]
		[Address(RVA = "0xCD2820", Offset = "0xCD1C20", VA = "0x10CD2820")]
		private XmlToDatasetMap.TableSchemaInfo AddTableSchema(DataTable table, XmlNameTable nameTable)
		{
			return null;
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078E")]
		[Address(RVA = "0xCD2690", Offset = "0xCD1A90", VA = "0x10CD2690")]
		private XmlToDatasetMap.TableSchemaInfo AddTableSchema(XmlNameTable nameTable, DataTable table)
		{
			return null;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000048A4 File Offset: 0x00002AA4
		[Token(Token = "0x600078F")]
		[Address(RVA = "0xCD2400", Offset = "0xCD1800", VA = "0x10CD2400")]
		private bool AddColumnSchema(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
			return default(bool);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x000048BC File Offset: 0x00002ABC
		[Token(Token = "0x6000790")]
		[Address(RVA = "0xCD2510", Offset = "0xCD1910", VA = "0x10CD2510")]
		private bool AddColumnSchema(XmlNameTable nameTable, DataColumn col, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
			return default(bool);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000791")]
		[Address(RVA = "0xCD2910", Offset = "0xCD1D10", VA = "0x10CD2910")]
		private void BuildIdentityMap(DataSet dataSet, XmlNameTable nameTable)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000792")]
		[Address(RVA = "0xCD3900", Offset = "0xCD2D00", VA = "0x10CD3900")]
		private void BuildIdentityMap(XmlNameTable nameTable, DataSet dataSet)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000793")]
		[Address(RVA = "0xCD42B0", Offset = "0xCD36B0", VA = "0x10CD42B0")]
		private void BuildIdentityMap(DataTable dataTable, XmlNameTable nameTable)
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000794")]
		[Address(RVA = "0xCD2F80", Offset = "0xCD2380", VA = "0x10CD2F80")]
		private void BuildIdentityMap(XmlNameTable nameTable, DataTable dataTable)
		{
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000795")]
		[Address(RVA = "0xCD4B90", Offset = "0xCD3F90", VA = "0x10CD4B90")]
		private ArrayList GetSelfAndDescendants(DataTable dt)
		{
			return null;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000796")]
		[Address(RVA = "0xCD4880", Offset = "0xCD3C80", VA = "0x10CD4880")]
		public object GetColumnSchema(XmlNode node, bool fIgnoreNamespace)
		{
			return null;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000797")]
		[Address(RVA = "0xCD46D0", Offset = "0xCD3AD0", VA = "0x10CD46D0")]
		public object GetColumnSchema(DataTable table, XmlReader dataReader, bool fIgnoreNamespace)
		{
			return null;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000798")]
		[Address(RVA = "0xCD4AC0", Offset = "0xCD3EC0", VA = "0x10CD4AC0")]
		public object GetSchemaForNode(XmlNode node, bool fIgnoreNamespace)
		{
			return null;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000799")]
		[Address(RVA = "0xCD4E40", Offset = "0xCD4240", VA = "0x10CD4E40")]
		public DataTable GetTableForNode(XmlReader node, bool fIgnoreNamespace)
		{
			return null;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600079A")]
		[Address(RVA = "0xCD4F50", Offset = "0xCD4350", VA = "0x10CD4F50")]
		private void HandleSpecialColumn(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
		}

		// Token: 0x040002F2 RID: 754
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002F2")]
		private XmlToDatasetMap.XmlNodeIdHashtable _tableSchemaMap;

		// Token: 0x040002F3 RID: 755
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002F3")]
		private XmlToDatasetMap.TableSchemaInfo _lastTableSchemaInfo;

		// Token: 0x02000090 RID: 144
		[Token(Token = "0x2000090")]
		private sealed class XmlNodeIdentety
		{
			// Token: 0x0600079B RID: 1947 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600079B")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public XmlNodeIdentety(string localName, string namespaceURI)
			{
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x000048D4 File Offset: 0x00002AD4
			[Token(Token = "0x600079C")]
			[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x0600079D RID: 1949 RVA: 0x000048EC File Offset: 0x00002AEC
			[Token(Token = "0x600079D")]
			[Address(RVA = "0xCD2380", Offset = "0xCD1780", VA = "0x10CD2380", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default(bool);
			}

			// Token: 0x040002F4 RID: 756
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002F4")]
			public string LocalName;

			// Token: 0x040002F5 RID: 757
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002F5")]
			public string NamespaceURI;
		}

		// Token: 0x02000091 RID: 145
		[Token(Token = "0x2000091")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		internal sealed class XmlNodeIdHashtable : Hashtable
		{
			// Token: 0x0600079E RID: 1950 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x600079E")]
			[Address(RVA = "0xCD2160", Offset = "0xCD1560", VA = "0x10CD2160")]
			public XmlNodeIdHashtable(int capacity)
			{
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x0600079F RID: 1951 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000111")]
			public new object Item
			{
				[Token(Token = "0x600079F")]
				[Address(RVA = "0xCD22A0", Offset = "0xCD16A0", VA = "0x10CD22A0")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000112")]
			public new object Item
			{
				[Token(Token = "0x60007A0")]
				[Address(RVA = "0xCD2310", Offset = "0xCD1710", VA = "0x10CD2310")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000113")]
			public new object Item
			{
				[Token(Token = "0x60007A1")]
				[Address(RVA = "0xCD2240", Offset = "0xCD1640", VA = "0x10CD2240")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000114")]
			public new object Item
			{
				[Token(Token = "0x60007A2")]
				[Address(RVA = "0xCD21D0", Offset = "0xCD15D0", VA = "0x10CD21D0")]
				get
				{
					return null;
				}
			}

			// Token: 0x040002F6 RID: 758
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x40002F6")]
			private XmlToDatasetMap.XmlNodeIdentety _id;
		}

		// Token: 0x02000092 RID: 146
		[Token(Token = "0x2000092")]
		private sealed class TableSchemaInfo
		{
			// Token: 0x060007A3 RID: 1955 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60007A3")]
			[Address(RVA = "0xCCA3D0", Offset = "0xCC97D0", VA = "0x10CCA3D0")]
			public TableSchemaInfo(DataTable tableSchema)
			{
			}

			// Token: 0x040002F7 RID: 759
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002F7")]
			public DataTable TableSchema;

			// Token: 0x040002F8 RID: 760
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002F8")]
			public XmlToDatasetMap.XmlNodeIdHashtable ColumnsSchemaMap;
		}
	}
}
