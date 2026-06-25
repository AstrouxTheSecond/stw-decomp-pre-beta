using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Events
{
	// Token: 0x0200012B RID: 299
	[Token(Token = "0x200012B")]
	[UsedByNativeCode]
	[Serializable]
	public abstract class UnityEventBase : ISerializationCallbackReceiver
	{
		// Token: 0x06000796 RID: 1942 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000796")]
		[Address(RVA = "0xA9CE30", Offset = "0xA9C230", VA = "0x10A9CE30")]
		protected UnityEventBase()
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000797")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000798")]
		[Address(RVA = "0xA9C560", Offset = "0xA9B960", VA = "0x10A9C560", Slot = "5")]
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		// Token: 0x06000799 RID: 1945
		[Token(Token = "0x6000799")]
		[Address(Slot = "6")]
		protected abstract MethodInfo FindMethod_Impl(string name, object targetObj);

		// Token: 0x0600079A RID: 1946
		[Token(Token = "0x600079A")]
		[Address(Slot = "7")]
		internal abstract BaseInvokableCall GetDelegate(object target, MethodInfo theFunction);

		// Token: 0x0600079B RID: 1947 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600079B")]
		[Address(RVA = "0xA9C5C0", Offset = "0xA9B9C0", VA = "0x10A9C5C0")]
		internal MethodInfo FindMethod(PersistentCall call)
		{
			return null;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600079C")]
		[Address(RVA = "0xA9C6F0", Offset = "0xA9BAF0", VA = "0x10A9C6F0")]
		internal MethodInfo FindMethod(string name, object listener, PersistentListenerMode mode, Type argumentType)
		{
			return null;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079D")]
		[Address(RVA = "0xA9C560", Offset = "0xA9B960", VA = "0x10A9C560")]
		private void DirtyPersistentCalls()
		{
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079E")]
		[Address(RVA = "0xA9CC30", Offset = "0xA9C030", VA = "0x10A9CC30")]
		private void RebuildPersistentCallsIfNeeded()
		{
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079F")]
		[Address(RVA = "0xA9C500", Offset = "0xA9B900", VA = "0x10A9C500")]
		internal void AddCall(BaseInvokableCall call)
		{
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007A0")]
		[Address(RVA = "0xA9CC60", Offset = "0xA9C060", VA = "0x10A9CC60")]
		protected void RemoveListener(object targetObj, MethodInfo method)
		{
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007A1")]
		[Address(RVA = "0xA9CB80", Offset = "0xA9BF80", VA = "0x10A9CB80")]
		internal List<BaseInvokableCall> PrepareInvoke()
		{
			return null;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007A2")]
		[Address(RVA = "0xA9CDC0", Offset = "0xA9C1C0", VA = "0x10A9CDC0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0xA9CA30", Offset = "0xA9BE30", VA = "0x10A9CA30")]
		public static MethodInfo GetValidMethodInfo(object obj, string functionName, Type[] argumentTypes)
		{
			return null;
		}

		// Token: 0x0400045B RID: 1115
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400045B")]
		private InvokableCallList m_Calls;

		// Token: 0x0400045C RID: 1116
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400045C")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24C90", Offset = "0x24090")]
		private PersistentCallGroup m_PersistentCalls;

		// Token: 0x0400045D RID: 1117
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400045D")]
		private bool m_CallsDirty;
	}
}
