using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x020000D2 RID: 210
	[Token(Token = "0x20000D2")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class XmlNodeConverter : JsonConverter
	{
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x1700012B")]
		public bool OmitRootObject
		{
			[Token(Token = "0x60004D0")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x2AF0E0", Offset = "0x2AE4E0", VA = "0x102AF0E0", Slot = "4")]
		public override void WriteJson(JsonWriter writer, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] object value, JsonSerializer serializer)
		{
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D2")]
		[Address(RVA = "0x2AED80", Offset = "0x2AE180", VA = "0x102AED80")]
		private IXmlNode WrapXml(object value)
		{
			return null;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x2AD570", Offset = "0x2AC970", VA = "0x102AD570")]
		private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager)
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x2AD980", Offset = "0x2ACD80", VA = "0x102AD980")]
		private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager)
		{
			return null;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004D5")]
		[Address(RVA = "0x2AD030", Offset = "0x2AC430", VA = "0x102AD030")]
		private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager)
		{
			return null;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x60004D6")]
		[Address(RVA = "0x2AD280", Offset = "0x2AC680", VA = "0x102AD280")]
		private bool IsArray(IXmlNode node)
		{
			return default(bool);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x2ADAE0", Offset = "0x2ACEE0", VA = "0x102ADAE0")]
		private void SerializeGroupedNodes(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName)
		{
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D8")]
		[Address(RVA = "0x2AEFC0", Offset = "0x2AE3C0", VA = "0x102AEFC0")]
		private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, List<IXmlNode> groupedNodes, string elementNames)
		{
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004D9")]
		[Address(RVA = "0x2AEF20", Offset = "0x2AE320", VA = "0x102AEF20")]
		private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, IXmlNode node, string elementNames)
		{
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0x2AE180", Offset = "0x2AD580", VA = "0x102AE180")]
		private void SerializeNode(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName)
		{
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x2ACE20", Offset = "0x2AC220", VA = "0x102ACE20")]
		private static bool AllSameName(IXmlNode node)
		{
			return default(bool);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x60004DC")]
		[Address(RVA = "0x2AEBC0", Offset = "0x2ADFC0", VA = "0x102AEBC0")]
		private bool ValueAttributes(List<IXmlNode> c)
		{
			return default(bool);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x60004DD")]
		[Address(RVA = "0x2ACFB0", Offset = "0x2AC3B0", VA = "0x102ACFB0", Slot = "5")]
		public override bool CanConvert(Type valueType)
		{
			return default(bool);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x60004DE")]
		[Address(RVA = "0x2AD470", Offset = "0x2AC870", VA = "0x102AD470")]
		private bool IsXObject(Type valueType)
		{
			return default(bool);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x60004DF")]
		[Address(RVA = "0x2AD4F0", Offset = "0x2AC8F0", VA = "0x102AD4F0")]
		private bool IsXmlNode(Type valueType)
		{
			return default(bool);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E0")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlNodeConverter()
		{
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004E1")]
		[Address(RVA = "0x2AF1E0", Offset = "0x2AE5E0", VA = "0x102AF1E0")]
		static XmlNodeConverter()
		{
		}

		// Token: 0x040002A2 RID: 674
		[Token(Token = "0x40002A2")]
		internal static readonly List<IXmlNode> EmptyChildNodes;

		// Token: 0x040002A3 RID: 675
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A3")]
		[CompilerGenerated]
		private bool <OmitRootObject>k__BackingField;
	}
}
