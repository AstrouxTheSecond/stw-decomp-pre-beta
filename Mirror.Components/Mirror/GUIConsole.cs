using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	public class GUIConsole : MonoBehaviour
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x2EEA70", Offset = "0x2EDE70", VA = "0x102EEA70")]
		private void Awake()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x2EEE20", Offset = "0x2EE220", VA = "0x102EEE20")]
		private void OnLog(string message, string stackTrace, LogType type)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x2EEEE0", Offset = "0x2EE2E0", VA = "0x102EEEE0")]
		private void Update()
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x2EEAC0", Offset = "0x2EDEC0", VA = "0x102EEAC0")]
		private void OnGUI()
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x2EEF10", Offset = "0x2EE310", VA = "0x102EEF10")]
		public GUIConsole()
		{
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000003")]
		public int height;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000004")]
		public int maxLogCount;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000005")]
		private Queue<LogEntry> log;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000006")]
		public KeyCode hotKey;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000007")]
		private bool visible;

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000008")]
		private Vector2 scroll;
	}
}
