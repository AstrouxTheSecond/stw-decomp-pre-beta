using System;
using System.Reflection;
using Cpp2IlInjected;

namespace UnityEngine.Events
{
	// Token: 0x02000128 RID: 296
	[Token(Token = "0x2000128")]
	[Serializable]
	internal class PersistentCall
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000192")]
		public Object target
		{
			[Token(Token = "0x6000786")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000193")]
		public string methodName
		{
			[Token(Token = "0x6000787")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00006108 File Offset: 0x00004308
		[Token(Token = "0x17000194")]
		public PersistentListenerMode mode
		{
			[Token(Token = "0x6000788")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return PersistentListenerMode.EventDefined;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000195")]
		public ArgumentCache arguments
		{
			[Token(Token = "0x6000789")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00006120 File Offset: 0x00004320
		[Token(Token = "0x600078A")]
		[Address(RVA = "0xA9B480", Offset = "0xA9A880", VA = "0x10A9B480")]
		public bool IsValid()
		{
			return default(bool);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600078B")]
		[Address(RVA = "0xA9B150", Offset = "0xA9A550", VA = "0x10A9B150")]
		public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent)
		{
			return null;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600078C")]
		[Address(RVA = "0xA9ACD0", Offset = "0xA9A0D0", VA = "0x10A9ACD0")]
		private static BaseInvokableCall GetObjectCall(Object target, MethodInfo method, ArgumentCache arguments)
		{
			return null;
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600078D")]
		[Address(RVA = "0xA9B500", Offset = "0xA9A900", VA = "0x10A9B500")]
		public PersistentCall()
		{
		}

		// Token: 0x04000451 RID: 1105
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000451")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24800", Offset = "0x23C00")]
		private Object m_Target;

		// Token: 0x04000452 RID: 1106
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000452")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24880", Offset = "0x23C80")]
		private string m_MethodName;

		// Token: 0x04000453 RID: 1107
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000453")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24940", Offset = "0x23D40")]
		private PersistentListenerMode m_Mode;

		// Token: 0x04000454 RID: 1108
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000454")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x249C0", Offset = "0x23DC0")]
		private ArgumentCache m_Arguments;

		// Token: 0x04000455 RID: 1109
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000455")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24A00", Offset = "0x23E00")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24A00", Offset = "0x23E00")]
		private UnityEventCallState m_CallState;
	}
}
