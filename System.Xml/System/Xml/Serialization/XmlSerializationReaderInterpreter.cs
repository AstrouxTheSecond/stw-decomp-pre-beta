using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x0200013F RID: 319
	[Token(Token = "0x200013F")]
	internal class XmlSerializationReaderInterpreter : XmlSerializationReader
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DAD")]
		[Address(RVA = "0x97FA30", Offset = "0x97EE30", VA = "0x1097FA30")]
		public XmlSerializationReaderInterpreter(XmlMapping typeMap)
		{
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DAE")]
		[Address(RVA = "0x97B000", Offset = "0x97A400", VA = "0x1097B000", Slot = "4")]
		protected override void InitCallbacks()
		{
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DAF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		protected override void InitIDs()
		{
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB0")]
		[Address(RVA = "0x97EEA0", Offset = "0x97E2A0", VA = "0x1097EEA0")]
		public object ReadRoot()
		{
			return null;
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB1")]
		[Address(RVA = "0x97BBD0", Offset = "0x97AFD0", VA = "0x1097BBD0")]
		private object ReadEncodedObject(XmlTypeMapping typeMap)
		{
			return null;
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB2")]
		[Address(RVA = "0x97E320", Offset = "0x97D720", VA = "0x1097E320", Slot = "6")]
		protected virtual object ReadMessage(XmlMembersMapping typeMap)
		{
			return null;
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB3")]
		[Address(RVA = "0x97F0B0", Offset = "0x97E4B0", VA = "0x1097F0B0")]
		private object ReadRoot(XmlTypeMapping rootMap)
		{
			return null;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB4")]
		[Address(RVA = "0x97EAB0", Offset = "0x97DEB0", VA = "0x1097EAB0", Slot = "7")]
		protected virtual object ReadObject(XmlTypeMapping typeMap, bool isNullable, bool checkType)
		{
			return null;
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DB5")]
		[Address(RVA = "0x97B910", Offset = "0x97AD10", VA = "0x1097B910", Slot = "8")]
		protected virtual object ReadClassInstance(XmlTypeMapping typeMap, bool isNullable, bool checkType)
		{
			return null;
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x97B890", Offset = "0x97AC90", VA = "0x1097B890", Slot = "9")]
		protected virtual void ReadClassInstanceMembers(XmlTypeMapping typeMap, object ob)
		{
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB7")]
		[Address(RVA = "0x97B370", Offset = "0x97A770", VA = "0x1097B370")]
		private void ReadAttributeMembers(ClassMap map, object ob, bool isValueList)
		{
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB8")]
		[Address(RVA = "0x97C3E0", Offset = "0x97B7E0", VA = "0x1097C3E0")]
		private void ReadMembers(ClassMap map, object ob, bool isValueList, bool readBySoapOrder)
		{
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DB9")]
		[Address(RVA = "0x97F510", Offset = "0x97E910", VA = "0x1097F510")]
		private void SetListMembersDefaults(ClassMap map, object ob, bool isValueList)
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBA")]
		[Address(RVA = "0x97A990", Offset = "0x979D90", VA = "0x1097A990")]
		internal void FixupMembers(ClassMap map, object obfixup, bool isValueList)
		{
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBB")]
		[Address(RVA = "0x97B320", Offset = "0x97A720", VA = "0x1097B320", Slot = "10")]
		protected virtual void ProcessUnknownAttribute(object target)
		{
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBC")]
		[Address(RVA = "0x97B320", Offset = "0x97A720", VA = "0x1097B320", Slot = "11")]
		protected virtual void ProcessUnknownElement(object target)
		{
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00006E88 File Offset: 0x00005088
		[Token(Token = "0x6000DBD")]
		[Address(RVA = "0x97B2D0", Offset = "0x97A6D0", VA = "0x1097B2D0")]
		private bool IsReadOnly(XmlTypeMapMember member, TypeData memType, object ob, bool isValueList)
		{
			return default(bool);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0x97F860", Offset = "0x97EC60", VA = "0x1097F860")]
		private void SetMemberValue(XmlTypeMapMember member, object ob, object value, bool isValueList)
		{
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBF")]
		[Address(RVA = "0x97F7B0", Offset = "0x97EBB0", VA = "0x1097F7B0")]
		private void SetMemberValueFromAttr(XmlTypeMapMember member, object ob, object value, bool isValueList)
		{
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0x97AE60", Offset = "0x97A260", VA = "0x1097AE60")]
		private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList)
		{
			return null;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC1")]
		[Address(RVA = "0x97E940", Offset = "0x97DD40", VA = "0x1097E940")]
		private object ReadObjectElement(XmlTypeMapElementInfo elem)
		{
			return null;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC2")]
		[Address(RVA = "0x97ED50", Offset = "0x97E150", VA = "0x1097ED50")]
		private object ReadPrimitiveValue(XmlTypeMapElementInfo elem)
		{
			return null;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC3")]
		[Address(RVA = "0x97AF00", Offset = "0x97A300", VA = "0x1097AF00")]
		private object GetValueFromXmlString(string value, TypeData typeData, XmlTypeMapping typeMap)
		{
			return null;
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC4")]
		[Address(RVA = "0x97BD80", Offset = "0x97B180", VA = "0x1097BD80")]
		private object ReadListElement(XmlTypeMapping typeMap, bool isNullable, object list, bool canCreateInstance)
		{
			return null;
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC5")]
		[Address(RVA = "0x97C1C0", Offset = "0x97B5C0", VA = "0x1097C1C0")]
		private object ReadListString(XmlTypeMapping typeMap, string values)
		{
			return null;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DC6")]
		[Address(RVA = "0x97A320", Offset = "0x979720", VA = "0x1097A320")]
		private void AddListValue(TypeData listType, ref object list, int index, object value, bool canCreateInstance)
		{
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC7")]
		[Address(RVA = "0x97A8C0", Offset = "0x979CC0", VA = "0x1097A8C0")]
		private static object CreateInstance(Type type, bool nonPublic)
		{
			return null;
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC8")]
		[Address(RVA = "0x97A860", Offset = "0x979C60", VA = "0x1097A860")]
		private object CreateInstance(Type type)
		{
			return null;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC9")]
		[Address(RVA = "0x97A8D0", Offset = "0x979CD0", VA = "0x1097A8D0")]
		private object CreateList(Type listType)
		{
			return null;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCA")]
		[Address(RVA = "0x97B250", Offset = "0x97A650", VA = "0x1097B250")]
		private object InitializeList(TypeData listType)
		{
			return null;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DCB")]
		[Address(RVA = "0x97A970", Offset = "0x979D70", VA = "0x1097A970")]
		private void FillList(object list, object items)
		{
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DCC")]
		[Address(RVA = "0x97A5D0", Offset = "0x9799D0", VA = "0x1097A5D0")]
		private void CopyEnumerableList(object source, object dest)
		{
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCD")]
		[Address(RVA = "0x97F1B0", Offset = "0x97E5B0", VA = "0x1097F1B0")]
		private object ReadXmlNodeElement(XmlTypeMapping typeMap, bool isNullable)
		{
			return null;
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCE")]
		[Address(RVA = "0x97F1E0", Offset = "0x97E5E0", VA = "0x1097F1E0")]
		private object ReadXmlNode(TypeData type, bool wrapped)
		{
			return null;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x97ECA0", Offset = "0x97E0A0", VA = "0x1097ECA0")]
		private object ReadPrimitiveElement(XmlTypeMapping typeMap, bool isNullable)
		{
			return null;
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD0")]
		[Address(RVA = "0x97BD20", Offset = "0x97B120", VA = "0x1097BD20")]
		private object ReadEnumElement(XmlTypeMapping typeMap, bool isNullable)
		{
			return null;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0x97AD40", Offset = "0x97A140", VA = "0x1097AD40")]
		private object GetEnumValue(XmlTypeMapping typeMap, string val)
		{
			return null;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x97F360", Offset = "0x97E760", VA = "0x1097F360")]
		private object ReadXmlSerializableElement(XmlTypeMapping typeMap, bool isNullable)
		{
			return null;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0x97F9C0", Offset = "0x97EDC0", VA = "0x1097F9C0")]
		static XmlSerializationReaderInterpreter()
		{
		}

		// Token: 0x04000730 RID: 1840
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000730")]
		private XmlMapping _typeMap;

		// Token: 0x04000731 RID: 1841
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000731")]
		private SerializationFormat _format;

		// Token: 0x04000732 RID: 1842
		[Token(Token = "0x4000732")]
		private static readonly XmlQualifiedName AnyType;

		// Token: 0x04000733 RID: 1843
		[Token(Token = "0x4000733")]
		private static readonly object[] empty_array;

		// Token: 0x02000140 RID: 320
		[Token(Token = "0x2000140")]
		private class FixupCallbackInfo
		{
			// Token: 0x06000DD4 RID: 3540 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DD4")]
			[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
			public FixupCallbackInfo(XmlSerializationReaderInterpreter sri, ClassMap map, bool isValueList)
			{
			}

			// Token: 0x06000DD5 RID: 3541 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DD5")]
			[Address(RVA = "0x973820", Offset = "0x972C20", VA = "0x10973820")]
			public void FixupMembers(object fixup)
			{
			}

			// Token: 0x04000734 RID: 1844
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000734")]
			private XmlSerializationReaderInterpreter _sri;

			// Token: 0x04000735 RID: 1845
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000735")]
			private ClassMap _map;

			// Token: 0x04000736 RID: 1846
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000736")]
			private bool _isValueList;
		}

		// Token: 0x02000141 RID: 321
		[Token(Token = "0x2000141")]
		private class ReaderCallbackInfo
		{
			// Token: 0x06000DD6 RID: 3542 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DD6")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public ReaderCallbackInfo(XmlSerializationReaderInterpreter sri, XmlTypeMapping typeMap)
			{
			}

			// Token: 0x06000DD7 RID: 3543 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000DD7")]
			[Address(RVA = "0x9738A0", Offset = "0x972CA0", VA = "0x109738A0")]
			internal object ReadObject()
			{
				return null;
			}

			// Token: 0x04000737 RID: 1847
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000737")]
			private XmlSerializationReaderInterpreter _sri;

			// Token: 0x04000738 RID: 1848
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000738")]
			private XmlTypeMapping _typeMap;
		}
	}
}
