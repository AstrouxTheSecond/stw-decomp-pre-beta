using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x4CAB0", Offset = "0x4BEB0")]
	[RequireComponent(typeof(NetworkIdentity))]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x4CAB0", Offset = "0x4BEB0")]
	public class NetworkAnimator : NetworkBehaviour
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002130 File Offset: 0x00000330
		[Token(Token = "0x17000004")]
		private bool SendMessagesAllowed
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x2F5B30", Offset = "0x2F4F30", VA = "0x102F5B30")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x2F2520", Offset = "0x2F1920", VA = "0x102F2520")]
		private void Awake()
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x2F3070", Offset = "0x2F2470", VA = "0x102F3070")]
		private void FixedUpdate()
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x2F2B50", Offset = "0x2F1F50", VA = "0x102F2B50")]
		private void CheckSpeed()
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x2F4310", Offset = "0x2F3710", VA = "0x102F4310")]
		private void OnAnimatorSpeedChanged(float _, float value)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002148 File Offset: 0x00000348
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x2F2660", Offset = "0x2F1A60", VA = "0x102F2660")]
		private bool CheckAnimStateChanged(out int stateHash, out float normalizedTime, int layerId)
		{
			return default(bool);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x2F2920", Offset = "0x2F1D20", VA = "0x102F2920")]
		private void CheckSendRate()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x2F4BD0", Offset = "0x2F3FD0", VA = "0x102F4BD0")]
		private void SendAnimationMessage(int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x2F4CE0", Offset = "0x2F40E0", VA = "0x102F4CE0")]
		private void SendAnimationParametersMessage(byte[] parameters)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x2F33F0", Offset = "0x2F27F0", VA = "0x102F33F0")]
		private void HandleAnimMsg(int stateHash, float normalizedTime, int layerId, float weight, NetworkReader reader)
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x2F3480", Offset = "0x2F2880", VA = "0x102F3480")]
		private void HandleAnimParamsMsg(NetworkReader reader)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x2F34F0", Offset = "0x2F28F0", VA = "0x102F34F0")]
		private void HandleAnimTriggerMsg(int hash)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x2F34B0", Offset = "0x2F28B0", VA = "0x102F34B0")]
		private void HandleAnimResetTriggerMsg(int hash)
		{
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002160 File Offset: 0x00000360
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x2F4080", Offset = "0x2F3480", VA = "0x102F4080")]
		private ulong NextDirtyBits()
		{
			return 0UL;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002178 File Offset: 0x00000378
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x2F56C0", Offset = "0x2F4AC0", VA = "0x102F56C0")]
		private bool WriteParameters(NetworkWriter writer, bool forceAll = false)
		{
			return default(bool);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x2F45F0", Offset = "0x2F39F0", VA = "0x102F45F0")]
		private void ReadParameters(NetworkReader reader)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x2F4450", Offset = "0x2F3850", VA = "0x102F4450", Slot = "4")]
		public override void OnSerialize(NetworkWriter writer, bool initialState)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x2F4370", Offset = "0x2F3770", VA = "0x102F4370", Slot = "5")]
		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x2F4FC0", Offset = "0x2F43C0", VA = "0x102F4FC0")]
		public void SetTrigger(string triggerName)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x2F4DF0", Offset = "0x2F41F0", VA = "0x102F4DF0")]
		public void SetTrigger(int hash)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000053")]
		[Address(RVA = "0x2F47A0", Offset = "0x2F3BA0", VA = "0x102F47A0")]
		public void ResetTrigger(string triggerName)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x2F47C0", Offset = "0x2F3BC0", VA = "0x102F47C0")]
		public void ResetTrigger(int hash)
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000055")]
		[Address(RVA = "0x2F2DA0", Offset = "0x2F21A0", VA = "0x102F2DA0")]
		[Command]
		private void CmdOnAnimationServerMessage(int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0x2F2CA0", Offset = "0x2F20A0", VA = "0x102F2CA0")]
		[Command]
		private void CmdOnAnimationParametersServerMessage(byte[] parameters)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x2F2E60", Offset = "0x2F2260", VA = "0x102F2E60")]
		[Command]
		private void CmdOnAnimationTriggerServerMessage(int hash)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x2F2D20", Offset = "0x2F2120", VA = "0x102F2D20")]
		[Command]
		private void CmdOnAnimationResetTriggerServerMessage(int hash)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x2F2EE0", Offset = "0x2F22E0", VA = "0x102F2EE0")]
		[Command]
		private void CmdSetAnimatorSpeed(float newSpeed)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x2F4990", Offset = "0x2F3D90", VA = "0x102F4990")]
		[ClientRpc]
		private void RpcOnAnimationClientMessage(int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x2F4A50", Offset = "0x2F3E50", VA = "0x102F4A50")]
		[ClientRpc]
		private void RpcOnAnimationParametersClientMessage(byte[] parameters)
		{
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x2F4B50", Offset = "0x2F3F50", VA = "0x102F4B50")]
		[ClientRpc]
		private void RpcOnAnimationTriggerClientMessage(int hash)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x2F4AD0", Offset = "0x2F3ED0", VA = "0x102F4AD0")]
		[ClientRpc]
		private void RpcOnAnimationResetTriggerClientMessage(int hash)
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x2F5B20", Offset = "0x2F4F20", VA = "0x102F5B20")]
		public NetworkAnimator()
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002190 File Offset: 0x00000390
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x2F4FE0", Offset = "0x2F43E0", VA = "0x102F4FE0")]
		[CompilerGenerated]
		private bool <Awake>b__14_0(AnimatorControllerParameter par)
		{
			return default(bool);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000021A8 File Offset: 0x000003A8
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public float NetworkanimatorSpeed
		{
			[Token(Token = "0x6000061")]
			[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x2F5BD0", Offset = "0x2F4FD0", VA = "0x102F5BD0")]
			[param: In]
			set
			{
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x2F51B0", Offset = "0x2F45B0", VA = "0x102F51B0")]
		protected void UserCode_CmdOnAnimationServerMessage__Int32__Single__Int32__Single__Byte[](int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x2F37D0", Offset = "0x2F2BD0", VA = "0x102F37D0")]
		protected static void InvokeUserCode_CmdOnAnimationServerMessage__Int32__Single__Int32__Single__Byte[](NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x2F5020", Offset = "0x2F4420", VA = "0x102F5020")]
		protected void UserCode_CmdOnAnimationParametersServerMessage__Byte[](byte[] parameters)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x2F3530", Offset = "0x2F2930", VA = "0x102F3530")]
		protected static void InvokeUserCode_CmdOnAnimationParametersServerMessage__Byte[](NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x2F5300", Offset = "0x2F4700", VA = "0x102F5300")]
		protected void UserCode_CmdOnAnimationTriggerServerMessage__Int32(int hash)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x2F3940", Offset = "0x2F2D40", VA = "0x102F3940")]
		protected static void InvokeUserCode_CmdOnAnimationTriggerServerMessage__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x2F5140", Offset = "0x2F4540", VA = "0x102F5140")]
		protected void UserCode_CmdOnAnimationResetTriggerServerMessage__Int32(int hash)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x2F3650", Offset = "0x2F2A50", VA = "0x102F3650")]
		protected static void InvokeUserCode_CmdOnAnimationResetTriggerServerMessage__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x2F5370", Offset = "0x2F4770", VA = "0x102F5370")]
		protected void UserCode_CmdSetAnimatorSpeed__Single(float newSpeed)
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x2F3AC0", Offset = "0x2F2EC0", VA = "0x102F3AC0")]
		protected static void InvokeUserCode_CmdSetAnimatorSpeed__Single(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x2F53C0", Offset = "0x2F47C0", VA = "0x102F53C0")]
		protected void UserCode_RpcOnAnimationClientMessage__Int32__Single__Int32__Single__Byte[](int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x2F3C10", Offset = "0x2F3010", VA = "0x102F3C10")]
		protected static void InvokeUserCode_RpcOnAnimationClientMessage__Int32__Single__Int32__Single__Byte[](NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x2F54D0", Offset = "0x2F48D0", VA = "0x102F54D0")]
		protected void UserCode_RpcOnAnimationParametersClientMessage__Byte[](byte[] parameters)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x2F3D40", Offset = "0x2F3140", VA = "0x102F3D40")]
		protected static void InvokeUserCode_RpcOnAnimationParametersClientMessage__Byte[](NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x2F5650", Offset = "0x2F4A50", VA = "0x102F5650")]
		protected void UserCode_RpcOnAnimationTriggerClientMessage__Int32(int hash)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000072")]
		[Address(RVA = "0x2F3F50", Offset = "0x2F3350", VA = "0x102F3F50")]
		protected static void InvokeUserCode_RpcOnAnimationTriggerClientMessage__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000073")]
		[Address(RVA = "0x2F55E0", Offset = "0x2F49E0", VA = "0x102F55E0")]
		protected void UserCode_RpcOnAnimationResetTriggerClientMessage__Int32(int hash)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000074")]
		[Address(RVA = "0x2F3E20", Offset = "0x2F3220", VA = "0x102F3E20")]
		protected static void InvokeUserCode_RpcOnAnimationResetTriggerClientMessage__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000075")]
		[Address(RVA = "0x2F5880", Offset = "0x2F4C80", VA = "0x102F5880")]
		static NetworkAnimator()
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x2F4D90", Offset = "0x2F4190", VA = "0x102F4D90", Slot = "6")]
		public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x2F2F80", Offset = "0x2F2380", VA = "0x102F2F80", Slot = "7")]
		public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
		{
		}

		// Token: 0x04000024 RID: 36
		[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000024")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4CD00", Offset = "0x4C100")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4CD00", Offset = "0x4C100")]
		public bool clientAuthority;

		// Token: 0x04000025 RID: 37
		[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000025")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x4CDF0", Offset = "0x4C1F0")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x4CDF0", Offset = "0x4C1F0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x4CDF0", Offset = "0x4C1F0")]
		public Animator animator;

		// Token: 0x04000026 RID: 38
		[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000026")]
		[SyncVar]
		private float animatorSpeed;

		// Token: 0x04000027 RID: 39
		[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000027")]
		private float previousSpeed;

		// Token: 0x04000028 RID: 40
		[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000028")]
		private int[] lastIntParameters;

		// Token: 0x04000029 RID: 41
		[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000029")]
		private float[] lastFloatParameters;

		// Token: 0x0400002A RID: 42
		[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400002A")]
		private bool[] lastBoolParameters;

		// Token: 0x0400002B RID: 43
		[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400002B")]
		private AnimatorControllerParameter[] parameters;

		// Token: 0x0400002C RID: 44
		[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400002C")]
		private int[] animationHash;

		// Token: 0x0400002D RID: 45
		[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400002D")]
		private int[] transitionHash;

		// Token: 0x0400002E RID: 46
		[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400002E")]
		private float[] layerWeight;

		// Token: 0x0400002F RID: 47
		[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
		[Token(Token = "0x400002F")]
		private double nextSendTime;
	}
}
