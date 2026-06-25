using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Manages the execution context for the current thread. This class cannot be inherited.</summary>
	// Token: 0x0200030F RID: 783
	[Token(Token = "0x200030F")]
	[Serializable]
	public sealed class ExecutionContext : IDisposable, ISerializable
	{
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x00012588 File Offset: 0x00010788
		// (set) Token: 0x06001BB6 RID: 7094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003C9")]
		internal bool isNewCapture
		{
			[Token(Token = "0x6001BB5")]
			[Address(RVA = "0x886140", Offset = "0x885540", VA = "0x10886140")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001BB6")]
			[Address(RVA = "0x886170", Offset = "0x885570", VA = "0x10886170")]
			set
			{
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000125A0 File Offset: 0x000107A0
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003CA")]
		internal bool isFlowSuppressed
		{
			[Token(Token = "0x6001BB7")]
			[Address(RVA = "0x886130", Offset = "0x885530", VA = "0x10886130")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6001BB8")]
			[Address(RVA = "0x886150", Offset = "0x885550", VA = "0x10886150")]
			set
			{
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003CB")]
		internal static ExecutionContext PreAllocatedDefault
		{
			[Token(Token = "0x6001BB9")]
			[Address(RVA = "0x886090", Offset = "0x885490", VA = "0x10886090")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x000125B8 File Offset: 0x000107B8
		[Token(Token = "0x170003CC")]
		internal bool IsPreAllocatedDefault
		{
			[Token(Token = "0x6001BBA")]
			[Address(RVA = "0x886030", Offset = "0x885430", VA = "0x10886030")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BBB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal ExecutionContext()
		{
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BBC")]
		[Address(RVA = "0x885FA0", Offset = "0x8853A0", VA = "0x10885FA0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal ExecutionContext(bool isPreAllocatedDefault)
		{
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BBD")]
		[Address(RVA = "0x8852D0", Offset = "0x8846D0", VA = "0x108852D0")]
		internal static object GetLocalValue(IAsyncLocal local)
		{
			return null;
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BBE")]
		[Address(RVA = "0x885D10", Offset = "0x885110", VA = "0x10885D10")]
		internal static void SetLocalValue(IAsyncLocal local, object newValue, bool needChangeNotifications)
		{
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BBF")]
		[Address(RVA = "0x885480", Offset = "0x884880", VA = "0x10885480")]
		[HandleProcessCorruptedStateExceptions]
		internal static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current)
		{
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003CD")]
		internal LogicalCallContext LogicalCallContext
		{
			[Token(Token = "0x6001BC0")]
			[Address(RVA = "0x886040", Offset = "0x885440", VA = "0x10886040")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BC1")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003CE")]
		internal IllogicalCallContext IllogicalCallContext
		{
			[Token(Token = "0x6001BC2")]
			[Address(RVA = "0x885FE0", Offset = "0x8853E0", VA = "0x10885FE0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BC3")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003CF")]
		internal SynchronizationContext SynchronizationContext
		{
			[Token(Token = "0x6001BC4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BC5")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			set
			{
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003D0")]
		internal SynchronizationContext SynchronizationContextNoFlow
		{
			[Token(Token = "0x6001BC6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001BC7")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			set
			{
			}
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.ExecutionContext" /> class.</summary>
		// Token: 0x06001BC8 RID: 7112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BC8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public void Dispose()
		{
		}

		/// <summary>Runs a method in a specified execution context on the current thread.</summary>
		/// <param name="executionContext">The <see cref="T:System.Threading.ExecutionContext" /> to set.</param>
		/// <param name="callback">A <see cref="T:System.Threading.ContextCallback" /> delegate that represents the method to be run in the provided execution context.</param>
		/// <param name="state">The object to pass to the callback method.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="executionContext" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="executionContext" /> was not acquired through a capture operation.  
		/// -or-  
		/// <paramref name="executionContext" /> has already been used as the argument to a <see cref="M:System.Threading.ExecutionContext.Run(System.Threading.ExecutionContext,System.Threading.ContextCallback,System.Object)" /> call.</exception>
		// Token: 0x06001BC9 RID: 7113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BC9")]
		[Address(RVA = "0x885A60", Offset = "0x884E60", VA = "0x10885A60")]
		public static void Run(ExecutionContext executionContext, ContextCallback callback, object state)
		{
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BCA")]
		[Address(RVA = "0x885B30", Offset = "0x884F30", VA = "0x10885B30")]
		[FriendAccessAllowed]
		internal static void Run(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx)
		{
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BCB")]
		[Address(RVA = "0x885800", Offset = "0x884C00", VA = "0x10885800")]
		[HandleProcessCorruptedStateExceptions]
		internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx)
		{
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BCC")]
		[Address(RVA = "0x8851E0", Offset = "0x8845E0", VA = "0x108851E0")]
		internal static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw)
		{
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BCD")]
		[Address(RVA = "0x8851A0", Offset = "0x8845A0", VA = "0x108851A0")]
		private static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw)
		{
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000125D0 File Offset: 0x000107D0
		[Token(Token = "0x6001BCE")]
		[Address(RVA = "0x885B80", Offset = "0x884F80", VA = "0x10885B80")]
		[HandleProcessCorruptedStateExceptions]
		internal static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx)
		{
			return default(ExecutionContextSwitcher);
		}

		/// <summary>Creates a copy of the current execution context.</summary>
		/// <returns>An <see cref="T:System.Threading.ExecutionContext" /> object representing the current execution context.</returns>
		/// <exception cref="T:System.InvalidOperationException">This context cannot be copied because it is used. Only newly captured contexts can be copied.</exception>
		// Token: 0x06001BCF RID: 7119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BCF")]
		[Address(RVA = "0x884F30", Offset = "0x884330", VA = "0x10884F30")]
		public ExecutionContext CreateCopy()
		{
			return null;
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BD0")]
		[Address(RVA = "0x885040", Offset = "0x884440", VA = "0x10885040")]
		internal ExecutionContext CreateMutableCopy()
		{
			return null;
		}

		/// <summary>Indicates whether the flow of the execution context is currently suppressed.</summary>
		/// <returns>
		///   <see langword="true" /> if the flow is suppressed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001BD1 RID: 7121 RVA: 0x000125E8 File Offset: 0x000107E8
		[Token(Token = "0x6001BD1")]
		[Address(RVA = "0x885450", Offset = "0x884850", VA = "0x10885450")]
		public static bool IsFlowSuppressed()
		{
			return default(bool);
		}

		/// <summary>Captures the execution context from the current thread.</summary>
		/// <returns>An <see cref="T:System.Threading.ExecutionContext" /> object representing the execution context for the current thread.</returns>
		// Token: 0x06001BD2 RID: 7122 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BD2")]
		[Address(RVA = "0x884ED0", Offset = "0x8842D0", VA = "0x10884ED0")]
		public static ExecutionContext Capture()
		{
			return null;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BD3")]
		[Address(RVA = "0x885270", Offset = "0x884670", VA = "0x10885270")]
		[FriendAccessAllowed]
		internal static ExecutionContext FastCapture()
		{
			return null;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001BD4")]
		[Address(RVA = "0x884D40", Offset = "0x884140", VA = "0x10884D40")]
		internal static ExecutionContext Capture(ref StackCrawlMark stackMark, ExecutionContext.CaptureOptions options)
		{
			return null;
		}

		/// <summary>Sets the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the logical context information needed to recreate an instance of the current execution context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to be populated with serialization information.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure representing the destination context of the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06001BD5 RID: 7125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BD5")]
		[Address(RVA = "0x885350", Offset = "0x884750", VA = "0x10885350", Slot = "5")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001BD6")]
		[Address(RVA = "0x885EE0", Offset = "0x8852E0", VA = "0x10885EE0")]
		private ExecutionContext(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x00012600 File Offset: 0x00010800
		[Token(Token = "0x6001BD7")]
		[Address(RVA = "0x885400", Offset = "0x884800", VA = "0x10885400")]
		internal bool IsDefaultFTContext(bool ignoreSyncCtx)
		{
			return default(bool);
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001BD8")]
		[Address(RVA = "0x885E90", Offset = "0x885290", VA = "0x10885E90")]
		static ExecutionContext()
		{
		}

		// Token: 0x04000F8F RID: 3983
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000F8F")]
		private SynchronizationContext _syncContext;

		// Token: 0x04000F90 RID: 3984
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000F90")]
		private SynchronizationContext _syncContextNoFlow;

		// Token: 0x04000F91 RID: 3985
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F91")]
		private LogicalCallContext _logicalCallContext;

		// Token: 0x04000F92 RID: 3986
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000F92")]
		private IllogicalCallContext _illogicalCallContext;

		// Token: 0x04000F93 RID: 3987
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F93")]
		private ExecutionContext.Flags _flags;

		// Token: 0x04000F94 RID: 3988
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000F94")]
		private Dictionary<IAsyncLocal, object> _localValues;

		// Token: 0x04000F95 RID: 3989
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000F95")]
		private List<IAsyncLocal> _localChangeNotifications;

		// Token: 0x04000F96 RID: 3990
		[Token(Token = "0x4000F96")]
		private static readonly ExecutionContext s_dummyDefaultEC;

		// Token: 0x02000310 RID: 784
		[Token(Token = "0x2000310")]
		private enum Flags
		{
			// Token: 0x04000F98 RID: 3992
			[Token(Token = "0x4000F98")]
			None,
			// Token: 0x04000F99 RID: 3993
			[Token(Token = "0x4000F99")]
			IsNewCapture,
			// Token: 0x04000F9A RID: 3994
			[Token(Token = "0x4000F9A")]
			IsFlowSuppressed,
			// Token: 0x04000F9B RID: 3995
			[Token(Token = "0x4000F9B")]
			IsPreAllocatedDefault = 4
		}

		// Token: 0x02000311 RID: 785
		[Token(Token = "0x2000311")]
		internal struct Reader
		{
			// Token: 0x06001BD9 RID: 7129 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001BD9")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			public Reader(ExecutionContext ec)
			{
			}

			// Token: 0x06001BDA RID: 7130 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001BDA")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			public ExecutionContext DangerousGetRawExecutionContext()
			{
				return null;
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06001BDB RID: 7131 RVA: 0x00012618 File Offset: 0x00010818
			[Token(Token = "0x170003D1")]
			public bool IsNull
			{
				[Token(Token = "0x6001BDB")]
				[Address(RVA = "0x246D30", Offset = "0x246130", VA = "0x10246D30")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06001BDC RID: 7132 RVA: 0x00012630 File Offset: 0x00010830
			[Token(Token = "0x6001BDC")]
			[Address(RVA = "0x889910", Offset = "0x888D10", VA = "0x10889910")]
			public bool IsDefaultFTContext(bool ignoreSyncCtx)
			{
				return default(bool);
			}

			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x06001BDD RID: 7133 RVA: 0x00012648 File Offset: 0x00010848
			[Token(Token = "0x170003D2")]
			public bool IsFlowSuppressed
			{
				[Token(Token = "0x6001BDD")]
				[Address(RVA = "0x889970", Offset = "0x888D70", VA = "0x10889970")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x06001BDE RID: 7134 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170003D3")]
			public SynchronizationContext SynchronizationContext
			{
				[Token(Token = "0x6001BDE")]
				[Address(RVA = "0x889A10", Offset = "0x888E10", VA = "0x10889A10")]
				get
				{
					return null;
				}
			}

			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x06001BDF RID: 7135 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170003D4")]
			public SynchronizationContext SynchronizationContextNoFlow
			{
				[Token(Token = "0x6001BDF")]
				[Address(RVA = "0x8899F0", Offset = "0x888DF0", VA = "0x108899F0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x00012660 File Offset: 0x00010860
			[Token(Token = "0x170003D5")]
			public LogicalCallContext.Reader LogicalCallContext
			{
				[Token(Token = "0x6001BE0")]
				[Address(RVA = "0x889990", Offset = "0x888D90", VA = "0x10889990")]
				get
				{
					return default(LogicalCallContext.Reader);
				}
			}

			// Token: 0x06001BE1 RID: 7137 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6001BE1")]
			[Address(RVA = "0x889880", Offset = "0x888C80", VA = "0x10889880")]
			public object GetLocalValue(IAsyncLocal local)
			{
				return null;
			}

			// Token: 0x06001BE2 RID: 7138 RVA: 0x00012678 File Offset: 0x00010878
			[Token(Token = "0x6001BE2")]
			[Address(RVA = "0x8898E0", Offset = "0x888CE0", VA = "0x108898E0")]
			public bool HasSameLocalValues(ExecutionContext other)
			{
				return default(bool);
			}

			// Token: 0x04000F9C RID: 3996
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000F9C")]
			private ExecutionContext m_ec;
		}

		// Token: 0x02000312 RID: 786
		[Token(Token = "0x2000312")]
		[Flags]
		internal enum CaptureOptions
		{
			// Token: 0x04000F9E RID: 3998
			[Token(Token = "0x4000F9E")]
			None = 0,
			// Token: 0x04000F9F RID: 3999
			[Token(Token = "0x4000F9F")]
			IgnoreSyncCtx = 1,
			// Token: 0x04000FA0 RID: 4000
			[Token(Token = "0x4000FA0")]
			OptimizeDefaultCase = 2
		}
	}
}
