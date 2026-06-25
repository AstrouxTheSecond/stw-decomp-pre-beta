using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000165 RID: 357
	[Token(Token = "0x2000165")]
	internal class BaseProcessor
	{
		// Token: 0x06000F0C RID: 3852 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F0C")]
		[Address(RVA = "0x3BCB30", Offset = "0x3BBF30", VA = "0x103BCB30")]
		public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler)
		{
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F0D")]
		[Address(RVA = "0x3BCBE0", Offset = "0x3BBFE0", VA = "0x103BCBE0")]
		public BaseProcessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000401")]
		protected XmlNameTable NameTable
		{
			[Token(Token = "0x6000F0E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000402")]
		protected SchemaNames SchemaNames
		{
			[Token(Token = "0x6000F0F")]
			[Address(RVA = "0x3BCC60", Offset = "0x3BC060", VA = "0x103BCC60")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000403")]
		protected ValidationEventHandler EventHandler
		{
			[Token(Token = "0x6000F10")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000404")]
		protected XmlSchemaCompilationSettings CompilationSettings
		{
			[Token(Token = "0x6000F11")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00007380 File Offset: 0x00005580
		[Token(Token = "0x17000405")]
		protected bool HasErrors
		{
			[Token(Token = "0x6000F12")]
			[Address(RVA = "0x3585C0", Offset = "0x3579C0", VA = "0x103585C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F13")]
		[Address(RVA = "0x3BBCD0", Offset = "0x3BB0D0", VA = "0x103BBCD0")]
		protected void AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item)
		{
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00007398 File Offset: 0x00005598
		[Token(Token = "0x6000F14")]
		[Address(RVA = "0x3BC170", Offset = "0x3BB570", VA = "0x103BC170")]
		private bool IsValidAttributeGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			return default(bool);
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000073B0 File Offset: 0x000055B0
		[Token(Token = "0x6000F15")]
		[Address(RVA = "0x3BC260", Offset = "0x3BB660", VA = "0x103BC260")]
		private bool IsValidGroupRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			return default(bool);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000073C8 File Offset: 0x000055C8
		[Token(Token = "0x6000F16")]
		[Address(RVA = "0x3BC340", Offset = "0x3BB740", VA = "0x103BC340")]
		private bool IsValidTypeRedefine(XmlSchemaObject existingObject, XmlSchemaObject item, XmlSchemaObjectTable table)
		{
			return default(bool);
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F17")]
		[Address(RVA = "0x3BC750", Offset = "0x3BBB50", VA = "0x103BC750")]
		protected void SendValidationEvent(string code, XmlSchemaObject source)
		{
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x3BC9A0", Offset = "0x3BBDA0", VA = "0x103BC9A0")]
		protected void SendValidationEvent(string code, string msg, XmlSchemaObject source)
		{
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x3BC4A0", Offset = "0x3BB8A0", VA = "0x103BC4A0")]
		protected void SendValidationEvent(string code, string msg1, string msg2, XmlSchemaObject source)
		{
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x3BC8D0", Offset = "0x3BBCD0", VA = "0x103BC8D0")]
		protected void SendValidationEvent(string code, string[] args, Exception innerException, XmlSchemaObject source)
		{
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x3BC5F0", Offset = "0x3BB9F0", VA = "0x103BC5F0")]
		protected void SendValidationEvent(string code, string msg1, string msg2, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1C")]
		[Address(RVA = "0x3BCA50", Offset = "0x3BBE50", VA = "0x103BCA50")]
		protected void SendValidationEvent(string code, XmlSchemaObject source, XmlSeverityType severity)
		{
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1D")]
		[Address(RVA = "0x3BC800", Offset = "0x3BBC00", VA = "0x103BC800")]
		protected void SendValidationEvent(XmlSchemaException e)
		{
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x3BC870", Offset = "0x3BBC70", VA = "0x103BC870")]
		protected void SendValidationEvent(string code, string msg, XmlSchemaObject source, XmlSeverityType severity)
		{
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x3BCAB0", Offset = "0x3BBEB0", VA = "0x103BCAB0")]
		protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F20")]
		[Address(RVA = "0x3BC430", Offset = "0x3BB830", VA = "0x103BC430")]
		protected void SendValidationEventNoThrow(XmlSchemaException e, XmlSeverityType severity)
		{
		}

		// Token: 0x040007BA RID: 1978
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007BA")]
		private XmlNameTable nameTable;

		// Token: 0x040007BB RID: 1979
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007BB")]
		private SchemaNames schemaNames;

		// Token: 0x040007BC RID: 1980
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007BC")]
		private ValidationEventHandler eventHandler;

		// Token: 0x040007BD RID: 1981
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007BD")]
		private XmlSchemaCompilationSettings compilationSettings;

		// Token: 0x040007BE RID: 1982
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007BE")]
		private int errorCount;

		// Token: 0x040007BF RID: 1983
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007BF")]
		private string NsXml;
	}
}
