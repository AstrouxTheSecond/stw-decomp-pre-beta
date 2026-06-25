using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D0 RID: 1232
	[Token(Token = "0x20004D0")]
	[Serializable]
	[StructLayout(0)]
	internal class MonoMethodMessage : IMethodCallMessage, IMethodMessage, IMessage, IMethodReturnMessage, IInternalMessage
	{
		// Token: 0x060025FE RID: 9726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025FE")]
		[Address(RVA = "0x5F6E40", Offset = "0x5F6240", VA = "0x105F6E40")]
		internal void InitMessage(MonoMethod method, object[] out_args)
		{
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60025FF")]
		[Address(RVA = "0x5F7140", Offset = "0x5F6540", VA = "0x105F7140")]
		public MonoMethodMessage(MethodBase method, object[] out_args)
		{
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002600")]
		[Address(RVA = "0x5F71E0", Offset = "0x5F65E0", VA = "0x105F71E0")]
		internal MonoMethodMessage(MethodInfo minfo, object[] in_args, object[] out_args)
		{
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002601")]
		[Address(RVA = "0x5F6DA0", Offset = "0x5F61A0", VA = "0x105F6DA0")]
		private static MethodInfo GetMethodInfo(Type type, string methodName)
		{
			return null;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002602")]
		[Address(RVA = "0x5F72E0", Offset = "0x5F66E0", VA = "0x105F72E0")]
		public MonoMethodMessage(Type type, string methodName, object[] in_args)
		{
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000580")]
		public IDictionary Properties
		{
			[Token(Token = "0x6002603")]
			[Address(RVA = "0x5F7770", Offset = "0x5F6B70", VA = "0x105F7770", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x00015138 File Offset: 0x00013338
		[Token(Token = "0x17000581")]
		public int ArgCount
		{
			[Token(Token = "0x6002604")]
			[Address(RVA = "0x5F73C0", Offset = "0x5F67C0", VA = "0x105F73C0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000582")]
		public object[] Args
		{
			[Token(Token = "0x6002605")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000583")]
		public LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x6002606")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "6")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002607")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000584")]
		public MethodBase MethodBase
		{
			[Token(Token = "0x6002608")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000585")]
		public string MethodName
		{
			[Token(Token = "0x6002609")]
			[Address(RVA = "0x5F7460", Offset = "0x5F6860", VA = "0x105F7460", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000586")]
		public object MethodSignature
		{
			[Token(Token = "0x600260A")]
			[Address(RVA = "0x5F74D0", Offset = "0x5F68D0", VA = "0x105F74D0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000587")]
		public string TypeName
		{
			[Token(Token = "0x600260B")]
			[Address(RVA = "0x5F77C0", Offset = "0x5F6BC0", VA = "0x105F77C0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600260D RID: 9741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000588")]
		public string Uri
		{
			[Token(Token = "0x600260C")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "19")]
			get
			{
				return null;
			}
			[Token(Token = "0x600260D")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0", Slot = "20")]
			set
			{
			}
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600260E")]
		[Address(RVA = "0x5F6D70", Offset = "0x5F6170", VA = "0x105F6D70", Slot = "12")]
		public object GetArg(int arg_num)
		{
			return null;
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000589")]
		public Exception Exception
		{
			[Token(Token = "0x600260F")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "14")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06002610 RID: 9744 RVA: 0x00015150 File Offset: 0x00013350
		[Token(Token = "0x1700058A")]
		public int OutArgCount
		{
			[Token(Token = "0x6002610")]
			[Address(RVA = "0x5F75E0", Offset = "0x5F69E0", VA = "0x105F75E0", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700058B")]
		public object[] OutArgs
		{
			[Token(Token = "0x6002611")]
			[Address(RVA = "0x5F7640", Offset = "0x5F6A40", VA = "0x105F7640", Slot = "15")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06002612 RID: 9746 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700058C")]
		public object ReturnValue
		{
			[Token(Token = "0x6002612")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700058D")]
		Identity IInternalMessage.TargetIdentity
		{
			[Token(Token = "0x6002613")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970", Slot = "17")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002614")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50", Slot = "18")]
			set
			{
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002615 RID: 9749 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700058E")]
		public AsyncResult AsyncResult
		{
			[Token(Token = "0x6002615")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06002616 RID: 9750 RVA: 0x00015168 File Offset: 0x00013368
		[Token(Token = "0x1700058F")]
		internal CallType CallType
		{
			[Token(Token = "0x6002616")]
			[Address(RVA = "0x5F73F0", Offset = "0x5F67F0", VA = "0x105F73F0")]
			get
			{
				return CallType.Sync;
			}
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x00015180 File Offset: 0x00013380
		[Token(Token = "0x6002617")]
		[Address(RVA = "0x5F7090", Offset = "0x5F6490", VA = "0x105F7090")]
		public bool NeedsOutProcessing(out int outCount)
		{
			return default(bool);
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002618")]
		[Address(RVA = "0x5F7100", Offset = "0x5F6500", VA = "0x105F7100")]
		static MonoMethodMessage()
		{
		}

		// Token: 0x04001626 RID: 5670
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001626")]
		private MonoMethod method;

		// Token: 0x04001627 RID: 5671
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001627")]
		private object[] args;

		// Token: 0x04001628 RID: 5672
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001628")]
		private string[] names;

		// Token: 0x04001629 RID: 5673
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001629")]
		private byte[] arg_types;

		// Token: 0x0400162A RID: 5674
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400162A")]
		public LogicalCallContext ctx;

		// Token: 0x0400162B RID: 5675
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400162B")]
		public object rval;

		// Token: 0x0400162C RID: 5676
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400162C")]
		public Exception exc;

		// Token: 0x0400162D RID: 5677
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400162D")]
		private AsyncResult asyncResult;

		// Token: 0x0400162E RID: 5678
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400162E")]
		private CallType call_type;

		// Token: 0x0400162F RID: 5679
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400162F")]
		private string uri;

		// Token: 0x04001630 RID: 5680
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001630")]
		private MCMDictionary properties;

		// Token: 0x04001631 RID: 5681
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4001631")]
		private Type[] methodSignature;

		// Token: 0x04001632 RID: 5682
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001632")]
		private Identity identity;

		// Token: 0x04001633 RID: 5683
		[Token(Token = "0x4001633")]
		internal static string CallContextKey;

		// Token: 0x04001634 RID: 5684
		[Token(Token = "0x4001634")]
		internal static string UriKey;
	}
}
