using System;
using System.Reflection;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000150 RID: 336
	[Token(Token = "0x2000150")]
	[Serializable]
	internal class UnitySerializationHolder : ISerializable, IObjectReference
	{
		// Token: 0x06000D76 RID: 3446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D76")]
		[Address(RVA = "0xFF9430", Offset = "0xFF8830", VA = "0x10FF9430")]
		internal static void GetUnitySerializationInfo(SerializationInfo info, Missing missing)
		{
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D77")]
		[Address(RVA = "0xFF89C0", Offset = "0xFF7DC0", VA = "0x10FF89C0")]
		internal static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type)
		{
			return null;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D78")]
		[Address(RVA = "0xFF95A0", Offset = "0xFF89A0", VA = "0x10FF95A0")]
		internal Type MakeElementTypes(Type type)
		{
			return null;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D79")]
		[Address(RVA = "0xFF90B0", Offset = "0xFF84B0", VA = "0x10FF90B0")]
		internal static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type)
		{
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7A")]
		[Address(RVA = "0xFF94B0", Offset = "0xFF88B0", VA = "0x10FF94B0")]
		internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly)
		{
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7B")]
		[Address(RVA = "0xFF9700", Offset = "0xFF8B00", VA = "0x10FF9700")]
		internal UnitySerializationHolder(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7C")]
		[Address(RVA = "0xFF9670", Offset = "0xFF8A70", VA = "0x10FF9670")]
		private void ThrowInsufficientInformation(string field)
		{
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D7D")]
		[Address(RVA = "0xFF8BA0", Offset = "0xFF7FA0", VA = "0x10FF8BA0", Slot = "6")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000D7E")]
		[Address(RVA = "0xFF8C00", Offset = "0xFF8000", VA = "0x10FF8C00", Slot = "7")]
		public virtual object GetRealObject(StreamingContext context)
		{
			return null;
		}

		// Token: 0x04000557 RID: 1367
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000557")]
		private Type[] m_instantiation;

		// Token: 0x04000558 RID: 1368
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000558")]
		private int[] m_elementTypes;

		// Token: 0x04000559 RID: 1369
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000559")]
		private int m_genericParameterPosition;

		// Token: 0x0400055A RID: 1370
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400055A")]
		private Type m_declaringType;

		// Token: 0x0400055B RID: 1371
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400055B")]
		private MethodBase m_declaringMethod;

		// Token: 0x0400055C RID: 1372
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400055C")]
		private string m_data;

		// Token: 0x0400055D RID: 1373
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400055D")]
		private string m_assemblyName;

		// Token: 0x0400055E RID: 1374
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400055E")]
		private int m_unityType;
	}
}
