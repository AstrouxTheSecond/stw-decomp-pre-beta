using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using Cpp2IlInjected;

namespace System.Threading.Tasks
{
	// Token: 0x02000370 RID: 880
	[Token(Token = "0x2000370")]
	internal class TaskExceptionHolder
	{
		// Token: 0x06001E0D RID: 7693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E0D")]
		[Address(RVA = "0x88DAB0", Offset = "0x88CEB0", VA = "0x1088DAB0")]
		internal TaskExceptionHolder(Task task)
		{
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x00013380 File Offset: 0x00011580
		[Token(Token = "0x6001E0E")]
		[Address(RVA = "0x88DA60", Offset = "0x88CE60", VA = "0x1088DA60")]
		private static bool ShouldFailFastOnUnobservedException()
		{
			return default(bool);
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E0F")]
		[Address(RVA = "0x88D240", Offset = "0x88C640", VA = "0x1088D240")]
		private static void EnsureADUnloadCallbackRegistered()
		{
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E10")]
		[Address(RVA = "0x88D080", Offset = "0x88C480", VA = "0x1088D080")]
		private static void AppDomainUnloadCallback(object sender, EventArgs e)
		{
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E11")]
		[Address(RVA = "0x88D340", Offset = "0x88C740", VA = "0x1088D340", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00013398 File Offset: 0x00011598
		[Token(Token = "0x17000413")]
		internal bool ContainsFaultList
		{
			[Token(Token = "0x6001E12")]
			[Address(RVA = "0x88DC10", Offset = "0x88D010", VA = "0x1088DC10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E13")]
		[Address(RVA = "0x88CF90", Offset = "0x88C390", VA = "0x1088CF90")]
		internal void Add(object exceptionObject, bool representsCancellation)
		{
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E14")]
		[Address(RVA = "0x88D990", Offset = "0x88CD90", VA = "0x1088D990")]
		private void SetCancellationException(object exceptionObject)
		{
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E15")]
		[Address(RVA = "0x88CC10", Offset = "0x88C010", VA = "0x1088CC10")]
		private void AddFaultException(object exceptionObject)
		{
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E16")]
		[Address(RVA = "0x88D920", Offset = "0x88CD20", VA = "0x1088D920")]
		private void MarkAsUnhandled()
		{
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E17")]
		[Address(RVA = "0x88D8B0", Offset = "0x88CCB0", VA = "0x1088D8B0")]
		internal void MarkAsHandled(bool calledFromFinalizer)
		{
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E18")]
		[Address(RVA = "0x88D0D0", Offset = "0x88C4D0", VA = "0x1088D0D0")]
		internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException)
		{
			return null;
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E19")]
		[Address(RVA = "0x88D800", Offset = "0x88CC00", VA = "0x1088D800")]
		internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			return null;
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E1A")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			return null;
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001E1B")]
		[Address(RVA = "0x88DA70", Offset = "0x88CE70", VA = "0x1088DA70")]
		static TaskExceptionHolder()
		{
		}

		// Token: 0x040010F1 RID: 4337
		[Token(Token = "0x40010F1")]
		private static readonly bool s_failFastOnUnobservedException;

		// Token: 0x040010F2 RID: 4338
		[Token(Token = "0x40010F2")]
		private static bool s_domainUnloadStarted;

		// Token: 0x040010F3 RID: 4339
		[Token(Token = "0x40010F3")]
		private static EventHandler s_adUnloadEventHandler;

		// Token: 0x040010F4 RID: 4340
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40010F4")]
		private readonly Task m_task;

		// Token: 0x040010F5 RID: 4341
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40010F5")]
		private List<ExceptionDispatchInfo> m_faultExceptions;

		// Token: 0x040010F6 RID: 4342
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010F6")]
		private ExceptionDispatchInfo m_cancellationException;

		// Token: 0x040010F7 RID: 4343
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40010F7")]
		private bool m_isHandled;
	}
}
