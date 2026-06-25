using System;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000444 RID: 1092
	[Token(Token = "0x2000444")]
	internal sealed class ObjectReader
	{
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004AE")]
		private SerStack ValueFixupStack
		{
			[Token(Token = "0x60022A6")]
			[Address(RVA = "0x66A260", Offset = "0x669660", VA = "0x1066A260")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004AF")]
		internal object TopObject
		{
			[Token(Token = "0x60022A7")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
			[Token(Token = "0x60022A8")]
			[Address(RVA = "0x66A2C0", Offset = "0x6696C0", VA = "0x1066A2C0")]
			set
			{
			}
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022A9")]
		[Address(RVA = "0x66A1B0", Offset = "0x6695B0", VA = "0x1066A1B0")]
		internal ObjectReader(Stream stream, ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder)
		{
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022AA")]
		[Address(RVA = "0x6669C0", Offset = "0x665DC0", VA = "0x106669C0")]
		internal object Deserialize(HeaderHandler handler, __BinaryParser serParser, bool fCheck)
		{
			return null;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000147C0 File Offset: 0x000129C0
		[Token(Token = "0x60022AB")]
		[Address(RVA = "0x6676E0", Offset = "0x666AE0", VA = "0x106676E0")]
		private bool HasSurrogate(Type t)
		{
			return default(bool);
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022AC")]
		[Address(RVA = "0x666560", Offset = "0x665960", VA = "0x10666560")]
		private void CheckSerializable(Type t)
		{
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022AD")]
		[Address(RVA = "0x667740", Offset = "0x666B40", VA = "0x10667740")]
		private void InitFullDeserialization()
		{
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022AE")]
		[Address(RVA = "0x666990", Offset = "0x665D90", VA = "0x10666990")]
		internal object CrossAppDomainArray(int index)
		{
			return null;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022AF")]
		[Address(RVA = "0x666900", Offset = "0x665D00", VA = "0x10666900")]
		internal ReadObjectInfo CreateReadObjectInfo(Type objectType)
		{
			return null;
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022B0")]
		[Address(RVA = "0x666850", Offset = "0x665C50", VA = "0x10666850")]
		internal ReadObjectInfo CreateReadObjectInfo(Type objectType, string[] memberNames, Type[] memberTypes)
		{
			return null;
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B1")]
		[Address(RVA = "0x669D90", Offset = "0x669190", VA = "0x10669D90")]
		internal void Parse(ParseRecord pr)
		{
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B2")]
		[Address(RVA = "0x668B20", Offset = "0x667F20", VA = "0x10668B20")]
		private void ParseError(ParseRecord processing, ParseRecord onStack)
		{
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B3")]
		[Address(RVA = "0x669D20", Offset = "0x669120", VA = "0x10669D20")]
		private void ParseSerializedStreamHeader(ParseRecord pr)
		{
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B4")]
		[Address(RVA = "0x669D00", Offset = "0x669100", VA = "0x10669D00")]
		private void ParseSerializedStreamHeaderEnd(ParseRecord pr)
		{
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B5")]
		[Address(RVA = "0x669A50", Offset = "0x668E50", VA = "0x10669A50")]
		private void ParseObject(ParseRecord pr)
		{
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B6")]
		[Address(RVA = "0x669720", Offset = "0x668B20", VA = "0x10669720")]
		private void ParseObjectEnd(ParseRecord pr)
		{
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B7")]
		[Address(RVA = "0x668380", Offset = "0x667780", VA = "0x10668380")]
		private void ParseArray(ParseRecord pr)
		{
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B8")]
		[Address(RVA = "0x6677F0", Offset = "0x666BF0", VA = "0x106677F0")]
		private void NextRectangleMap(ParseRecord pr)
		{
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022B9")]
		[Address(RVA = "0x6678D0", Offset = "0x666CD0", VA = "0x106678D0")]
		private void ParseArrayMember(ParseRecord pr)
		{
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BA")]
		[Address(RVA = "0x6678A0", Offset = "0x666CA0", VA = "0x106678A0")]
		private void ParseArrayMemberEnd(ParseRecord pr)
		{
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BB")]
		[Address(RVA = "0x668DA0", Offset = "0x6681A0", VA = "0x10668DA0")]
		private void ParseMember(ParseRecord pr)
		{
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BC")]
		[Address(RVA = "0x668D10", Offset = "0x668110", VA = "0x10668D10")]
		private void ParseMemberEnd(ParseRecord pr)
		{
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BD")]
		[Address(RVA = "0x669D50", Offset = "0x669150", VA = "0x10669D50")]
		private void ParseString(ParseRecord pr, ParseRecord parentPr)
		{
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BE")]
		[Address(RVA = "0x669F60", Offset = "0x669360", VA = "0x10669F60")]
		private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr)
		{
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022BF")]
		[Address(RVA = "0x66A020", Offset = "0x669420", VA = "0x1066A020")]
		private void RegisterObject(object obj, ParseRecord pr, ParseRecord objectPr, bool bIsString)
		{
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000147D8 File Offset: 0x000129D8
		[Token(Token = "0x60022C0")]
		[Address(RVA = "0x667050", Offset = "0x666450", VA = "0x10667050")]
		internal long GetId(long objectId)
		{
			return 0L;
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022C1")]
		[Address(RVA = "0x666520", Offset = "0x665920", VA = "0x10666520")]
		internal Type Bind(string assemblyString, string typeString)
		{
			return null;
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022C2")]
		[Address(RVA = "0x666CE0", Offset = "0x6660E0", VA = "0x10666CE0")]
		internal Type FastBindToType(string assemblyName, string typeName)
		{
			return null;
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022C3")]
		[Address(RVA = "0x66A150", Offset = "0x669550", VA = "0x1066A150")]
		private static Assembly ResolveSimpleAssemblyName(AssemblyName assemblyName)
		{
			return null;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022C4")]
		[Address(RVA = "0x667260", Offset = "0x666660", VA = "0x10667260")]
		private static void GetSimplyNamedTypeFromAssembly(Assembly assm, string typeName, ref Type type)
		{
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022C5")]
		[Address(RVA = "0x667440", Offset = "0x666840", VA = "0x10667440")]
		internal Type GetType(BinaryAssemblyInfo assemblyInfo, string name)
		{
			return null;
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022C6")]
		[Address(RVA = "0x666660", Offset = "0x665A60", VA = "0x10666660")]
		private static void CheckTypeForwardedTo(Assembly sourceAssembly, Assembly destAssembly, Type resolvedType)
		{
		}

		// Token: 0x04001457 RID: 5207
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001457")]
		internal Stream m_stream;

		// Token: 0x04001458 RID: 5208
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001458")]
		internal ISurrogateSelector m_surrogates;

		// Token: 0x04001459 RID: 5209
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001459")]
		internal StreamingContext m_context;

		// Token: 0x0400145A RID: 5210
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400145A")]
		internal ObjectManager m_objectManager;

		// Token: 0x0400145B RID: 5211
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400145B")]
		internal InternalFE formatterEnums;

		// Token: 0x0400145C RID: 5212
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400145C")]
		internal SerializationBinder m_binder;

		// Token: 0x0400145D RID: 5213
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400145D")]
		internal long topId;

		// Token: 0x0400145E RID: 5214
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400145E")]
		internal bool bSimpleAssembly;

		// Token: 0x0400145F RID: 5215
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400145F")]
		internal object handlerObject;

		// Token: 0x04001460 RID: 5216
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001460")]
		internal object m_topObject;

		// Token: 0x04001461 RID: 5217
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001461")]
		internal Header[] headers;

		// Token: 0x04001462 RID: 5218
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001462")]
		internal HeaderHandler handler;

		// Token: 0x04001463 RID: 5219
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001463")]
		internal SerObjectInfoInit serObjectInfoInit;

		// Token: 0x04001464 RID: 5220
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001464")]
		internal IFormatterConverter m_formatterConverter;

		// Token: 0x04001465 RID: 5221
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001465")]
		internal SerStack stack;

		// Token: 0x04001466 RID: 5222
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001466")]
		private SerStack valueFixupStack;

		// Token: 0x04001467 RID: 5223
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4001467")]
		internal object[] crossAppDomainArray;

		// Token: 0x04001468 RID: 5224
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4001468")]
		private bool bFullDeserialization;

		// Token: 0x04001469 RID: 5225
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x4001469")]
		private bool bOldFormatDetected;

		// Token: 0x0400146A RID: 5226
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400146A")]
		private IntSizedArray valTypeObjectIdTable;

		// Token: 0x0400146B RID: 5227
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400146B")]
		private NameCache typeCache;

		// Token: 0x0400146C RID: 5228
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400146C")]
		private string previousAssemblyString;

		// Token: 0x0400146D RID: 5229
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400146D")]
		private string previousName;

		// Token: 0x0400146E RID: 5230
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400146E")]
		private Type previousType;

		// Token: 0x02000445 RID: 1093
		[Token(Token = "0x2000445")]
		internal class TypeNAssembly
		{
			// Token: 0x060022C7 RID: 8903 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60022C7")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public TypeNAssembly()
			{
			}

			// Token: 0x0400146F RID: 5231
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400146F")]
			public Type type;

			// Token: 0x04001470 RID: 5232
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001470")]
			public string assemblyName;
		}

		// Token: 0x02000446 RID: 1094
		[Token(Token = "0x2000446")]
		internal sealed class TopLevelAssemblyTypeResolver
		{
			// Token: 0x060022C8 RID: 8904 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60022C8")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public TopLevelAssemblyTypeResolver(Assembly topLevelAssembly)
			{
			}

			// Token: 0x060022C9 RID: 8905 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60022C9")]
			[Address(RVA = "0x674160", Offset = "0x673560", VA = "0x10674160")]
			public Type ResolveType(Assembly assembly, string simpleTypeName, bool ignoreCase)
			{
				return null;
			}

			// Token: 0x04001471 RID: 5233
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001471")]
			private Assembly m_topLevelAssembly;
		}
	}
}
