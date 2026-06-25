using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000440 RID: 1088
	[Token(Token = "0x2000440")]
	internal sealed class ReadObjectInfo
	{
		// Token: 0x0600228A RID: 8842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600228A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal ReadObjectInfo()
		{
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600228B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void ObjectEnd()
		{
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600228C")]
		[Address(RVA = "0x66F160", Offset = "0x66E560", VA = "0x1066F160")]
		internal void PrepareForReuse()
		{
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600228D")]
		[Address(RVA = "0x66E070", Offset = "0x66D470", VA = "0x1066E070")]
		internal static ReadObjectInfo Create(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			return null;
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600228E")]
		[Address(RVA = "0x66EEE0", Offset = "0x66E2E0", VA = "0x1066EEE0")]
		internal void Init(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600228F")]
		[Address(RVA = "0x66DFE0", Offset = "0x66D3E0", VA = "0x1066DFE0")]
		internal static ReadObjectInfo Create(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			return null;
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002290")]
		[Address(RVA = "0x66EF30", Offset = "0x66E330", VA = "0x1066EF30")]
		internal void Init(Type objectType, string[] memberNames, Type[] memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002291")]
		[Address(RVA = "0x66ECE0", Offset = "0x66E0E0", VA = "0x1066ECE0")]
		private void InitReadConstructor(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context)
		{
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002292")]
		[Address(RVA = "0x66EE80", Offset = "0x66E280", VA = "0x1066EE80")]
		private void InitSiRead()
		{
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002293")]
		[Address(RVA = "0x66EC90", Offset = "0x66E090", VA = "0x1066EC90")]
		private void InitNoMembers()
		{
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002294")]
		[Address(RVA = "0x66EA80", Offset = "0x66DE80", VA = "0x1066EA80")]
		private void InitMemberInfo()
		{
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002295")]
		[Address(RVA = "0x66E0D0", Offset = "0x66D4D0", VA = "0x1066E0D0")]
		internal MemberInfo GetMemberInfo(string name)
		{
			return null;
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002296")]
		[Address(RVA = "0x66E8C0", Offset = "0x66DCC0", VA = "0x1066E8C0")]
		internal Type GetType(string name)
		{
			return null;
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002297")]
		[Address(RVA = "0x66DF50", Offset = "0x66D350", VA = "0x1066DF50")]
		internal void AddValue(string name, object value, ref SerializationInfo si, ref object[] memberData)
		{
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002298")]
		[Address(RVA = "0x66E9E0", Offset = "0x66DDE0", VA = "0x1066E9E0")]
		internal void InitDataStore(ref SerializationInfo si, ref object[] memberData)
		{
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002299")]
		[Address(RVA = "0x66F170", Offset = "0x66E570", VA = "0x1066F170")]
		internal void RecordFixup(long objectId, string name, long idRef)
		{
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600229A")]
		[Address(RVA = "0x66EFA0", Offset = "0x66E3A0", VA = "0x1066EFA0")]
		internal void PopulateObjectMembers(object obj, object[] memberData)
		{
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x00014790 File Offset: 0x00012990
		[Token(Token = "0x600229B")]
		[Address(RVA = "0x66F020", Offset = "0x66E420", VA = "0x1066F020")]
		private int Position(string name)
		{
			return 0;
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600229C")]
		[Address(RVA = "0x66E3B0", Offset = "0x66D7B0", VA = "0x1066E3B0")]
		internal Type[] GetMemberTypes(string[] inMemberNames, Type objectType)
		{
			return null;
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600229D")]
		[Address(RVA = "0x66E250", Offset = "0x66D650", VA = "0x1066E250")]
		internal Type GetMemberType(MemberInfo objMember)
		{
			return null;
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600229E")]
		[Address(RVA = "0x66E860", Offset = "0x66DC60", VA = "0x1066E860")]
		private static ReadObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit)
		{
			return null;
		}

		// Token: 0x04001439 RID: 5177
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001439")]
		internal int objectInfoId;

		// Token: 0x0400143A RID: 5178
		[Token(Token = "0x400143A")]
		internal static int readObjectInfoCounter;

		// Token: 0x0400143B RID: 5179
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400143B")]
		internal Type objectType;

		// Token: 0x0400143C RID: 5180
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400143C")]
		internal ObjectManager objectManager;

		// Token: 0x0400143D RID: 5181
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400143D")]
		internal int count;

		// Token: 0x0400143E RID: 5182
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400143E")]
		internal bool isSi;

		// Token: 0x0400143F RID: 5183
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400143F")]
		internal bool isNamed;

		// Token: 0x04001440 RID: 5184
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001440")]
		internal bool isTyped;

		// Token: 0x04001441 RID: 5185
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001441")]
		internal bool bSimpleAssembly;

		// Token: 0x04001442 RID: 5186
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001442")]
		internal SerObjectInfoCache cache;

		// Token: 0x04001443 RID: 5187
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001443")]
		internal string[] wireMemberNames;

		// Token: 0x04001444 RID: 5188
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001444")]
		internal Type[] wireMemberTypes;

		// Token: 0x04001445 RID: 5189
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001445")]
		private int lastPosition;

		// Token: 0x04001446 RID: 5190
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001446")]
		internal ISerializationSurrogate serializationSurrogate;

		// Token: 0x04001447 RID: 5191
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001447")]
		internal StreamingContext context;

		// Token: 0x04001448 RID: 5192
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001448")]
		internal List<Type> memberTypesList;

		// Token: 0x04001449 RID: 5193
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001449")]
		internal SerObjectInfoInit serObjectInfoInit;

		// Token: 0x0400144A RID: 5194
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400144A")]
		internal IFormatterConverter formatterConverter;
	}
}
