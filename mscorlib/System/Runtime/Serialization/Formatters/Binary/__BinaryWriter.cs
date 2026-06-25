using System;
using System.Collections;
using System.IO;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200043D RID: 1085
	[Token(Token = "0x200043D")]
	internal sealed class __BinaryWriter
	{
		// Token: 0x06002247 RID: 8775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002247")]
		[Address(RVA = "0x366240", Offset = "0x365640", VA = "0x10366240")]
		internal __BinaryWriter(Stream sout, ObjectWriter objectWriter, FormatterTypeStyle formatterTypeStyle)
		{
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002248")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void WriteBegin()
		{
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002249")]
		[Address(RVA = "0x3646B0", Offset = "0x363AB0", VA = "0x103646B0")]
		internal void WriteEnd()
		{
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224A")]
		[Address(RVA = "0x364480", Offset = "0x363880", VA = "0x10364480")]
		internal void WriteBoolean(bool value)
		{
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224B")]
		[Address(RVA = "0x3644B0", Offset = "0x3638B0", VA = "0x103644B0")]
		internal void WriteByte(byte value)
		{
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224C")]
		[Address(RVA = "0x3644E0", Offset = "0x3638E0", VA = "0x103644E0")]
		private void WriteBytes(byte[] value)
		{
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224D")]
		[Address(RVA = "0x364510", Offset = "0x363910", VA = "0x10364510")]
		private void WriteBytes(byte[] byteA, int offset, int size)
		{
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224E")]
		[Address(RVA = "0x364550", Offset = "0x363950", VA = "0x10364550")]
		internal void WriteChar(char value)
		{
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600224F")]
		[Address(RVA = "0x364580", Offset = "0x363980", VA = "0x10364580")]
		internal void WriteChars(char[] value)
		{
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002250")]
		[Address(RVA = "0x3645E0", Offset = "0x3639E0", VA = "0x103645E0")]
		internal void WriteDecimal(decimal value)
		{
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002251")]
		[Address(RVA = "0x365920", Offset = "0x364D20", VA = "0x10365920")]
		internal void WriteSingle(float value)
		{
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002252")]
		[Address(RVA = "0x364670", Offset = "0x363A70", VA = "0x10364670")]
		internal void WriteDouble(double value)
		{
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002253")]
		[Address(RVA = "0x3646E0", Offset = "0x363AE0", VA = "0x103646E0")]
		internal void WriteInt16(short value)
		{
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002254")]
		[Address(RVA = "0x364710", Offset = "0x363B10", VA = "0x10364710")]
		internal void WriteInt32(int value)
		{
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002255")]
		[Address(RVA = "0x3645B0", Offset = "0x3639B0", VA = "0x103645B0")]
		internal void WriteInt64(long value)
		{
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002256")]
		[Address(RVA = "0x3644B0", Offset = "0x3638B0", VA = "0x103644B0")]
		internal void WriteSByte(sbyte value)
		{
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002257")]
		[Address(RVA = "0x365960", Offset = "0x364D60", VA = "0x10365960")]
		internal void WriteString(string value)
		{
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002258")]
		[Address(RVA = "0x3645B0", Offset = "0x3639B0", VA = "0x103645B0")]
		internal void WriteTimeSpan(TimeSpan value)
		{
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002259")]
		[Address(RVA = "0x3645B0", Offset = "0x3639B0", VA = "0x103645B0")]
		internal void WriteDateTime(DateTime value)
		{
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225A")]
		[Address(RVA = "0x365990", Offset = "0x364D90", VA = "0x10365990")]
		internal void WriteUInt16(ushort value)
		{
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225B")]
		[Address(RVA = "0x3659C0", Offset = "0x364DC0", VA = "0x103659C0")]
		internal void WriteUInt32(uint value)
		{
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225C")]
		[Address(RVA = "0x3659F0", Offset = "0x364DF0", VA = "0x103659F0")]
		internal void WriteUInt64(ulong value)
		{
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void WriteObjectEnd(NameInfo memberNameInfo, NameInfo typeNameInfo)
		{
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225E")]
		[Address(RVA = "0x365510", Offset = "0x364910", VA = "0x10365510")]
		internal void WriteSerializationHeaderEnd()
		{
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600225F")]
		[Address(RVA = "0x365580", Offset = "0x364980", VA = "0x10365580")]
		internal void WriteSerializationHeader(int topId, int headerId, int minorVersion, int majorVersion)
		{
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002260")]
		[Address(RVA = "0x364D20", Offset = "0x364120", VA = "0x10364D20")]
		internal void WriteMethodCall()
		{
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002261")]
		[Address(RVA = "0x364DA0", Offset = "0x3641A0", VA = "0x10364DA0")]
		internal void WriteMethodReturn()
		{
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002262")]
		[Address(RVA = "0x364FA0", Offset = "0x3643A0", VA = "0x10364FA0")]
		internal void WriteObject(NameInfo nameInfo, NameInfo typeNameInfo, int numMembers, string[] memberNames, Type[] memberTypes, WriteObjectInfo[] memberObjectInfos)
		{
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002263")]
		[Address(RVA = "0x364F10", Offset = "0x364310", VA = "0x10364F10")]
		internal void WriteObjectString(int objectId, string value)
		{
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002264")]
		[Address(RVA = "0x365690", Offset = "0x364A90", VA = "0x10365690")]
		internal void WriteSingleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, Array array)
		{
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002265")]
		[Address(RVA = "0x3641F0", Offset = "0x3635F0", VA = "0x103641F0")]
		private void WriteArrayAsBytes(Array array, int typeLength)
		{
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002266")]
		[Address(RVA = "0x364920", Offset = "0x363D20", VA = "0x10364920")]
		internal void WriteJaggedArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound)
		{
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002267")]
		[Address(RVA = "0x3653E0", Offset = "0x3647E0", VA = "0x103653E0")]
		internal void WriteRectangleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int rank, int[] lengthA, int[] lowerBoundA)
		{
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002268")]
		[Address(RVA = "0x364EF0", Offset = "0x3642F0", VA = "0x10364EF0")]
		internal void WriteObjectByteArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, byte[] byteA)
		{
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002269")]
		[Address(RVA = "0x364C00", Offset = "0x364000", VA = "0x10364C00")]
		internal void WriteMember(NameInfo memberNameInfo, NameInfo typeNameInfo, object value)
		{
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226A")]
		[Address(RVA = "0x364E40", Offset = "0x364240", VA = "0x10364E40")]
		internal void WriteNullMember(NameInfo memberNameInfo, NameInfo typeNameInfo)
		{
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226B")]
		[Address(RVA = "0x364AB0", Offset = "0x363EB0", VA = "0x10364AB0")]
		internal void WriteMemberObjectRef(NameInfo memberNameInfo, int idRef)
		{
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226C")]
		[Address(RVA = "0x364A90", Offset = "0x363E90", VA = "0x10364A90")]
		internal void WriteMemberNested(NameInfo memberNameInfo)
		{
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226D")]
		[Address(RVA = "0x364B50", Offset = "0x363F50", VA = "0x10364B50")]
		internal void WriteMemberString(NameInfo memberNameInfo, NameInfo typeNameInfo, string value)
		{
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226E")]
		[Address(RVA = "0x3647F0", Offset = "0x363BF0", VA = "0x103647F0")]
		internal void WriteItem(NameInfo itemNameInfo, NameInfo typeNameInfo, object value)
		{
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600226F")]
		[Address(RVA = "0x364E20", Offset = "0x364220", VA = "0x10364E20")]
		internal void WriteNullItem(NameInfo itemNameInfo, NameInfo typeNameInfo)
		{
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002270")]
		[Address(RVA = "0x364660", Offset = "0x363A60", VA = "0x10364660")]
		internal void WriteDelayedNullItem()
		{
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002271")]
		[Address(RVA = "0x364740", Offset = "0x363B40", VA = "0x10364740")]
		internal void WriteItemEnd()
		{
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002272")]
		[Address(RVA = "0x364160", Offset = "0x363560", VA = "0x10364160")]
		private void InternalWriteItemNull()
		{
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002273")]
		[Address(RVA = "0x364750", Offset = "0x363B50", VA = "0x10364750")]
		internal void WriteItemObjectRef(NameInfo nameInfo, int idRef)
		{
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002274")]
		[Address(RVA = "0x3643D0", Offset = "0x3637D0", VA = "0x103643D0")]
		internal void WriteAssembly(Type type, string assemblyString, int assemId, bool isNew)
		{
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002275")]
		[Address(RVA = "0x365A20", Offset = "0x364E20", VA = "0x10365A20")]
		internal void WriteValue(InternalPrimitiveTypeE code, object value)
		{
		}

		// Token: 0x0400140F RID: 5135
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400140F")]
		internal Stream sout;

		// Token: 0x04001410 RID: 5136
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001410")]
		internal FormatterTypeStyle formatterTypeStyle;

		// Token: 0x04001411 RID: 5137
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001411")]
		internal Hashtable objectMapTable;

		// Token: 0x04001412 RID: 5138
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001412")]
		internal ObjectWriter objectWriter;

		// Token: 0x04001413 RID: 5139
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001413")]
		internal BinaryWriter dataWriter;

		// Token: 0x04001414 RID: 5140
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001414")]
		internal int m_nestedObjectCount;

		// Token: 0x04001415 RID: 5141
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001415")]
		private int nullCount;

		// Token: 0x04001416 RID: 5142
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001416")]
		internal BinaryMethodCall binaryMethodCall;

		// Token: 0x04001417 RID: 5143
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001417")]
		internal BinaryMethodReturn binaryMethodReturn;

		// Token: 0x04001418 RID: 5144
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001418")]
		internal BinaryObject binaryObject;

		// Token: 0x04001419 RID: 5145
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001419")]
		internal BinaryObjectWithMap binaryObjectWithMap;

		// Token: 0x0400141A RID: 5146
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400141A")]
		internal BinaryObjectWithMapTyped binaryObjectWithMapTyped;

		// Token: 0x0400141B RID: 5147
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400141B")]
		internal BinaryObjectString binaryObjectString;

		// Token: 0x0400141C RID: 5148
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400141C")]
		internal BinaryArray binaryArray;

		// Token: 0x0400141D RID: 5149
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400141D")]
		private byte[] byteBuffer;

		// Token: 0x0400141E RID: 5150
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400141E")]
		private int chunkSize;

		// Token: 0x0400141F RID: 5151
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400141F")]
		internal MemberPrimitiveUnTyped memberPrimitiveUnTyped;

		// Token: 0x04001420 RID: 5152
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001420")]
		internal MemberPrimitiveTyped memberPrimitiveTyped;

		// Token: 0x04001421 RID: 5153
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001421")]
		internal ObjectNull objectNull;

		// Token: 0x04001422 RID: 5154
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4001422")]
		internal MemberReference memberReference;

		// Token: 0x04001423 RID: 5155
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4001423")]
		internal BinaryAssembly binaryAssembly;
	}
}
