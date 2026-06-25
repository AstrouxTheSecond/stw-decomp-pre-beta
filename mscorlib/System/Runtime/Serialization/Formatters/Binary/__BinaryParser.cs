using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000448 RID: 1096
	[Token(Token = "0x2000448")]
	internal sealed class __BinaryParser
	{
		// Token: 0x060022E9 RID: 8937 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022E9")]
		[Address(RVA = "0x363E70", Offset = "0x363270", VA = "0x10363E70")]
		internal __BinaryParser(Stream stream, ObjectReader objectReader)
		{
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B1")]
		internal BinaryAssemblyInfo SystemAssemblyInfo
		{
			[Token(Token = "0x60022EA")]
			[Address(RVA = "0x364090", Offset = "0x363490", VA = "0x10364090")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B2")]
		internal SizedArray ObjectMapIdTable
		{
			[Token(Token = "0x60022EB")]
			[Address(RVA = "0x364000", Offset = "0x363400", VA = "0x10364000")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B3")]
		internal SizedArray AssemIdToAssemblyTable
		{
			[Token(Token = "0x60022EC")]
			[Address(RVA = "0x363F60", Offset = "0x363360", VA = "0x10363F60")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004B4")]
		internal ParseRecord prs
		{
			[Token(Token = "0x60022ED")]
			[Address(RVA = "0x364110", Offset = "0x363510", VA = "0x10364110")]
			get
			{
				return null;
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022EE")]
		[Address(RVA = "0x363990", Offset = "0x362D90", VA = "0x10363990")]
		internal void Run()
		{
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022EF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void ReadBegin()
		{
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022F0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void ReadEnd()
		{
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000148B0 File Offset: 0x00012AB0
		[Token(Token = "0x60022F1")]
		[Address(RVA = "0x35FB50", Offset = "0x35EF50", VA = "0x1035FB50")]
		internal bool ReadBoolean()
		{
			return default(bool);
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000148C8 File Offset: 0x00012AC8
		[Token(Token = "0x60022F2")]
		[Address(RVA = "0x35FB80", Offset = "0x35EF80", VA = "0x1035FB80")]
		internal byte ReadByte()
		{
			return 0;
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022F3")]
		[Address(RVA = "0x35FC10", Offset = "0x35F010", VA = "0x1035FC10")]
		internal byte[] ReadBytes(int length)
		{
			return null;
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022F4")]
		[Address(RVA = "0x35FBB0", Offset = "0x35EFB0", VA = "0x1035FBB0")]
		internal void ReadBytes(byte[] byteA, int offset, int size)
		{
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000148E0 File Offset: 0x00012AE0
		[Token(Token = "0x60022F5")]
		[Address(RVA = "0x35FC40", Offset = "0x35F040", VA = "0x1035FC40")]
		internal char ReadChar()
		{
			return '\0';
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022F6")]
		[Address(RVA = "0x35FC70", Offset = "0x35F070", VA = "0x1035FC70")]
		internal char[] ReadChars(int length)
		{
			return null;
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000148F8 File Offset: 0x00012AF8
		[Token(Token = "0x60022F7")]
		[Address(RVA = "0x3606E0", Offset = "0x35FAE0", VA = "0x103606E0")]
		internal decimal ReadDecimal()
		{
			return 0m;
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x00014910 File Offset: 0x00012B10
		[Token(Token = "0x60022F8")]
		[Address(RVA = "0x363380", Offset = "0x362780", VA = "0x10363380")]
		internal float ReadSingle()
		{
			return 0f;
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00014928 File Offset: 0x00012B28
		[Token(Token = "0x60022F9")]
		[Address(RVA = "0x3607A0", Offset = "0x35FBA0", VA = "0x103607A0")]
		internal double ReadDouble()
		{
			return 0.0;
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x00014940 File Offset: 0x00012B40
		[Token(Token = "0x60022FA")]
		[Address(RVA = "0x3607D0", Offset = "0x35FBD0", VA = "0x103607D0")]
		internal short ReadInt16()
		{
			return 0;
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x00014958 File Offset: 0x00012B58
		[Token(Token = "0x60022FB")]
		[Address(RVA = "0x360800", Offset = "0x35FC00", VA = "0x10360800")]
		internal int ReadInt32()
		{
			return 0;
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x00014970 File Offset: 0x00012B70
		[Token(Token = "0x60022FC")]
		[Address(RVA = "0x360830", Offset = "0x35FC30", VA = "0x10360830")]
		internal long ReadInt64()
		{
			return 0L;
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x00014988 File Offset: 0x00012B88
		[Token(Token = "0x60022FD")]
		[Address(RVA = "0x35FB80", Offset = "0x35EF80", VA = "0x1035FB80")]
		internal sbyte ReadSByte()
		{
			return 0;
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60022FE")]
		[Address(RVA = "0x3633B0", Offset = "0x3627B0", VA = "0x103633B0")]
		internal string ReadString()
		{
			return null;
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000149A0 File Offset: 0x00012BA0
		[Token(Token = "0x60022FF")]
		[Address(RVA = "0x360830", Offset = "0x35FC30", VA = "0x10360830")]
		internal TimeSpan ReadTimeSpan()
		{
			return default(TimeSpan);
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000149B8 File Offset: 0x00012BB8
		[Token(Token = "0x6002300")]
		[Address(RVA = "0x360660", Offset = "0x35FA60", VA = "0x10360660")]
		internal DateTime ReadDateTime()
		{
			return default(DateTime);
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000149D0 File Offset: 0x00012BD0
		[Token(Token = "0x6002301")]
		[Address(RVA = "0x3633E0", Offset = "0x3627E0", VA = "0x103633E0")]
		internal ushort ReadUInt16()
		{
			return 0;
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000149E8 File Offset: 0x00012BE8
		[Token(Token = "0x6002302")]
		[Address(RVA = "0x363410", Offset = "0x362810", VA = "0x10363410")]
		internal uint ReadUInt32()
		{
			return 0U;
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x00014A00 File Offset: 0x00012C00
		[Token(Token = "0x6002303")]
		[Address(RVA = "0x363440", Offset = "0x362840", VA = "0x10363440")]
		internal ulong ReadUInt64()
		{
			return 0UL;
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002304")]
		[Address(RVA = "0x363190", Offset = "0x362590", VA = "0x10363190")]
		internal void ReadSerializationHeaderRecord()
		{
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002305")]
		[Address(RVA = "0x35F980", Offset = "0x35ED80", VA = "0x1035F980")]
		internal void ReadAssembly(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002306")]
		[Address(RVA = "0x362DC0", Offset = "0x3621C0", VA = "0x10362DC0")]
		private void ReadObject()
		{
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002307")]
		[Address(RVA = "0x35FCA0", Offset = "0x35F0A0", VA = "0x1035FCA0")]
		internal void ReadCrossAppDomainMap()
		{
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002308")]
		[Address(RVA = "0x3628D0", Offset = "0x361CD0", VA = "0x103628D0")]
		internal void ReadObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002309")]
		[Address(RVA = "0x362960", Offset = "0x361D60", VA = "0x10362960")]
		private void ReadObjectWithMap(BinaryObjectWithMap record)
		{
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230A")]
		[Address(RVA = "0x362850", Offset = "0x361C50", VA = "0x10362850")]
		internal void ReadObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230B")]
		[Address(RVA = "0x3623E0", Offset = "0x3617E0", VA = "0x103623E0")]
		private void ReadObjectWithMapTyped(BinaryObjectWithMapTyped record)
		{
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230C")]
		[Address(RVA = "0x361C50", Offset = "0x361050", VA = "0x10361C50")]
		private void ReadObjectString(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230D")]
		[Address(RVA = "0x360860", Offset = "0x35FC60", VA = "0x10360860")]
		private void ReadMemberPrimitiveTyped()
		{
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230E")]
		[Address(RVA = "0x35F3C0", Offset = "0x35E7C0", VA = "0x1035F3C0")]
		private void ReadArray(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600230F")]
		[Address(RVA = "0x35F080", Offset = "0x35E480", VA = "0x1035F080")]
		private void ReadArrayAsBytes(ParseRecord pr)
		{
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002310")]
		[Address(RVA = "0x360E10", Offset = "0x360210", VA = "0x10360E10")]
		private void ReadMemberPrimitiveUnTyped()
		{
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002311")]
		[Address(RVA = "0x361310", Offset = "0x360710", VA = "0x10361310")]
		private void ReadMemberReference()
		{
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002312")]
		[Address(RVA = "0x361850", Offset = "0x360C50", VA = "0x10361850")]
		private void ReadObjectNull(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002313")]
		[Address(RVA = "0x361700", Offset = "0x360B00", VA = "0x10361700")]
		private void ReadMessageEnd()
		{
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002314")]
		[Address(RVA = "0x363470", Offset = "0x362870", VA = "0x10363470")]
		internal object ReadValue(InternalPrimitiveTypeE code)
		{
			return null;
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002315")]
		[Address(RVA = "0x35EF40", Offset = "0x35E340", VA = "0x1035EF40")]
		private ObjectProgress GetOp()
		{
			return null;
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002316")]
		[Address(RVA = "0x35EFD0", Offset = "0x35E3D0", VA = "0x1035EFD0")]
		private void PutOp(ObjectProgress op)
		{
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002317")]
		[Address(RVA = "0x363E20", Offset = "0x363220", VA = "0x10363E20")]
		static __BinaryParser()
		{
		}

		// Token: 0x04001487 RID: 5255
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001487")]
		internal ObjectReader objectReader;

		// Token: 0x04001488 RID: 5256
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001488")]
		internal Stream input;

		// Token: 0x04001489 RID: 5257
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001489")]
		internal long topId;

		// Token: 0x0400148A RID: 5258
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400148A")]
		internal long headerId;

		// Token: 0x0400148B RID: 5259
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400148B")]
		internal SizedArray objectMapIdTable;

		// Token: 0x0400148C RID: 5260
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400148C")]
		internal SizedArray assemIdToAssemblyTable;

		// Token: 0x0400148D RID: 5261
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400148D")]
		internal SerStack stack;

		// Token: 0x0400148E RID: 5262
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400148E")]
		internal BinaryTypeEnum expectedType;

		// Token: 0x0400148F RID: 5263
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400148F")]
		internal object expectedTypeInformation;

		// Token: 0x04001490 RID: 5264
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001490")]
		internal ParseRecord PRS;

		// Token: 0x04001491 RID: 5265
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001491")]
		private BinaryAssemblyInfo systemAssemblyInfo;

		// Token: 0x04001492 RID: 5266
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001492")]
		private BinaryReader dataReader;

		// Token: 0x04001493 RID: 5267
		[Token(Token = "0x4001493")]
		private static Encoding encoding;

		// Token: 0x04001494 RID: 5268
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001494")]
		private SerStack opPool;

		// Token: 0x04001495 RID: 5269
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001495")]
		private BinaryObject binaryObject;

		// Token: 0x04001496 RID: 5270
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001496")]
		private BinaryObjectWithMap bowm;

		// Token: 0x04001497 RID: 5271
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001497")]
		private BinaryObjectWithMapTyped bowmt;

		// Token: 0x04001498 RID: 5272
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001498")]
		internal BinaryObjectString objectString;

		// Token: 0x04001499 RID: 5273
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4001499")]
		internal BinaryCrossAppDomainString crossAppDomainString;

		// Token: 0x0400149A RID: 5274
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400149A")]
		internal MemberPrimitiveTyped memberPrimitiveTyped;

		// Token: 0x0400149B RID: 5275
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400149B")]
		private byte[] byteBuffer;

		// Token: 0x0400149C RID: 5276
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400149C")]
		internal MemberPrimitiveUnTyped memberPrimitiveUnTyped;

		// Token: 0x0400149D RID: 5277
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400149D")]
		internal MemberReference memberReference;

		// Token: 0x0400149E RID: 5278
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400149E")]
		internal ObjectNull objectNull;

		// Token: 0x0400149F RID: 5279
		[Token(Token = "0x400149F")]
		internal static MessageEnd messageEnd;
	}
}
