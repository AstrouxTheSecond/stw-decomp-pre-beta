using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x02000340 RID: 832
	[Token(Token = "0x2000340")]
	[StructLayout(0)]
	internal sealed class InternalThread : CriticalFinalizerObject
	{
		// Token: 0x06001CE8 RID: 7400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE8")]
		[Address(RVA = "0x8863E0", Offset = "0x8857E0", VA = "0x108863E0")]
		private void Thread_free_internal()
		{
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE9")]
		[Address(RVA = "0x886330", Offset = "0x885730", VA = "0x10886330", Slot = "1")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		protected override void Finalize()
		{
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CEA")]
		[Address(RVA = "0x8863F0", Offset = "0x8857F0", VA = "0x108863F0")]
		public InternalThread()
		{
		}

		// Token: 0x04001016 RID: 4118
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001016")]
		private int lock_thread_id;

		// Token: 0x04001017 RID: 4119
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001017")]
		private IntPtr handle;

		// Token: 0x04001018 RID: 4120
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001018")]
		private IntPtr native_handle;

		// Token: 0x04001019 RID: 4121
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001019")]
		private IntPtr unused3;

		// Token: 0x0400101A RID: 4122
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400101A")]
		private IntPtr name;

		// Token: 0x0400101B RID: 4123
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400101B")]
		private int name_len;

		// Token: 0x0400101C RID: 4124
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400101C")]
		private ThreadState state;

		// Token: 0x0400101D RID: 4125
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400101D")]
		private object abort_exc;

		// Token: 0x0400101E RID: 4126
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400101E")]
		private int abort_state_handle;

		// Token: 0x0400101F RID: 4127
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400101F")]
		internal long thread_id;

		// Token: 0x04001020 RID: 4128
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4001020")]
		private IntPtr debugger_thread;

		// Token: 0x04001021 RID: 4129
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4001021")]
		private UIntPtr static_data;

		// Token: 0x04001022 RID: 4130
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4001022")]
		private IntPtr runtime_thread_info;

		// Token: 0x04001023 RID: 4131
		[Cpp2IlInjected.FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4001023")]
		private object current_appcontext;

		// Token: 0x04001024 RID: 4132
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4001024")]
		private object root_domain_thread;

		// Token: 0x04001025 RID: 4133
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4001025")]
		internal byte[] _serialized_principal;

		// Token: 0x04001026 RID: 4134
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4001026")]
		internal int _serialized_principal_version;

		// Token: 0x04001027 RID: 4135
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4001027")]
		private IntPtr appdomain_refs;

		// Token: 0x04001028 RID: 4136
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4001028")]
		private int interruption_requested;

		// Token: 0x04001029 RID: 4137
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4001029")]
		private IntPtr synch_cs;

		// Token: 0x0400102A RID: 4138
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400102A")]
		internal bool threadpool_thread;

		// Token: 0x0400102B RID: 4139
		[Cpp2IlInjected.FieldOffset(Offset = "0x61")]
		[Token(Token = "0x400102B")]
		private bool thread_interrupt_requested;

		// Token: 0x0400102C RID: 4140
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400102C")]
		internal int stack_size;

		// Token: 0x0400102D RID: 4141
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400102D")]
		internal byte apartment_state;

		// Token: 0x0400102E RID: 4142
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400102E")]
		internal int critical_region_level;

		// Token: 0x0400102F RID: 4143
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400102F")]
		internal int managed_id;

		// Token: 0x04001030 RID: 4144
		[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4001030")]
		private int small_id;

		// Token: 0x04001031 RID: 4145
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4001031")]
		private IntPtr manage_callback;

		// Token: 0x04001032 RID: 4146
		[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4001032")]
		private IntPtr unused4;

		// Token: 0x04001033 RID: 4147
		[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4001033")]
		private IntPtr flags;

		// Token: 0x04001034 RID: 4148
		[Cpp2IlInjected.FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4001034")]
		private IntPtr thread_pinning_ref;

		// Token: 0x04001035 RID: 4149
		[Cpp2IlInjected.FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4001035")]
		private IntPtr abort_protected_block_count;

		// Token: 0x04001036 RID: 4150
		[Cpp2IlInjected.FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4001036")]
		private int priority;

		// Token: 0x04001037 RID: 4151
		[Cpp2IlInjected.FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4001037")]
		private IntPtr owned_mutex;

		// Token: 0x04001038 RID: 4152
		[Cpp2IlInjected.FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4001038")]
		private IntPtr suspended_event;

		// Token: 0x04001039 RID: 4153
		[Cpp2IlInjected.FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4001039")]
		private int self_suspended;

		// Token: 0x0400103A RID: 4154
		[Cpp2IlInjected.FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400103A")]
		private IntPtr unused1;

		// Token: 0x0400103B RID: 4155
		[Cpp2IlInjected.FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400103B")]
		private IntPtr unused2;

		// Token: 0x0400103C RID: 4156
		[Cpp2IlInjected.FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400103C")]
		private IntPtr last;
	}
}
