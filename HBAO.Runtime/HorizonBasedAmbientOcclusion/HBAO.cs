using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace HorizonBasedAmbientOcclusion
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[ExecuteInEditMode]
	[ImageEffectAllowedInSceneView]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2950", Offset = "0x1D50")]
	[RequireComponent(typeof(Camera))]
	public class HBAO : MonoBehaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000001")]
		public HBAO.Presets presets
		{
			[Token(Token = "0x6000001")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return default(HBAO.Presets);
			}
			[Token(Token = "0x6000002")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002068 File Offset: 0x00000268
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000002")]
		public HBAO.GeneralSettings generalSettings
		{
			[Token(Token = "0x6000003")]
			[Address(RVA = "0x1017160", Offset = "0x1016560", VA = "0x11017160")]
			get
			{
				return default(HBAO.GeneralSettings);
			}
			[Token(Token = "0x6000004")]
			[Address(RVA = "0x1017800", Offset = "0x1016C00", VA = "0x11017800")]
			set
			{
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002080 File Offset: 0x00000280
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000003")]
		public HBAO.AOSettings aoSettings
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1016E00", Offset = "0x1016200", VA = "0x11016E00")]
			get
			{
				return default(HBAO.AOSettings);
			}
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1017790", Offset = "0x1016B90", VA = "0x11017790")]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002098 File Offset: 0x00000298
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000004")]
		public HBAO.TemporalFilterSettings temporalFilterSettings
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x440500", Offset = "0x43F900", VA = "0x10440500")]
			get
			{
				return default(HBAO.TemporalFilterSettings);
			}
			[Token(Token = "0x6000008")]
			[Address(RVA = "0x440580", Offset = "0x43F980", VA = "0x10440580")]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000005")]
		public HBAO.BlurSettings blurSettings
		{
			[Token(Token = "0x6000009")]
			[Address(RVA = "0x1016E30", Offset = "0x1016230", VA = "0x11016E30")]
			get
			{
				return default(HBAO.BlurSettings);
			}
			[Token(Token = "0x600000A")]
			[Address(RVA = "0xFA0760", Offset = "0xF9FB60", VA = "0x10FA0760")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020C8 File Offset: 0x000002C8
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000006")]
		public HBAO.ColorBleedingSettings colorBleedingSettings
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x1016EA0", Offset = "0x10162A0", VA = "0x11016EA0")]
			get
			{
				return default(HBAO.ColorBleedingSettings);
			}
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x10177E0", Offset = "0x1016BE0", VA = "0x110177E0")]
			set
			{
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000020E0 File Offset: 0x000002E0
		[Token(Token = "0x600000D")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		public HBAO.Preset GetCurrentPreset()
		{
			return HBAO.Preset.FastestPerformance;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x1010460", Offset = "0x100F860", VA = "0x11010460")]
		public void ApplyPreset(HBAO.Preset preset)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000020F8 File Offset: 0x000002F8
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
		public HBAO.PipelineStage GetPipelineStage()
		{
			return HBAO.PipelineStage.BeforeImageEffectsOpaque;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
		public void SetPipelineStage(HBAO.PipelineStage pipelineStage)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002110 File Offset: 0x00000310
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		public HBAO.Quality GetQuality()
		{
			return HBAO.Quality.Lowest;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
		public void SetQuality(HBAO.Quality quality)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002128 File Offset: 0x00000328
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
		public HBAO.Deinterleaving GetDeinterleaving()
		{
			return HBAO.Deinterleaving.Disabled;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
		public void SetDeinterleaving(HBAO.Deinterleaving deinterleaving)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002140 File Offset: 0x00000340
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
		public HBAO.Resolution GetResolution()
		{
			return HBAO.Resolution.Full;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
		public void SetResolution(HBAO.Resolution resolution)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002158 File Offset: 0x00000358
		[Token(Token = "0x6000017")]
		[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
		public HBAO.NoiseType GetNoiseType()
		{
			return HBAO.NoiseType.Dither;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000018")]
		[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
		public void SetNoiseType(HBAO.NoiseType noiseType)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002170 File Offset: 0x00000370
		[Token(Token = "0x6000019")]
		[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
		public HBAO.DebugMode GetDebugMode()
		{
			return HBAO.DebugMode.Disabled;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
		public void SetDebugMode(HBAO.DebugMode debugMode)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002188 File Offset: 0x00000388
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x1A2600", Offset = "0x1A1A00", VA = "0x101A2600")]
		public float GetAoRadius()
		{
			return 0f;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1014640", Offset = "0x1013A40", VA = "0x11014640")]
		public void SetAoRadius(float radius)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000021A0 File Offset: 0x000003A0
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1A25F0", Offset = "0x1A19F0", VA = "0x101A25F0")]
		public float GetAoMaxRadiusPixels()
		{
			return 0f;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1014510", Offset = "0x1013910", VA = "0x11014510")]
		public void SetAoMaxRadiusPixels(float maxRadiusPixels)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000021B8 File Offset: 0x000003B8
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1A2630", Offset = "0x1A1A30", VA = "0x101A2630")]
		public float GetAoBias()
		{
			return 0f;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x10143E0", Offset = "0x10137E0", VA = "0x110143E0")]
		public void SetAoBias(float bias)
		{
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000021D0 File Offset: 0x000003D0
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1013880", Offset = "0x1012C80", VA = "0x11013880")]
		public float GetAoOffscreenSamplesContribution()
		{
			return 0f;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x10145E0", Offset = "0x10139E0", VA = "0x110145E0")]
		public void SetAoOffscreenSamplesContribution(float contribution)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000021E8 File Offset: 0x000003E8
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x1013870", Offset = "0x1012C70", VA = "0x11013870")]
		public float GetAoMaxDistance()
		{
			return 0f;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000024")]
		[Address(RVA = "0x10144F0", Offset = "0x10138F0", VA = "0x110144F0")]
		public void SetAoMaxDistance(float maxDistance)
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002200 File Offset: 0x00000400
		[Token(Token = "0x6000025")]
		[Address(RVA = "0x1A2620", Offset = "0x1A1A20", VA = "0x101A2620")]
		public float GetAoDistanceFalloff()
		{
			return 0f;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000026")]
		[Address(RVA = "0x1014460", Offset = "0x1013860", VA = "0x11014460")]
		public void SetAoDistanceFalloff(float distanceFalloff)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002218 File Offset: 0x00000418
		[Token(Token = "0x6000027")]
		[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
		public HBAO.PerPixelNormals GetAoPerPixelNormals()
		{
			return HBAO.PerPixelNormals.GBuffer;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x1DD4D0", Offset = "0x1DC8D0", VA = "0x101DD4D0")]
		public void SetAoPerPixelNormals(HBAO.PerPixelNormals perPixelNormals)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002230 File Offset: 0x00000430
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x1013850", Offset = "0x1012C50", VA = "0x11013850")]
		public Color GetAoColor()
		{
			return default(Color);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1014450", Offset = "0x1013850", VA = "0x11014450")]
		public void SetAoColor(Color color)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002248 File Offset: 0x00000448
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x1A25E0", Offset = "0x1A19E0", VA = "0x101A25E0")]
		public float GetAoIntensity()
		{
			return 0f;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x1014480", Offset = "0x1013880", VA = "0x11014480")]
		public void SetAoIntensity(float intensity)
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002260 File Offset: 0x00000460
		[Token(Token = "0x600002D")]
		[Address(RVA = "0x37B3A0", Offset = "0x37A7A0", VA = "0x1037B3A0")]
		public bool UseMultiBounce()
		{
			return default(bool);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x10135F0", Offset = "0x10129F0", VA = "0x110135F0")]
		public void EnableMultiBounce(bool enabled = true)
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002278 File Offset: 0x00000478
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x8E9A10", Offset = "0x8E8E10", VA = "0x108E9A10")]
		public float GetAoMultiBounceInfluence()
		{
			return 0f;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1014580", Offset = "0x1013980", VA = "0x11014580")]
		public void SetAoMultiBounceInfluence(float multiBounceInfluence)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002290 File Offset: 0x00000490
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x2DD180", Offset = "0x2DC580", VA = "0x102DD180")]
		public bool IsTemporalFilterEnabled()
		{
			return default(bool);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x1013600", Offset = "0x1012A00", VA = "0x11013600")]
		public void EnableTemporalFilter(bool enabled = true)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000022A8 File Offset: 0x000004A8
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
		public HBAO.VarianceClipping GetTemporalFilterVarianceClipping()
		{
			return HBAO.VarianceClipping.Disabled;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x4A5ED0", Offset = "0x4A52D0", VA = "0x104A5ED0")]
		public void SetTemporalFilterVarianceClipping(HBAO.VarianceClipping varianceClipping)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000022C0 File Offset: 0x000004C0
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1EC120", Offset = "0x1EB520", VA = "0x101EC120")]
		public HBAO.BlurType GetBlurType()
		{
			return HBAO.BlurType.None;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x441C10", Offset = "0x441010", VA = "0x10441C10")]
		public void SetBlurType(HBAO.BlurType blurType)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000022D8 File Offset: 0x000004D8
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x2FA750", Offset = "0x2F9B50", VA = "0x102FA750")]
		public float GetBlurSharpness()
		{
			return 0f;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x10146B0", Offset = "0x1013AB0", VA = "0x110146B0")]
		public void SetBlurSharpness(float sharpness)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000022F0 File Offset: 0x000004F0
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1013CF0", Offset = "0x10130F0", VA = "0x11013CF0")]
		public bool IsColorBleedingEnabled()
		{
			return default(bool);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x10135E0", Offset = "0x10129E0", VA = "0x110135E0")]
		public void EnableColorBleeding(bool enabled = true)
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002308 File Offset: 0x00000508
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x2FA720", Offset = "0x2F9B20", VA = "0x102FA720")]
		public float GetColorBleedingSaturation()
		{
			return 0f;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x10148D0", Offset = "0x1013CD0", VA = "0x110148D0")]
		public void SetColorBleedingSaturation(float saturation)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002320 File Offset: 0x00000520
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x1A2900", Offset = "0x1A1D00", VA = "0x101A2900")]
		public float GetColorBleedingAlbedoMultiplier()
		{
			return 0f;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1014720", Offset = "0x1013B20", VA = "0x11014720")]
		public void SetColorBleedingAlbedoMultiplier(float albedoMultiplier)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002338 File Offset: 0x00000538
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x2FD5A0", Offset = "0x2FC9A0", VA = "0x102FD5A0")]
		public float GetColorBleedingBrightnessMask()
		{
			return 0f;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x1014870", Offset = "0x1013C70", VA = "0x11014870")]
		public void SetColorBleedingBrightnessMask(float brightnessMask)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002350 File Offset: 0x00000550
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x1013890", Offset = "0x1012C90", VA = "0x11013890")]
		public Vector2 GetColorBleedingBrightnessMaskRange()
		{
			return default(Vector2);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x1014790", Offset = "0x1013B90", VA = "0x11014790")]
		public void SetColorBleedingBrightnessMaskRange(Vector2 brightnessMaskRange)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000007")]
		private Material material
		{
			[Token(Token = "0x6000043")]
			[Address(RVA = "0x1A2910", Offset = "0x1A1D10", VA = "0x101A2910")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000044")]
			[Address(RVA = "0x38F970", Offset = "0x38ED70", VA = "0x1038F970")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000008")]
		private Camera hbaoCamera
		{
			[Token(Token = "0x6000045")]
			[Address(RVA = "0x210A80", Offset = "0x20FE80", VA = "0x10210A80")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000046")]
			[Address(RVA = "0x1AB150", Offset = "0x1AA550", VA = "0x101AB150")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000009")]
		private CommandBuffer cmdBuffer
		{
			[Token(Token = "0x6000047")]
			[Address(RVA = "0x220190", Offset = "0x21F590", VA = "0x10220190")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000048")]
			[Address(RVA = "0x442170", Offset = "0x441570", VA = "0x10442170")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000236C File Offset: 0x0000056C
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000A")]
		private int width
		{
			[Token(Token = "0x6000049")]
			[Address(RVA = "0x21A340", Offset = "0x219740", VA = "0x1021A340")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004A")]
			[Address(RVA = "0x8EDB90", Offset = "0x8ECF90", VA = "0x108EDB90")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002384 File Offset: 0x00000584
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000B")]
		private int height
		{
			[Token(Token = "0x600004B")]
			[Address(RVA = "0x2C1DC0", Offset = "0x2C11C0", VA = "0x102C1DC0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600004C")]
			[Address(RVA = "0x2C1F70", Offset = "0x2C1370", VA = "0x102C1F70")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000239C File Offset: 0x0000059C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000C")]
		private bool stereoActive
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x210AB0", Offset = "0x20FEB0", VA = "0x10210AB0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x1017880", Offset = "0x1016C80", VA = "0x11017880")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000023B4 File Offset: 0x000005B4
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000D")]
		private int xrActiveEye
		{
			[Token(Token = "0x600004F")]
			[Address(RVA = "0x1A2330", Offset = "0x1A1730", VA = "0x101A2330")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000050")]
			[Address(RVA = "0x10178C0", Offset = "0x1016CC0", VA = "0x110178C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000E")]
		private HBAO.StereoRenderingMode stereoRenderingMode
		{
			[Token(Token = "0x6000051")]
			[Address(RVA = "0x1017760", Offset = "0x1016B60", VA = "0x11017760")]
			[CompilerGenerated]
			get
			{
				return HBAO.StereoRenderingMode.MultiPass;
			}
			[Token(Token = "0x6000052")]
			[Address(RVA = "0x10178A0", Offset = "0x1016CA0", VA = "0x110178A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700000F")]
		private int screenWidth
		{
			[Token(Token = "0x6000053")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000054")]
			[Address(RVA = "0x2C1E40", Offset = "0x2C1240", VA = "0x102C1E40")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000023FC File Offset: 0x000005FC
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000010")]
		private int screenHeight
		{
			[Token(Token = "0x6000055")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000056")]
			[Address(RVA = "0x2C1DD0", Offset = "0x2C11D0", VA = "0x102C1DD0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000011")]
		private int aoWidth
		{
			[Token(Token = "0x6000057")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000058")]
			[Address(RVA = "0x2C1DF0", Offset = "0x2C11F0", VA = "0x102C1DF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000242C File Offset: 0x0000062C
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000012")]
		private int aoHeight
		{
			[Token(Token = "0x6000059")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600005A")]
			[Address(RVA = "0x2C1E20", Offset = "0x2C1220", VA = "0x102C1E20")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000013")]
		private int reinterleavedAoWidth
		{
			[Token(Token = "0x600005B")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600005C")]
			[Address(RVA = "0x290AC0", Offset = "0x28FEC0", VA = "0x10290AC0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000245C File Offset: 0x0000065C
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000014")]
		private int reinterleavedAoHeight
		{
			[Token(Token = "0x600005D")]
			[Address(RVA = "0x2A3160", Offset = "0x2A2560", VA = "0x102A3160")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600005E")]
			[Address(RVA = "0x8EB760", Offset = "0x8EAB60", VA = "0x108EB760")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002474 File Offset: 0x00000674
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000015")]
		private int deinterleavedAoWidth
		{
			[Token(Token = "0x600005F")]
			[Address(RVA = "0x2A32A0", Offset = "0x2A26A0", VA = "0x102A32A0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000060")]
			[Address(RVA = "0x2C1EF0", Offset = "0x2C12F0", VA = "0x102C1EF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000016")]
		private int deinterleavedAoHeight
		{
			[Token(Token = "0x6000061")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000062")]
			[Address(RVA = "0x4975B0", Offset = "0x4969B0", VA = "0x104975B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000024A4 File Offset: 0x000006A4
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000017")]
		private int frameCount
		{
			[Token(Token = "0x6000063")]
			[Address(RVA = "0x2A32B0", Offset = "0x2A26B0", VA = "0x102A32B0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000064")]
			[Address(RVA = "0x2BA8B0", Offset = "0x2B9CB0", VA = "0x102BA8B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000024BC File Offset: 0x000006BC
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000018")]
		private bool motionVectorsSupported
		{
			[Token(Token = "0x6000065")]
			[Address(RVA = "0x210AC0", Offset = "0x20FEC0", VA = "0x10210AC0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000066")]
			[Address(RVA = "0x1017840", Offset = "0x1016C40", VA = "0x11017840")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x17000019")]
		private RenderTexture aoHistoryBuffer
		{
			[Token(Token = "0x6000067")]
			[Address(RVA = "0x210A90", Offset = "0x20FE90", VA = "0x10210A90")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000068")]
			[Address(RVA = "0x1017770", Offset = "0x1016B70", VA = "0x11017770")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700001A")]
		private RenderTexture colorBleedingHistoryBuffer
		{
			[Token(Token = "0x6000069")]
			[Address(RVA = "0x3425B0", Offset = "0x3419B0", VA = "0x103425B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600006A")]
			[Address(RVA = "0x10177C0", Offset = "0x1016BC0", VA = "0x110177C0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002366 File Offset: 0x00000566
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700001B")]
		private Texture2D noiseTex
		{
			[Token(Token = "0x600006B")]
			[Address(RVA = "0x2DE5B0", Offset = "0x2DD9B0", VA = "0x102DE5B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600006C")]
			[Address(RVA = "0x1017860", Offset = "0x1016C60", VA = "0x11017860")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002366 File Offset: 0x00000566
		[Token(Token = "0x1700001C")]
		private Mesh fullscreenTriangle
		{
			[Token(Token = "0x600006D")]
			[Address(RVA = "0x1016F00", Offset = "0x1016300", VA = "0x11016F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000024D4 File Offset: 0x000006D4
		[Token(Token = "0x1700001D")]
		private CameraEvent cameraEvent
		{
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x1016E40", Offset = "0x1016240", VA = "0x11016E40")]
			get
			{
				return CameraEvent.BeforeDepthTexture;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000024EC File Offset: 0x000006EC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x1700001E")]
		private bool isCommandBufferDirty
		{
			[Token(Token = "0x600006F")]
			[Address(RVA = "0x1017180", Offset = "0x1016580", VA = "0x11017180")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000070")]
			[Address(RVA = "0x1017820", Offset = "0x1016C20", VA = "0x11017820")]
			set
			{
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002504 File Offset: 0x00000704
		[Token(Token = "0x1700001F")]
		private bool isHistoryBufferDirty
		{
			[Token(Token = "0x6000071")]
			[Address(RVA = "0x1017510", Offset = "0x1016910", VA = "0x11017510")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000251C File Offset: 0x0000071C
		[Token(Token = "0x17000020")]
		private static RenderTextureFormat defaultHDRRenderTextureFormat
		{
			[Token(Token = "0x6000072")]
			[Address(RVA = "0x390240", Offset = "0x38F640", VA = "0x10390240")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002534 File Offset: 0x00000734
		[Token(Token = "0x17000021")]
		private RenderTextureFormat sourceFormat
		{
			[Token(Token = "0x6000073")]
			[Address(RVA = "0x10176F0", Offset = "0x1016AF0", VA = "0x110176F0")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000254C File Offset: 0x0000074C
		[Token(Token = "0x17000022")]
		private static RenderTextureFormat colorFormat
		{
			[Token(Token = "0x6000074")]
			[Address(RVA = "0x1016EC0", Offset = "0x10162C0", VA = "0x11016EC0")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002564 File Offset: 0x00000764
		[Token(Token = "0x17000023")]
		private static RenderTextureFormat depthFormat
		{
			[Token(Token = "0x6000075")]
			[Address(RVA = "0x1016EE0", Offset = "0x10162E0", VA = "0x11016EE0")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000257C File Offset: 0x0000077C
		[Token(Token = "0x17000024")]
		private static RenderTextureFormat normalsFormat
		{
			[Token(Token = "0x6000076")]
			[Address(RVA = "0x10176A0", Offset = "0x1016AA0", VA = "0x110176A0")]
			get
			{
				return RenderTextureFormat.ARGB32;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002594 File Offset: 0x00000794
		[Token(Token = "0x17000025")]
		private static bool isLinearColorSpace
		{
			[Token(Token = "0x6000077")]
			[Address(RVA = "0xCEF8F0", Offset = "0xCEECF0", VA = "0x10CEF8F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000025AC File Offset: 0x000007AC
		[Token(Token = "0x17000026")]
		private bool renderingInSceneView
		{
			[Token(Token = "0x6000078")]
			[Address(RVA = "0x10176C0", Offset = "0x1016AC0", VA = "0x110176C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x1013E80", Offset = "0x1013280", VA = "0x11013E80")]
		private void OnEnable()
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007A")]
		[Address(RVA = "0x1013D00", Offset = "0x1013100", VA = "0x11013D00")]
		private void OnDisable()
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007B")]
		[Address(RVA = "0x1014130", Offset = "0x1013530", VA = "0x11014130")]
		private void OnPreRender()
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007C")]
		[Address(RVA = "0x1014120", Offset = "0x1013520", VA = "0x11014120")]
		private void OnPostRender()
		{
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007D")]
		[Address(RVA = "0x1014250", Offset = "0x1013650", VA = "0x11014250")]
		private void OnValidate()
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x1013BD0", Offset = "0x1012FD0", VA = "0x11013BD0")]
		private void Initialize()
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600007F")]
		[Address(RVA = "0x1013610", Offset = "0x1012A10", VA = "0x11013610")]
		private void FetchRenderParameters()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000080")]
		[Address(RVA = "0x1010160", Offset = "0x100F560", VA = "0x11010160")]
		private void AllocateHistoryBuffers()
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000081")]
		[Address(RVA = "0x10142F0", Offset = "0x10136F0", VA = "0x110142F0")]
		private void ReleaseHistoryBuffers()
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000082")]
		[Address(RVA = "0x1011460", Offset = "0x1010860", VA = "0x11011460")]
		private void ClearCommandBuffer(CommandBuffer cmd)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000083")]
		[Address(RVA = "0x1010D40", Offset = "0x1010140", VA = "0x11010D40")]
		private void BuildCommandBuffer(CommandBuffer cmd, CameraEvent cameraEvent)
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000084")]
		[Address(RVA = "0x100FE70", Offset = "0x100F270", VA = "0x1100FE70")]
		private void AO(CommandBuffer cmd)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x1012870", Offset = "0x1011C70", VA = "0x11012870")]
		private void DeinterleavedAO(CommandBuffer cmd)
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x10109F0", Offset = "0x100FDF0", VA = "0x110109F0")]
		private void Blur(CommandBuffer cmd)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000087")]
		[Address(RVA = "0x1014950", Offset = "0x1013D50", VA = "0x11014950")]
		private void TemporalFilter(CommandBuffer cmd)
		{
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000088")]
		[Address(RVA = "0x1012230", Offset = "0x1011630", VA = "0x11012230")]
		private void Composite(CommandBuffer cmd, CameraEvent cameraEvent)
		{
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000089")]
		[Address(RVA = "0x1011BA0", Offset = "0x1010FA0", VA = "0x11011BA0")]
		private void CompositeBeforeReflections(CommandBuffer cmd)
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008A")]
		[Address(RVA = "0x1011530", Offset = "0x1010930", VA = "0x11011530")]
		private void CompositeAfterLighting(CommandBuffer cmd)
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008B")]
		[Address(RVA = "0x1011760", Offset = "0x1010B60", VA = "0x11011760")]
		private void CompositeBeforeImageEffectsOpaque(CommandBuffer cmd)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008C")]
		[Address(RVA = "0x1011F20", Offset = "0x1011320", VA = "0x11011F20")]
		private void CompositeDebug(CommandBuffer cmd, int finalPassId = 9)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008D")]
		[Address(RVA = "0x1015200", Offset = "0x1014600", VA = "0x11015200")]
		private void UpdateMaterialProperties()
		{
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x10163A0", Offset = "0x10157A0", VA = "0x110163A0")]
		private void UpdateShaderKeywords()
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x10110E0", Offset = "0x10104E0", VA = "0x110110E0")]
		private void CheckParameters()
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000025C4 File Offset: 0x000007C4
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x10138C0", Offset = "0x1012CC0", VA = "0x110138C0")]
		private RenderTextureDescriptor GetDefaultDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			return default(RenderTextureDescriptor);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002366 File Offset: 0x00000566
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x1013A60", Offset = "0x1012E60", VA = "0x11013A60")]
		private RenderTexture GetScreenSpaceRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
			return null;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x1013B40", Offset = "0x1012F40", VA = "0x11013B40")]
		private void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x10143C0", Offset = "0x10137C0", VA = "0x110143C0")]
		private void ReleaseTemporaryRT(CommandBuffer cmd, int nameID)
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x10108C0", Offset = "0x100FCC0", VA = "0x110108C0")]
		private void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass = 0)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1010770", Offset = "0x100FB70", VA = "0x11010770")]
		private void BlitFullscreenTriangle(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier[] destinations, Material material, int pass = 0)
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x1010620", Offset = "0x100FA20", VA = "0x11010620")]
		private void BlitFullscreenTriangleWithClear(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, Color clearColor, int pass = 0)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x1010340", Offset = "0x100F740", VA = "0x11010340")]
		private static void ApplyFlip(CommandBuffer cmd, bool flip = true)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000025DC File Offset: 0x000007DC
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x100FFB0", Offset = "0x100F3B0", VA = "0x1100FFB0")]
		private static Vector2 AdjustBrightnessMaskToGammaSpace(Vector2 v)
		{
			return default(Vector2);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000025F4 File Offset: 0x000007F4
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x1015190", Offset = "0x1014590", VA = "0x11015190")]
		private static float ToGammaSpace(float v)
		{
			return 0f;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000260C File Offset: 0x0000080C
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x1015060", Offset = "0x1014460", VA = "0x11015060")]
		private static Vector2 ToGammaSpace(Vector2 v)
		{
			return default(Vector2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x10124E0", Offset = "0x10118E0", VA = "0x110124E0")]
		private void CreateNoiseTexture()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x1016CC0", Offset = "0x10160C0", VA = "0x11016CC0")]
		public HBAO()
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002066 File Offset: 0x00000266
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x1016C30", Offset = "0x1016030", VA = "0x11016C30")]
		static HBAO()
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000001")]
		public Shader hbaoShader;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000002")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.Presets m_Presets;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000003")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.GeneralSettings m_GeneralSettings;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000004")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.AOSettings m_AOSettings;

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000005")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.TemporalFilterSettings m_TemporalFilterSettings;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000006")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.BlurSettings m_BlurSettings;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000007")]
		[SerializeField]
		[HBAO.SettingsGroup]
		private HBAO.ColorBleedingSettings m_ColorBleedingSettings;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		private static readonly Vector2[] s_jitter;

		// Token: 0x04000009 RID: 9
		[Token(Token = "0x4000009")]
		private static readonly float[] s_temporalRotations;

		// Token: 0x0400000A RID: 10
		[Token(Token = "0x400000A")]
		private static readonly float[] s_temporalOffsets;

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x400000B")]
		[CompilerGenerated]
		private Material <material>k__BackingField;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400000C")]
		[CompilerGenerated]
		private Camera <hbaoCamera>k__BackingField;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x400000D")]
		[CompilerGenerated]
		private CommandBuffer <cmdBuffer>k__BackingField;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400000E")]
		[CompilerGenerated]
		private int <width>k__BackingField;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400000F")]
		[CompilerGenerated]
		private int <height>k__BackingField;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000010")]
		[CompilerGenerated]
		private bool <stereoActive>k__BackingField;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000011")]
		[CompilerGenerated]
		private int <xrActiveEye>k__BackingField;

		// Token: 0x04000012 RID: 18
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000012")]
		[CompilerGenerated]
		private HBAO.StereoRenderingMode <stereoRenderingMode>k__BackingField;

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000013")]
		[CompilerGenerated]
		private int <screenWidth>k__BackingField;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000014")]
		[CompilerGenerated]
		private int <screenHeight>k__BackingField;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000015")]
		[CompilerGenerated]
		private int <aoWidth>k__BackingField;

		// Token: 0x04000016 RID: 22
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000016")]
		[CompilerGenerated]
		private int <aoHeight>k__BackingField;

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000017")]
		[CompilerGenerated]
		private int <reinterleavedAoWidth>k__BackingField;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000018")]
		[CompilerGenerated]
		private int <reinterleavedAoHeight>k__BackingField;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000019")]
		[CompilerGenerated]
		private int <deinterleavedAoWidth>k__BackingField;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400001A")]
		[CompilerGenerated]
		private int <deinterleavedAoHeight>k__BackingField;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400001B")]
		[CompilerGenerated]
		private int <frameCount>k__BackingField;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400001C")]
		[CompilerGenerated]
		private bool <motionVectorsSupported>k__BackingField;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400001D")]
		[CompilerGenerated]
		private RenderTexture <aoHistoryBuffer>k__BackingField;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400001E")]
		[CompilerGenerated]
		private RenderTexture <colorBleedingHistoryBuffer>k__BackingField;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400001F")]
		[CompilerGenerated]
		private Texture2D <noiseTex>k__BackingField;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000020")]
		private RenderTextureDescriptor m_sourceDescriptor;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x4000021")]
		private string[] m_ShaderKeywords;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000022")]
		private Vector4[] m_UVToViewPerEye;

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x4000023")]
		private float[] m_RadiusPerEye;

		// Token: 0x04000024 RID: 36
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x4000024")]
		private bool m_IsCommandBufferDirty;

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x4000025")]
		private Mesh m_FullscreenTriangle;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000026")]
		private HBAO.PipelineStage? m_PreviousPipelineStage;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000027")]
		private HBAO.Resolution? m_PreviousResolution;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000028")]
		private HBAO.Deinterleaving? m_PreviousDeinterleaving;

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x4000029")]
		private HBAO.DebugMode? m_PreviousDebugMode;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x400002A")]
		private HBAO.NoiseType? m_PreviousNoiseType;

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x400002B")]
		private HBAO.BlurType? m_PreviousBlurAmount;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x400002C")]
		private int m_PreviousWidth;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x400002D")]
		private int m_PreviousHeight;

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x400002E")]
		private bool m_PreviousAllowHDR;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002F")]
		private bool m_PreviousUseMultibounce;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000030")]
		private bool m_PreviousColorBleedingEnabled;

		// Token: 0x04000031 RID: 49
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000031")]
		private bool m_PreviousTemporalFilterEnabled;

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000032")]
		private RenderingPath m_PreviousRenderingPath;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x4000033")]
		private HBAO.StereoRenderingMode m_PrevStereoRenderingMode;

		// Token: 0x02000003 RID: 3
		[Token(Token = "0x2000004")]
		public enum Preset
		{
			// Token: 0x04000035 RID: 53
			[Token(Token = "0x4000038")]
			FastestPerformance,
			// Token: 0x04000036 RID: 54
			[Token(Token = "0x4000039")]
			FastPerformance,
			// Token: 0x04000037 RID: 55
			[Token(Token = "0x400003A")]
			Normal,
			// Token: 0x04000038 RID: 56
			[Token(Token = "0x400003B")]
			HighQuality,
			// Token: 0x04000039 RID: 57
			[Token(Token = "0x400003C")]
			HighestQuality,
			// Token: 0x0400003A RID: 58
			[Token(Token = "0x400003D")]
			Custom
		}

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000005")]
		public enum PipelineStage
		{
			// Token: 0x0400003C RID: 60
			[Token(Token = "0x400003F")]
			BeforeImageEffectsOpaque,
			// Token: 0x0400003D RID: 61
			[Token(Token = "0x4000040")]
			AfterLighting,
			// Token: 0x0400003E RID: 62
			[Token(Token = "0x4000041")]
			BeforeReflections
		}

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000006")]
		public enum Quality
		{
			// Token: 0x04000040 RID: 64
			[Token(Token = "0x4000043")]
			Lowest,
			// Token: 0x04000041 RID: 65
			[Token(Token = "0x4000044")]
			Low,
			// Token: 0x04000042 RID: 66
			[Token(Token = "0x4000045")]
			Medium,
			// Token: 0x04000043 RID: 67
			[Token(Token = "0x4000046")]
			High,
			// Token: 0x04000044 RID: 68
			[Token(Token = "0x4000047")]
			Highest
		}

		// Token: 0x02000006 RID: 6
		[Token(Token = "0x2000007")]
		public enum Resolution
		{
			// Token: 0x04000046 RID: 70
			[Token(Token = "0x4000049")]
			Full,
			// Token: 0x04000047 RID: 71
			[Token(Token = "0x400004A")]
			Half
		}

		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000008")]
		public enum NoiseType
		{
			// Token: 0x04000049 RID: 73
			[Token(Token = "0x400004C")]
			Dither,
			// Token: 0x0400004A RID: 74
			[Token(Token = "0x400004D")]
			InterleavedGradientNoise,
			// Token: 0x0400004B RID: 75
			[Token(Token = "0x400004E")]
			SpatialDistribution
		}

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000009")]
		public enum Deinterleaving
		{
			// Token: 0x0400004D RID: 77
			[Token(Token = "0x4000050")]
			Disabled,
			// Token: 0x0400004E RID: 78
			[Token(Token = "0x4000051")]
			x4
		}

		// Token: 0x02000009 RID: 9
		[Token(Token = "0x200000A")]
		public enum DebugMode
		{
			// Token: 0x04000050 RID: 80
			[Token(Token = "0x4000053")]
			Disabled,
			// Token: 0x04000051 RID: 81
			[Token(Token = "0x4000054")]
			AOOnly,
			// Token: 0x04000052 RID: 82
			[Token(Token = "0x4000055")]
			ColorBleedingOnly,
			// Token: 0x04000053 RID: 83
			[Token(Token = "0x4000056")]
			SplitWithoutAOAndWithAO,
			// Token: 0x04000054 RID: 84
			[Token(Token = "0x4000057")]
			SplitWithAOAndAOOnly,
			// Token: 0x04000055 RID: 85
			[Token(Token = "0x4000058")]
			SplitWithoutAOAndAOOnly,
			// Token: 0x04000056 RID: 86
			[Token(Token = "0x4000059")]
			ViewNormals
		}

		// Token: 0x0200000A RID: 10
		[Token(Token = "0x200000B")]
		public enum BlurType
		{
			// Token: 0x04000058 RID: 88
			[Token(Token = "0x400005B")]
			None,
			// Token: 0x04000059 RID: 89
			[Token(Token = "0x400005C")]
			Narrow,
			// Token: 0x0400005A RID: 90
			[Token(Token = "0x400005D")]
			Medium,
			// Token: 0x0400005B RID: 91
			[Token(Token = "0x400005E")]
			Wide,
			// Token: 0x0400005C RID: 92
			[Token(Token = "0x400005F")]
			ExtraWide
		}

		// Token: 0x0200000B RID: 11
		[Token(Token = "0x200000C")]
		public enum PerPixelNormals
		{
			// Token: 0x0400005E RID: 94
			[Token(Token = "0x4000061")]
			GBuffer,
			// Token: 0x0400005F RID: 95
			[Token(Token = "0x4000062")]
			Camera,
			// Token: 0x04000060 RID: 96
			[Token(Token = "0x4000063")]
			Reconstruct
		}

		// Token: 0x0200000C RID: 12
		[Token(Token = "0x200000D")]
		public enum VarianceClipping
		{
			// Token: 0x04000062 RID: 98
			[Token(Token = "0x4000065")]
			Disabled,
			// Token: 0x04000063 RID: 99
			[Token(Token = "0x4000066")]
			_4Tap,
			// Token: 0x04000064 RID: 100
			[Token(Token = "0x4000067")]
			_8Tap
		}

		// Token: 0x0200000D RID: 13
		[Token(Token = "0x200000E")]
		[Serializable]
		public struct Presets
		{
			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600009E RID: 158 RVA: 0x00002624 File Offset: 0x00000824
			[Token(Token = "0x17000027")]
			[SerializeField]
			public static HBAO.Presets defaults
			{
				[Token(Token = "0x600009E")]
				[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0")]
				get
				{
					return default(HBAO.Presets);
				}
			}

			// Token: 0x04000065 RID: 101
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000068")]
			public HBAO.Preset preset;
		}

		// Token: 0x0200000E RID: 14
		[Token(Token = "0x200000F")]
		[Serializable]
		public struct GeneralSettings
		{
			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600009F RID: 159 RVA: 0x0000263C File Offset: 0x0000083C
			[Token(Token = "0x17000028")]
			[SerializeField]
			public static HBAO.GeneralSettings defaults
			{
				[Token(Token = "0x600009F")]
				[Address(RVA = "0x100FE30", Offset = "0x100F230", VA = "0x1100FE30")]
				get
				{
					return default(HBAO.GeneralSettings);
				}
			}

			// Token: 0x04000066 RID: 102
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000069")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x6BD0", Offset = "0x5FD0")]
			public HBAO.PipelineStage pipelineStage;

			// Token: 0x04000067 RID: 103
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400006A")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x6DA0", Offset = "0x61A0")]
			public HBAO.Quality quality;

			// Token: 0x04000068 RID: 104
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400006B")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x6ED0", Offset = "0x62D0")]
			public HBAO.Deinterleaving deinterleaving;

			// Token: 0x04000069 RID: 105
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400006C")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x6F20", Offset = "0x6320")]
			public HBAO.Resolution resolution;

			// Token: 0x0400006A RID: 106
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400006D")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x6FE0", Offset = "0x63E0")]
			public HBAO.NoiseType noiseType;

			// Token: 0x0400006B RID: 107
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400006E")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x70F0", Offset = "0x64F0")]
			public HBAO.DebugMode debugMode;
		}

		// Token: 0x0200000F RID: 15
		[Token(Token = "0x2000010")]
		[Serializable]
		public struct AOSettings
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002654 File Offset: 0x00000854
			[Token(Token = "0x17000029")]
			[SerializeField]
			public static HBAO.AOSettings defaults
			{
				[Token(Token = "0x60000A0")]
				[Address(RVA = "0x100FD20", Offset = "0x100F120", VA = "0x1100FD20")]
				get
				{
					return default(HBAO.AOSettings);
				}
			}

			// Token: 0x0400006C RID: 108
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400006F")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7250", Offset = "0x6650")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7250", Offset = "0x6650")]
			public float radius;

			// Token: 0x0400006D RID: 109
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000070")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7360", Offset = "0x6760")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7360", Offset = "0x6760")]
			public float maxRadiusPixels;

			// Token: 0x0400006E RID: 110
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000071")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7470", Offset = "0x6870")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7470", Offset = "0x6870")]
			public float bias;

			// Token: 0x0400006F RID: 111
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000072")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7580", Offset = "0x6980")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7580", Offset = "0x6980")]
			public float intensity;

			// Token: 0x04000070 RID: 112
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000073")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7600", Offset = "0x6A00")]
			public bool useMultiBounce;

			// Token: 0x04000071 RID: 113
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000074")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7700", Offset = "0x6B00")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7700", Offset = "0x6B00")]
			public float multiBounceInfluence;

			// Token: 0x04000072 RID: 114
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000075")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7900", Offset = "0x6D00")]
			[Attribute(Name = "RangeAttribute", RVA = "0x7900", Offset = "0x6D00")]
			public float offscreenSamplesContribution;

			// Token: 0x04000073 RID: 115
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000076")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x79D0", Offset = "0x6DD0")]
			public float maxDistance;

			// Token: 0x04000074 RID: 116
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000077")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x7B10", Offset = "0x6F10")]
			public float distanceFalloff;

			// Token: 0x04000075 RID: 117
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000078")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x8DC0", Offset = "0x81C0")]
			public HBAO.PerPixelNormals perPixelNormals;

			// Token: 0x04000076 RID: 118
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000079")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x8F00", Offset = "0x8300")]
			public Color baseColor;
		}

		// Token: 0x02000010 RID: 16
		[Token(Token = "0x2000011")]
		[Serializable]
		public struct TemporalFilterSettings
		{
			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000266C File Offset: 0x0000086C
			[Token(Token = "0x1700002A")]
			[SerializeField]
			public static HBAO.TemporalFilterSettings defaults
			{
				[Token(Token = "0x60000A1")]
				[Address(RVA = "0x10182D0", Offset = "0x10176D0", VA = "0x110182D0")]
				get
				{
					return default(HBAO.TemporalFilterSettings);
				}
			}

			// Token: 0x04000077 RID: 119
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007A")]
			[Space]
			public bool enabled;

			// Token: 0x04000078 RID: 120
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400007B")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x9060", Offset = "0x8460")]
			public HBAO.VarianceClipping varianceClipping;
		}

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000012")]
		[Serializable]
		public struct BlurSettings
		{
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002684 File Offset: 0x00000884
			[Token(Token = "0x1700002B")]
			[SerializeField]
			public static HBAO.BlurSettings defaults
			{
				[Token(Token = "0x60000A2")]
				[Address(RVA = "0x100FDA0", Offset = "0x100F1A0", VA = "0x1100FDA0")]
				get
				{
					return default(HBAO.BlurSettings);
				}
			}

			// Token: 0x04000079 RID: 121
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007C")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x90F0", Offset = "0x84F0")]
			public HBAO.BlurType type;

			// Token: 0x0400007A RID: 122
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400007D")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x91D0", Offset = "0x85D0")]
			[Attribute(Name = "RangeAttribute", RVA = "0x91D0", Offset = "0x85D0")]
			public float sharpness;
		}

		// Token: 0x02000012 RID: 18
		[Token(Token = "0x2000013")]
		[Serializable]
		public struct ColorBleedingSettings
		{
			// Token: 0x1700002C RID: 44
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x0000269C File Offset: 0x0000089C
			[Token(Token = "0x1700002C")]
			[SerializeField]
			public static HBAO.ColorBleedingSettings defaults
			{
				[Token(Token = "0x60000A3")]
				[Address(RVA = "0x100FDC0", Offset = "0x100F1C0", VA = "0x1100FDC0")]
				get
				{
					return default(HBAO.ColorBleedingSettings);
				}
			}

			// Token: 0x0400007B RID: 123
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400007E")]
			[Space]
			public bool enabled;

			// Token: 0x0400007C RID: 124
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400007F")]
			[Space]
			[Attribute(Name = "TooltipAttribute", RVA = "0x93D0", Offset = "0x87D0")]
			[Attribute(Name = "RangeAttribute", RVA = "0x93D0", Offset = "0x87D0")]
			public float saturation;

			// Token: 0x0400007D RID: 125
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000080")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x94D0", Offset = "0x88D0")]
			[Attribute(Name = "RangeAttribute", RVA = "0x94D0", Offset = "0x88D0")]
			public float albedoMultiplier;

			// Token: 0x0400007E RID: 126
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000081")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x9610", Offset = "0x8A10")]
			[Attribute(Name = "RangeAttribute", RVA = "0x9610", Offset = "0x8A10")]
			public float brightnessMask;

			// Token: 0x0400007F RID: 127
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000082")]
			[Attribute(Name = "TooltipAttribute", RVA = "0x9710", Offset = "0x8B10")]
			[Attribute(Name = "MinMaxSliderAttribute", RVA = "0x9710", Offset = "0x8B10")]
			public Vector2 brightnessMaskRange;
		}

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000014")]
		public class SettingsGroup : Attribute
		{
			// Token: 0x060000A4 RID: 164 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public SettingsGroup()
			{
			}
		}

		// Token: 0x02000014 RID: 20
		[Token(Token = "0x2000015")]
		public class MinMaxSliderAttribute : PropertyAttribute
		{
			// Token: 0x060000A5 RID: 165 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A5")]
			[Address(RVA = "0x1017930", Offset = "0x1016D30", VA = "0x11017930")]
			public MinMaxSliderAttribute(float min, float max)
			{
			}

			// Token: 0x04000080 RID: 128
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000083")]
			public readonly float max;

			// Token: 0x04000081 RID: 129
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000084")]
			public readonly float min;
		}

		// Token: 0x02000015 RID: 21
		[Token(Token = "0x2000016")]
		private static class Pass
		{
			// Token: 0x04000082 RID: 130
			[Token(Token = "0x4000085")]
			public const int AO = 0;

			// Token: 0x04000083 RID: 131
			[Token(Token = "0x4000086")]
			public const int AO_Deinterleaved = 1;

			// Token: 0x04000084 RID: 132
			[Token(Token = "0x4000087")]
			public const int Deinterleave_Depth = 2;

			// Token: 0x04000085 RID: 133
			[Token(Token = "0x4000088")]
			public const int Deinterleave_Normals = 3;

			// Token: 0x04000086 RID: 134
			[Token(Token = "0x4000089")]
			public const int Atlas_AO_Deinterleaved = 4;

			// Token: 0x04000087 RID: 135
			[Token(Token = "0x400008A")]
			public const int Reinterleave_AO = 5;

			// Token: 0x04000088 RID: 136
			[Token(Token = "0x400008B")]
			public const int Blur = 6;

			// Token: 0x04000089 RID: 137
			[Token(Token = "0x400008C")]
			public const int Temporal_Filter = 7;

			// Token: 0x0400008A RID: 138
			[Token(Token = "0x400008D")]
			public const int Copy = 8;

			// Token: 0x0400008B RID: 139
			[Token(Token = "0x400008E")]
			public const int Composite = 9;

			// Token: 0x0400008C RID: 140
			[Token(Token = "0x400008F")]
			public const int Composite_AfterLighting = 10;

			// Token: 0x0400008D RID: 141
			[Token(Token = "0x4000090")]
			public const int Composite_BeforeReflections = 11;

			// Token: 0x0400008E RID: 142
			[Token(Token = "0x4000091")]
			public const int Composite_BlendAO = 12;

			// Token: 0x0400008F RID: 143
			[Token(Token = "0x4000092")]
			public const int Composite_BlendCB = 13;

			// Token: 0x04000090 RID: 144
			[Token(Token = "0x4000093")]
			public const int Debug_ViewNormals = 14;
		}

		// Token: 0x02000016 RID: 22
		[Token(Token = "0x2000017")]
		private static class ShaderProperties
		{
			// Token: 0x060000A6 RID: 166 RVA: 0x00002066 File Offset: 0x00000266
			[Token(Token = "0x60000A6")]
			[Address(RVA = "0x1017D10", Offset = "0x1017110", VA = "0x11017D10")]
			static ShaderProperties()
			{
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000A7")]
			[Address(RVA = "0x1017BC0", Offset = "0x1016FC0", VA = "0x11017BC0")]
			public static string GetOrthographicOrDeferredKeyword(bool orthographic, HBAO.GeneralSettings settings)
			{
				return null;
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000A8")]
			[Address(RVA = "0x1017C50", Offset = "0x1017050", VA = "0x11017C50")]
			public static string GetQualityKeyword(HBAO.GeneralSettings settings)
			{
				return null;
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000A9")]
			[Address(RVA = "0x1017B40", Offset = "0x1016F40", VA = "0x11017B40")]
			public static string GetNoiseKeyword(HBAO.GeneralSettings settings)
			{
				return null;
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AA")]
			[Address(RVA = "0x1017A80", Offset = "0x1016E80", VA = "0x11017A80")]
			public static string GetDeinterleavingKeyword(HBAO.GeneralSettings settings)
			{
				return null;
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AB")]
			[Address(RVA = "0x1017A00", Offset = "0x1016E00", VA = "0x11017A00")]
			public static string GetDebugKeyword(HBAO.GeneralSettings settings)
			{
				return null;
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AC")]
			[Address(RVA = "0x1017B00", Offset = "0x1016F00", VA = "0x11017B00")]
			public static string GetMultibounceKeyword(HBAO.AOSettings settings)
			{
				return null;
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AD")]
			[Address(RVA = "0x1017B80", Offset = "0x1016F80", VA = "0x11017B80")]
			public static string GetOffscreenSamplesContributionKeyword(HBAO.AOSettings settings)
			{
				return null;
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AE")]
			[Address(RVA = "0x1017C00", Offset = "0x1017000", VA = "0x11017C00")]
			public static string GetPerPixelNormalsKeyword(HBAO.AOSettings settings)
			{
				return null;
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000AF")]
			[Address(RVA = "0x1017960", Offset = "0x1016D60", VA = "0x11017960")]
			public static string GetBlurRadiusKeyword(HBAO.BlurSettings settings)
			{
				return null;
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000B0")]
			[Address(RVA = "0x1017CC0", Offset = "0x10170C0", VA = "0x11017CC0")]
			public static string GetVarianceClippingKeyword(HBAO.TemporalFilterSettings settings)
			{
				return null;
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000B1")]
			[Address(RVA = "0x10179C0", Offset = "0x1016DC0", VA = "0x110179C0")]
			public static string GetColorBleedingKeyword(HBAO.ColorBleedingSettings settings)
			{
				return null;
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00002366 File Offset: 0x00000566
			[Token(Token = "0x60000B2")]
			[Address(RVA = "0x1017AC0", Offset = "0x1016EC0", VA = "0x11017AC0")]
			public static string GetLightingLogEncodedKeyword(bool hdr)
			{
				return null;
			}

			// Token: 0x04000091 RID: 145
			[Token(Token = "0x4000094")]
			public static int mainTex;

			// Token: 0x04000092 RID: 146
			[Token(Token = "0x4000095")]
			public static int hbaoTex;

			// Token: 0x04000093 RID: 147
			[Token(Token = "0x4000096")]
			public static int tempTex;

			// Token: 0x04000094 RID: 148
			[Token(Token = "0x4000097")]
			public static int tempTex2;

			// Token: 0x04000095 RID: 149
			[Token(Token = "0x4000098")]
			public static int noiseTex;

			// Token: 0x04000096 RID: 150
			[Token(Token = "0x4000099")]
			public static int depthTex;

			// Token: 0x04000097 RID: 151
			[Token(Token = "0x400009A")]
			public static int normalsTex;

			// Token: 0x04000098 RID: 152
			[Token(Token = "0x400009B")]
			public static int[] depthSliceTex;

			// Token: 0x04000099 RID: 153
			[Token(Token = "0x400009C")]
			public static int[] normalsSliceTex;

			// Token: 0x0400009A RID: 154
			[Token(Token = "0x400009D")]
			public static int[] aoSliceTex;

			// Token: 0x0400009B RID: 155
			[Token(Token = "0x400009E")]
			public static int[] deinterleaveOffset;

			// Token: 0x0400009C RID: 156
			[Token(Token = "0x400009F")]
			public static int atlasOffset;

			// Token: 0x0400009D RID: 157
			[Token(Token = "0x40000A0")]
			public static int jitter;

			// Token: 0x0400009E RID: 158
			[Token(Token = "0x40000A1")]
			public static int uvTransform;

			// Token: 0x0400009F RID: 159
			[Token(Token = "0x40000A2")]
			public static int inputTexelSize;

			// Token: 0x040000A0 RID: 160
			[Token(Token = "0x40000A3")]
			public static int aoTexelSize;

			// Token: 0x040000A1 RID: 161
			[Token(Token = "0x40000A4")]
			public static int deinterleavedAOTexelSize;

			// Token: 0x040000A2 RID: 162
			[Token(Token = "0x40000A5")]
			public static int reinterleavedAOTexelSize;

			// Token: 0x040000A3 RID: 163
			[Token(Token = "0x40000A6")]
			public static int uvToView;

			// Token: 0x040000A4 RID: 164
			[Token(Token = "0x40000A7")]
			public static int targetScale;

			// Token: 0x040000A5 RID: 165
			[Token(Token = "0x40000A8")]
			public static int radius;

			// Token: 0x040000A6 RID: 166
			[Token(Token = "0x40000A9")]
			public static int maxRadiusPixels;

			// Token: 0x040000A7 RID: 167
			[Token(Token = "0x40000AA")]
			public static int negInvRadius2;

			// Token: 0x040000A8 RID: 168
			[Token(Token = "0x40000AB")]
			public static int angleBias;

			// Token: 0x040000A9 RID: 169
			[Token(Token = "0x40000AC")]
			public static int aoMultiplier;

			// Token: 0x040000AA RID: 170
			[Token(Token = "0x40000AD")]
			public static int intensity;

			// Token: 0x040000AB RID: 171
			[Token(Token = "0x40000AE")]
			public static int multiBounceInfluence;

			// Token: 0x040000AC RID: 172
			[Token(Token = "0x40000AF")]
			public static int offscreenSamplesContrib;

			// Token: 0x040000AD RID: 173
			[Token(Token = "0x40000B0")]
			public static int maxDistance;

			// Token: 0x040000AE RID: 174
			[Token(Token = "0x40000B1")]
			public static int distanceFalloff;

			// Token: 0x040000AF RID: 175
			[Token(Token = "0x40000B2")]
			public static int baseColor;

			// Token: 0x040000B0 RID: 176
			[Token(Token = "0x40000B3")]
			public static int colorBleedSaturation;

			// Token: 0x040000B1 RID: 177
			[Token(Token = "0x40000B4")]
			public static int albedoMultiplier;

			// Token: 0x040000B2 RID: 178
			[Token(Token = "0x40000B5")]
			public static int colorBleedBrightnessMask;

			// Token: 0x040000B3 RID: 179
			[Token(Token = "0x40000B6")]
			public static int colorBleedBrightnessMaskRange;

			// Token: 0x040000B4 RID: 180
			[Token(Token = "0x40000B7")]
			public static int blurDeltaUV;

			// Token: 0x040000B5 RID: 181
			[Token(Token = "0x40000B8")]
			public static int blurSharpness;

			// Token: 0x040000B6 RID: 182
			[Token(Token = "0x40000B9")]
			public static int temporalParams;
		}

		// Token: 0x02000017 RID: 23
		[Token(Token = "0x2000018")]
		public enum StereoRenderingMode
		{
			// Token: 0x040000B8 RID: 184
			[Token(Token = "0x40000BB")]
			MultiPass,
			// Token: 0x040000B9 RID: 185
			[Token(Token = "0x40000BC")]
			SinglePassInstanced
		}

		// Token: 0x02000018 RID: 24
		[Token(Token = "0x2000019")]
		private static class MersenneTwister
		{
			// Token: 0x060000B3 RID: 179 RVA: 0x00002066 File Offset: 0x00000266
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60000B3")]
			[Address(RVA = "0x10178E0", Offset = "0x1016CE0", VA = "0x110178E0")]
			static MersenneTwister()
			{
			}

			// Token: 0x040000BA RID: 186
			[Token(Token = "0x40000BD")]
			public static float[] Numbers;
		}
	}
}
