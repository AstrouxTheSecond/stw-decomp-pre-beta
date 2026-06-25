using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Represents a handle that has been registered when calling <see cref="M:System.Threading.ThreadPool.RegisterWaitForSingleObject(System.Threading.WaitHandle,System.Threading.WaitOrTimerCallback,System.Object,System.UInt32,System.Boolean)" />. This class cannot be inherited.</summary>
	// Token: 0x0200033F RID: 831
	[Token(Token = "0x200033F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class RegisteredWaitHandle : MarshalByRefObject
	{
		// Token: 0x06001CE5 RID: 7397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE5")]
		[Address(RVA = "0x88A0B0", Offset = "0x8894B0", VA = "0x1088A0B0")]
		internal RegisteredWaitHandle(WaitHandle waitObject, WaitOrTimerCallback callback, object state, TimeSpan timeout, bool executeOnlyOnce)
		{
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE6")]
		[Address(RVA = "0x889BE0", Offset = "0x888FE0", VA = "0x10889BE0")]
		internal void Wait(object state)
		{
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001CE7")]
		[Address(RVA = "0x889A30", Offset = "0x888E30", VA = "0x10889A30")]
		private void DoCallBack(object timedOut)
		{
		}

		// Token: 0x0400100D RID: 4109
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400100D")]
		private WaitHandle _waitObject;

		// Token: 0x0400100E RID: 4110
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400100E")]
		private WaitOrTimerCallback _callback;

		// Token: 0x0400100F RID: 4111
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400100F")]
		private object _state;

		// Token: 0x04001010 RID: 4112
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001010")]
		private WaitHandle _finalEvent;

		// Token: 0x04001011 RID: 4113
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001011")]
		private ManualResetEvent _cancelEvent;

		// Token: 0x04001012 RID: 4114
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001012")]
		private TimeSpan _timeout;

		// Token: 0x04001013 RID: 4115
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001013")]
		private int _callsInProcess;

		// Token: 0x04001014 RID: 4116
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001014")]
		private bool _executeOnlyOnce;

		// Token: 0x04001015 RID: 4117
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4001015")]
		private bool _unregistered;
	}
}
