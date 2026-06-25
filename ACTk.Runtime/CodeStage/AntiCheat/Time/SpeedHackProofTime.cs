using System;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Time
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x41840", Offset = "0x40C40")]
	public class SpeedHackProofTime : KeepAliveBehaviour<SpeedHackProofTime>
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000027")]
		[Address(RVA = "0xFD6560", Offset = "0xFD5960", VA = "0x10FD6560", Slot = "10")]
		protected override string GetComponentName()
		{
			return null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000028")]
		[Address(RVA = "0xFD6AF0", Offset = "0xFD5EF0", VA = "0x10FD6AF0")]
		private void Update()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000029")]
		[Address(RVA = "0xFD66E0", Offset = "0xFD5AE0", VA = "0x10FD66E0")]
		public static void Init()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600002A")]
		[Address(RVA = "0xFD6380", Offset = "0xFD5780", VA = "0x10FD6380")]
		public static void Dispose()
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002204 File Offset: 0x00000404
		[Token(Token = "0x17000001")]
		public static float time
		{
			[Token(Token = "0x600002B")]
			[Address(RVA = "0xFD6E60", Offset = "0xFD6260", VA = "0x10FD6E60")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000221C File Offset: 0x0000041C
		[Token(Token = "0x17000002")]
		public static float unscaledTime
		{
			[Token(Token = "0x600002C")]
			[Address(RVA = "0xFD6F20", Offset = "0xFD6320", VA = "0x10FD6F20")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002234 File Offset: 0x00000434
		[Token(Token = "0x17000003")]
		public static float deltaTime
		{
			[Token(Token = "0x600002D")]
			[Address(RVA = "0xFD6D40", Offset = "0xFD6140", VA = "0x10FD6D40")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x17000004")]
		public static float unscaledDeltaTime
		{
			[Token(Token = "0x600002E")]
			[Address(RVA = "0xFD6EC0", Offset = "0xFD62C0", VA = "0x10FD6EC0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002264 File Offset: 0x00000464
		[Token(Token = "0x17000005")]
		public static float realtimeSinceStartup
		{
			[Token(Token = "0x600002F")]
			[Address(RVA = "0xFD6DA0", Offset = "0xFD61A0", VA = "0x10FD6DA0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000227C File Offset: 0x0000047C
		[Token(Token = "0x17000006")]
		public static float timeSinceLevelLoad
		{
			[Token(Token = "0x6000030")]
			[Address(RVA = "0xFD6E00", Offset = "0xFD6200", VA = "0x10FD6E00")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x6000031")]
		[Address(RVA = "0xFD6590", Offset = "0xFD5990", VA = "0x10FD6590")]
		private bool InitInternal()
		{
			return default(bool);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000032")]
		[Address(RVA = "0xFD6A10", Offset = "0xFD5E10", VA = "0x10FD6A10")]
		private void UpdateTimeValuesFromUnityTime()
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000033")]
		[Address(RVA = "0xFD6920", Offset = "0xFD5D20", VA = "0x10FD6920")]
		private void UpdateReliableTimeValues()
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xFD68D0", Offset = "0xFD5CD0", VA = "0x10FD68D0")]
		private void OnSpeedHackDetected()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000035")]
		[Address(RVA = "0xFD6880", Offset = "0xFD5C80", VA = "0x10FD6880", Slot = "7")]
		protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000036")]
		[Address(RVA = "0xFD6D00", Offset = "0xFD6100", VA = "0x10FD6D00")]
		public SpeedHackProofTime()
		{
		}

		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		private static bool inited;

		// Token: 0x0400000B RID: 11
		[Token(Token = "0x400000B")]
		private static bool speedHackDetected;

		// Token: 0x0400000C RID: 12
		[Token(Token = "0x400000C")]
		private static float reliableTime;

		// Token: 0x0400000D RID: 13
		[Token(Token = "0x400000D")]
		private static float reliableDeltaTime;

		// Token: 0x0400000E RID: 14
		[Token(Token = "0x400000E")]
		private static float reliableUnscaledTime;

		// Token: 0x0400000F RID: 15
		[Token(Token = "0x400000F")]
		private static float reliableUnscaledDeltaTime;

		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		private static float reliableRealtimeSinceStartup;

		// Token: 0x04000011 RID: 17
		[Token(Token = "0x4000011")]
		private static float reliableTimeSinceLevelLoad;

		// Token: 0x04000012 RID: 18
		[Token(Token = "0x4000012")]
		private static bool warningShot;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000013")]
		private long currentReliableTicks;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		private long lastFrameReliableTicks;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000015")]
		private long reliableTicksDelta;
	}
}
