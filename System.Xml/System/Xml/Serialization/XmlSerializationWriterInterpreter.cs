using System;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000145 RID: 325
	[Token(Token = "0x2000145")]
	internal class XmlSerializationWriterInterpreter : XmlSerializationWriter
	{
		// Token: 0x06000E0F RID: 3599 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E0F")]
		[Address(RVA = "0x9870D0", Offset = "0x9864D0", VA = "0x109870D0")]
		public XmlSerializationWriterInterpreter(XmlMapping typeMap)
		{
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E10")]
		[Address(RVA = "0x984160", Offset = "0x983560", VA = "0x10984160", Slot = "4")]
		protected override void InitCallbacks()
		{
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E11")]
		[Address(RVA = "0x986EC0", Offset = "0x9862C0", VA = "0x10986EC0")]
		public void WriteRoot(object ob)
		{
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E12")]
		[Address(RVA = "0x986430", Offset = "0x985830", VA = "0x10986430", Slot = "5")]
		protected virtual void WriteObject(XmlTypeMapping typeMap, object ob, string element, string namesp, bool isNullable, bool needType, bool writeWrappingElem)
		{
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E13")]
		[Address(RVA = "0x9860A0", Offset = "0x9854A0", VA = "0x109860A0", Slot = "6")]
		protected virtual void WriteMessage(XmlMembersMapping membersMap, object[] parameters)
		{
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E14")]
		[Address(RVA = "0x986330", Offset = "0x985730", VA = "0x10986330", Slot = "7")]
		protected virtual void WriteObjectElement(XmlTypeMapping typeMap, object ob, string element, string namesp)
		{
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E15")]
		[Address(RVA = "0x986230", Offset = "0x985630", VA = "0x10986230", Slot = "8")]
		protected virtual void WriteObjectElementAttributes(XmlTypeMapping typeMap, object ob)
		{
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E16")]
		[Address(RVA = "0x9862B0", Offset = "0x9856B0", VA = "0x109862B0", Slot = "9")]
		protected virtual void WriteObjectElementElements(XmlTypeMapping typeMap, object ob)
		{
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E17")]
		[Address(RVA = "0x986070", Offset = "0x985470", VA = "0x10986070")]
		private void WriteMembers(ClassMap map, object ob, bool isValueList)
		{
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E18")]
		[Address(RVA = "0x984B20", Offset = "0x983F20", VA = "0x10984B20")]
		private void WriteAttributeMembers(ClassMap map, object ob, bool isValueList)
		{
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E19")]
		[Address(RVA = "0x984F30", Offset = "0x984330", VA = "0x10984F30")]
		private void WriteElementMembers(ClassMap map, object ob, bool isValueList)
		{
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1A")]
		[Address(RVA = "0x983BF0", Offset = "0x982FF0", VA = "0x10983BF0")]
		private object GetMemberValue(XmlTypeMapMember member, object ob, bool isValueList)
		{
			return null;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00006ED0 File Offset: 0x000050D0
		[Token(Token = "0x6000E1B")]
		[Address(RVA = "0x9843D0", Offset = "0x9837D0", VA = "0x109843D0")]
		private bool MemberHasValue(XmlTypeMapMember member, object ob, bool isValueList)
		{
			return default(bool);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0x985C20", Offset = "0x985020", VA = "0x10985C20")]
		private void WriteMemberElement(XmlTypeMapElementInfo elem, object memberValue)
		{
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0x983EF0", Offset = "0x9832F0", VA = "0x10983EF0")]
		internal static object ImplicitConvert(object obj, Type type)
		{
			return null;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0x986C60", Offset = "0x986060", VA = "0x10986C60")]
		private void WritePrimitiveValueLiteral(object memberValue, string name, string ns, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable)
		{
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x986A00", Offset = "0x985E00", VA = "0x10986A00")]
		private void WritePrimitiveValueEncoded(object memberValue, string name, string ns, XmlQualifiedName xsiType, XmlTypeMapping mappedType, TypeData typeData, bool wrapped, bool isNullable)
		{
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x9859C0", Offset = "0x984DC0", VA = "0x109859C0", Slot = "10")]
		protected virtual void WriteListElement(XmlTypeMapping typeMap, object ob, string element, string namesp)
		{
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0x985440", Offset = "0x984840", VA = "0x10985440")]
		private void WriteListContent(object container, TypeData listType, ListMap map, object ob, StringBuilder targetString)
		{
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00006EE8 File Offset: 0x000050E8
		[Token(Token = "0x6000E22")]
		[Address(RVA = "0x983B00", Offset = "0x982F00", VA = "0x10983B00")]
		private int GetListCount(TypeData listType, object ob)
		{
			return 0;
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0x9845D0", Offset = "0x9839D0", VA = "0x109845D0")]
		private void WriteAnyElementContent(XmlTypeMapMemberAnyElement member, object memberValue)
		{
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0x9869B0", Offset = "0x985DB0", VA = "0x109869B0", Slot = "11")]
		protected virtual void WritePrimitiveElement(XmlTypeMapping typeMap, object ob, string element, string namesp)
		{
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E25")]
		[Address(RVA = "0x985390", Offset = "0x984790", VA = "0x10985390", Slot = "12")]
		protected virtual void WriteEnumElement(XmlTypeMapping typeMap, object ob, string element, string namesp)
		{
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E26")]
		[Address(RVA = "0x983C90", Offset = "0x983090", VA = "0x10983C90")]
		private string GetStringValue(XmlTypeMapping typeMap, TypeData type, object value)
		{
			return null;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E27")]
		[Address(RVA = "0x983A70", Offset = "0x982E70", VA = "0x10983A70")]
		private string GetEnumXmlValue(XmlTypeMapping typeMap, object ob)
		{
			return null;
		}

		// Token: 0x04000745 RID: 1861
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000745")]
		private XmlMapping _typeMap;

		// Token: 0x04000746 RID: 1862
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000746")]
		private SerializationFormat _format;

		// Token: 0x02000146 RID: 326
		[Token(Token = "0x2000146")]
		private class CallbackInfo
		{
			// Token: 0x06000E28 RID: 3624 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E28")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public CallbackInfo(XmlSerializationWriterInterpreter swi, XmlTypeMapping typeMap)
			{
			}

			// Token: 0x06000E29 RID: 3625 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E29")]
			[Address(RVA = "0x37B970", Offset = "0x37AD70", VA = "0x1037B970")]
			internal void WriteObject(object ob)
			{
			}

			// Token: 0x06000E2A RID: 3626 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000E2A")]
			[Address(RVA = "0x37B930", Offset = "0x37AD30", VA = "0x1037B930")]
			internal void WriteEnum(object ob)
			{
			}

			// Token: 0x04000747 RID: 1863
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000747")]
			private XmlSerializationWriterInterpreter _swi;

			// Token: 0x04000748 RID: 1864
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000748")]
			private XmlTypeMapping _typeMap;
		}
	}
}
