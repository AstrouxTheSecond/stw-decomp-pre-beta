using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	public class RemoteStatistics : NetworkBehaviour
	{
		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x10310E0", Offset = "0x10304E0", VA = "0x110310E0")]
		private void LoadPassword()
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x10314E0", Offset = "0x10308E0", VA = "0x110314E0")]
		private void OnValidate()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x1031380", Offset = "0x1030780", VA = "0x11031380", Slot = "8")]
		public override void OnStartServer()
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x10312F0", Offset = "0x10306F0", VA = "0x110312F0", Slot = "12")]
		public override void OnStartLocalPlayer()
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x1031720", Offset = "0x1030B20", VA = "0x11031720")]
		[TargetRpc]
		private void TargetRpcSync(Stats v)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x1030340", Offset = "0x102F740", VA = "0x11030340")]
		[Command]
		public void CmdAuthenticate(string v)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x1031800", Offset = "0x1030C00", VA = "0x11031800")]
		private void UpdateServer()
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x10317D0", Offset = "0x1030BD0", VA = "0x110317D0")]
		private void UpdateClient()
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x1031B30", Offset = "0x1030F30", VA = "0x11031B30")]
		private void Update()
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x1031220", Offset = "0x1030620", VA = "0x11031220")]
		private void OnGUI()
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x10306F0", Offset = "0x102FAF0", VA = "0x110306F0")]
		private void GUILayout_TextAndValue(string text, string value)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x10303C0", Offset = "0x102F7C0", VA = "0x110303C0")]
		private void GUILayout_ProgressBar(double ratio, int width)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x10304C0", Offset = "0x102F8C0", VA = "0x110304C0")]
		private void GUILayout_TextAndProgressBar(string text, double ratio, int progressbarWidth, string caption, int captionWidth, Color captionColor)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1030770", Offset = "0x102FB70", VA = "0x11030770")]
		private void GUI_Authenticate()
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x1030B30", Offset = "0x102FF30", VA = "0x11030B30")]
		private void GUI_General(int connections, double uptime, int configuredTickRate, int actualTickRate)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x1030CF0", Offset = "0x10300F0", VA = "0x11030CF0")]
		private void GUI_Traffic(long serverSentBytesPerSecond, long serverReceivedBytesPerSecond)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x1030930", Offset = "0x102FD30", VA = "0x11030930")]
		private void GUI_Cpu(float serverTickInterval, double fullUpdateAvg, double serverEarlyAvg, double serverLateAvg, double transportEarlyAvg, double transportLateAvg)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void GUI_Notice()
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x10314F0", Offset = "0x10308F0", VA = "0x110314F0")]
		private void OnWindow(int windowID)
		{
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x1031D90", Offset = "0x1031190", VA = "0x11031D90")]
		public RemoteStatistics()
		{
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void MirrorProcessed()
		{
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x1031C60", Offset = "0x1031060", VA = "0x11031C60")]
		protected void UserCode_TargetRpcSync__Stats(Stats v)
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x1030FC0", Offset = "0x10303C0", VA = "0x11030FC0")]
		protected static void InvokeUserCode_TargetRpcSync__Stats(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x1031B80", Offset = "0x1030F80", VA = "0x11031B80")]
		protected void UserCode_CmdAuthenticate__String(string v)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x1030DE0", Offset = "0x10301E0", VA = "0x11030DE0")]
		protected static void InvokeUserCode_CmdAuthenticate__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x1031CB0", Offset = "0x10310B0", VA = "0x11031CB0")]
		static RemoteStatistics()
		{
		}

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000089")]
		protected NetworkStatistics NetworkStatistics;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400008A")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x514B0", Offset = "0x508B0")]
		public float sendInterval;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400008B")]
		private double lastSendTime;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400008C")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51530", Offset = "0x50930")]
		public bool showGui;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400008D")]
		public KeyCode hotKey;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400008E")]
		private Rect windowRect;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400008F")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x51650", Offset = "0x50A50")]
		public string passwordFile;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000090")]
		protected bool serverAuthenticated;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x75")]
		[Token(Token = "0x4000091")]
		protected bool clientAuthenticated;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000092")]
		protected string serverPassword;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000093")]
		protected string clientPassword;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000094")]
		private Stats stats;
	}
}
