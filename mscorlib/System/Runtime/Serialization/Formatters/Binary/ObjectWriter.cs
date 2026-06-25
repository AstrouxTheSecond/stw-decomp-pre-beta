using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000447 RID: 1095
	[Token(Token = "0x2000447")]
	internal sealed class ObjectWriter
	{
		// Token: 0x060022CA RID: 8906 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022CA")]
		[Address(RVA = "0x66D590", Offset = "0x66C990", VA = "0x1066D590")]
		internal ObjectWriter(ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder)
		{
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022CB")]
		[Address(RVA = "0x66AA50", Offset = "0x669E50", VA = "0x1066AA50")]
		internal void Serialize(object graph, Header[] inHeaders, __BinaryWriter serWriter, bool fCheck)
		{
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B0")]
		internal SerializationObjectManager ObjectManager
		{
			[Token(Token = "0x60022CC")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022CD")]
		[Address(RVA = "0x66CE10", Offset = "0x66C210", VA = "0x1066CE10")]
		private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo)
		{
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022CE")]
		[Address(RVA = "0x66CA10", Offset = "0x66BE10", VA = "0x1066CA10")]
		private void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string[] memberNames, Type[] memberTypes, object[] memberData, WriteObjectInfo[] memberObjectInfos)
		{
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022CF")]
		[Address(RVA = "0x66BFF0", Offset = "0x66B3F0", VA = "0x1066BFF0")]
		private void WriteMemberSetup(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string memberName, Type memberType, object memberData, WriteObjectInfo memberObjectInfo)
		{
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022D0")]
		[Address(RVA = "0x66C130", Offset = "0x66B530", VA = "0x1066C130")]
		private void WriteMembers(NameInfo memberNameInfo, NameInfo memberTypeNameInfo, object memberData, WriteObjectInfo objectInfo, NameInfo typeNameInfo, WriteObjectInfo memberObjectInfo)
		{
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022D1")]
		[Address(RVA = "0x66B550", Offset = "0x66A950", VA = "0x1066B550")]
		private void WriteArray(WriteObjectInfo objectInfo, NameInfo memberNameInfo, WriteObjectInfo memberObjectInfo)
		{
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022D2")]
		[Address(RVA = "0x66B220", Offset = "0x66A620", VA = "0x1066B220")]
		private void WriteArrayMember(WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, object data)
		{
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022D3")]
		[Address(RVA = "0x66C6F0", Offset = "0x66BAF0", VA = "0x1066C6F0")]
		private void WriteRectangle(WriteObjectInfo objectInfo, int rank, int[] maxA, Array array, NameInfo arrayElemNameTypeInfo, int[] lowerBoundA)
		{
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022D4")]
		[Address(RVA = "0x66A6B0", Offset = "0x669AB0", VA = "0x1066A6B0")]
		private object GetNext(out long objID)
		{
			return null;
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x000147F0 File Offset: 0x000129F0
		[Token(Token = "0x60022D5")]
		[Address(RVA = "0x66A830", Offset = "0x669C30", VA = "0x1066A830")]
		private long InternalGetId(object obj, bool assignUniqueIdToValueType, Type type, out bool isNew)
		{
			return 0L;
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x00014808 File Offset: 0x00012A08
		[Token(Token = "0x60022D6")]
		[Address(RVA = "0x66A9C0", Offset = "0x669DC0", VA = "0x1066A9C0")]
		private long Schedule(object obj, bool assignUniqueIdToValueType, Type type)
		{
			return 0L;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x00014820 File Offset: 0x00012A20
		[Token(Token = "0x60022D7")]
		[Address(RVA = "0x66A930", Offset = "0x669D30", VA = "0x1066A930")]
		private long Schedule(object obj, bool assignUniqueIdToValueType, Type type, WriteObjectInfo objectInfo)
		{
			return 0L;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x00014838 File Offset: 0x00012A38
		[Token(Token = "0x60022D8")]
		[Address(RVA = "0x66BE10", Offset = "0x66B210", VA = "0x1066BE10")]
		private bool WriteKnownValueClass(NameInfo memberNameInfo, NameInfo typeNameInfo, object data)
		{
			return default(bool);
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022D9")]
		[Address(RVA = "0x66C6C0", Offset = "0x66BAC0", VA = "0x1066C6C0")]
		private void WriteObjectRef(NameInfo nameInfo, long objectId)
		{
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022DA")]
		[Address(RVA = "0x66C8E0", Offset = "0x66BCE0", VA = "0x1066C8E0")]
		private void WriteString(NameInfo memberNameInfo, NameInfo typeNameInfo, object stringObject)
		{
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x00014850 File Offset: 0x00012A50
		[Token(Token = "0x60022DB")]
		[Address(RVA = "0x66A2E0", Offset = "0x6696E0", VA = "0x1066A2E0")]
		private bool CheckForNull(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, object data)
		{
			return default(bool);
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022DC")]
		[Address(RVA = "0x66C8B0", Offset = "0x66BCB0", VA = "0x1066C8B0")]
		private void WriteSerializedStreamHeader(long topId, long headerId)
		{
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022DD")]
		[Address(RVA = "0x66B0B0", Offset = "0x66A4B0", VA = "0x1066B0B0")]
		private NameInfo TypeToNameInfo(Type type, WriteObjectInfo objectInfo, InternalPrimitiveTypeE code, NameInfo nameInfo)
		{
			return null;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022DE")]
		[Address(RVA = "0x66B070", Offset = "0x66A470", VA = "0x1066B070")]
		private NameInfo TypeToNameInfo(Type type)
		{
			return null;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022DF")]
		[Address(RVA = "0x66AF10", Offset = "0x66A310", VA = "0x1066AF10")]
		private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo)
		{
			return null;
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022E0")]
		[Address(RVA = "0x66AF90", Offset = "0x66A390", VA = "0x1066AF90")]
		private NameInfo TypeToNameInfo(WriteObjectInfo objectInfo, NameInfo nameInfo)
		{
			return null;
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022E1")]
		[Address(RVA = "0x66B180", Offset = "0x66A580", VA = "0x1066B180")]
		private void TypeToNameInfo(Type type, NameInfo nameInfo)
		{
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022E2")]
		[Address(RVA = "0x66A8D0", Offset = "0x669CD0", VA = "0x1066A8D0")]
		private NameInfo MemberToNameInfo(string name)
		{
			return null;
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x00014868 File Offset: 0x00012A68
		[Token(Token = "0x60022E3")]
		[Address(RVA = "0x66AEA0", Offset = "0x66A2A0", VA = "0x1066AEA0")]
		internal InternalPrimitiveTypeE ToCode(Type type)
		{
			return InternalPrimitiveTypeE.Invalid;
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x00014880 File Offset: 0x00012A80
		[Token(Token = "0x60022E4")]
		[Address(RVA = "0x66A390", Offset = "0x669790", VA = "0x1066A390")]
		private long GetAssemblyId(WriteObjectInfo objectInfo)
		{
			return 0L;
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022E5")]
		[Address(RVA = "0x66A810", Offset = "0x669C10", VA = "0x1066A810")]
		private Type GetType(object obj)
		{
			return null;
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022E6")]
		[Address(RVA = "0x66A5C0", Offset = "0x6699C0", VA = "0x1066A5C0")]
		private NameInfo GetNameInfo()
		{
			return null;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x00014898 File Offset: 0x00012A98
		[Token(Token = "0x60022E7")]
		[Address(RVA = "0x2AB310", Offset = "0x2AA710", VA = "0x102AB310")]
		private bool CheckTypeFormat(FormatterTypeStyle test, FormatterTypeStyle want)
		{
			return default(bool);
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022E8")]
		[Address(RVA = "0x66A900", Offset = "0x669D00", VA = "0x1066A900")]
		private void PutNameInfo(NameInfo nameInfo)
		{
		}

		// Token: 0x04001472 RID: 5234
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001472")]
		private Queue m_objectQueue;

		// Token: 0x04001473 RID: 5235
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001473")]
		private ObjectIDGenerator m_idGenerator;

		// Token: 0x04001474 RID: 5236
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001474")]
		private int m_currentId;

		// Token: 0x04001475 RID: 5237
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001475")]
		private ISurrogateSelector m_surrogates;

		// Token: 0x04001476 RID: 5238
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001476")]
		private StreamingContext m_context;

		// Token: 0x04001477 RID: 5239
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001477")]
		private __BinaryWriter serWriter;

		// Token: 0x04001478 RID: 5240
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001478")]
		private SerializationObjectManager m_objectManager;

		// Token: 0x04001479 RID: 5241
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001479")]
		private long topId;

		// Token: 0x0400147A RID: 5242
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400147A")]
		private string topName;

		// Token: 0x0400147B RID: 5243
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400147B")]
		private Header[] headers;

		// Token: 0x0400147C RID: 5244
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400147C")]
		private InternalFE formatterEnums;

		// Token: 0x0400147D RID: 5245
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400147D")]
		private SerializationBinder m_binder;

		// Token: 0x0400147E RID: 5246
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400147E")]
		private SerObjectInfoInit serObjectInfoInit;

		// Token: 0x0400147F RID: 5247
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400147F")]
		private IFormatterConverter m_formatterConverter;

		// Token: 0x04001480 RID: 5248
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001480")]
		internal object[] crossAppDomainArray;

		// Token: 0x04001481 RID: 5249
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001481")]
		private object previousObj;

		// Token: 0x04001482 RID: 5250
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001482")]
		private long previousId;

		// Token: 0x04001483 RID: 5251
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4001483")]
		private Type previousType;

		// Token: 0x04001484 RID: 5252
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4001484")]
		private InternalPrimitiveTypeE previousCode;

		// Token: 0x04001485 RID: 5253
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4001485")]
		private Hashtable assemblyToIdTable;

		// Token: 0x04001486 RID: 5254
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4001486")]
		private SerStack niPool;
	}
}
