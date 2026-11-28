#!/usr/bin/env python3
"""Generate AK Speed Racing Unity scene files + .meta files.

Writes valid Unity YAML for the two bootstrap scenes (MainMenu, Race),
a .meta file for every .cs script and every scene, and a GUID registry
(Tools/guid_registry.json). GUIDs are deterministic: md5 of the
asset-relative path, so re-running this script produces identical GUIDs
and never breaks scene references.

Scenes are intentionally thin bootstraps: Main Camera, Directional
Light, and manager GameObjects. All UI and the whole 3D world/cars are
built at runtime by code (UIManager / TrackGenerator / CarModelBuilder).
"""

import hashlib
import json
import os
import sys

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCRIPTS_DIR = os.path.join(PROJECT_ROOT, "Assets", "Scripts")
SCENES_DIR = os.path.join(PROJECT_ROOT, "Assets", "Scenes")
TOOLS_DIR = os.path.join(PROJECT_ROOT, "Tools")
REGISTRY_PATH = os.path.join(TOOLS_DIR, "guid_registry.json")


def guid_for(rel_path):
    """Deterministic 32-char hex GUID from an asset-relative path."""
    digest = hashlib.md5(rel_path.replace(os.sep, "/").encode("utf-8")).hexdigest()
    return digest


def write_meta(path, guid, importer="MonoImporter"):
    if importer == "MonoImporter":
        content = (
            "fileFormatVersion: 2\n"
            "guid: %s\n"
            "MonoImporter:\n"
            "  externalObjects: {}\n"
            "  serializedVersion: 2\n"
            "  userData: \n"
            "  assetBundleName: \n"
            "  assetBundleVariant: \n" % guid
        )
    else:  # DefaultImporter (scenes, json, etc.)
        content = (
            "fileFormatVersion: 2\n"
            "guid: %s\n"
            "DefaultImporter:\n"
            "  externalObjects: {}\n"
            "  userData: \n"
            "  assetBundleName: \n"
            "  assetBundleVariant: \n" % guid
        )
    with open(path, "w", encoding="utf-8") as f:
        f.write(content)


def script_guids():
    guids = {}
    for root, _dirs, files in os.walk(SCRIPTS_DIR):
        for name in sorted(files):
            if not name.endswith(".cs"):
                continue
            full = os.path.join(root, name)
            rel = os.path.relpath(full, PROJECT_ROOT)
            guids[rel] = guid_for(rel)
    return guids


# --- Scene YAML builders -------------------------------------------------

def settings_block():
    return """--- !u!29 &1
OcclusionCullingSettings:
  m_ObjectHideFlags: 0
  m_OcclusionBakeSettings:
    smallestOccluder: 5
    smallestHole: 0.25
    backfaceThreshold: 100
  m_SceneGUID: 00000000000000000000000000000000
  m_OcclusionCullingData: {fileID: 0}
--- !u!104 &2
RenderSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 9
  m_Fog: 1
  m_FogColor: {r: 0.75, g: 0.85, b: 0.95, a: 1}
  m_FogMode: 3
  m_FogDensity: 0.008
  m_LinearFogStart: 0
  m_LinearFogEnd: 300
  m_AmbientSkyColor: {r: 0.6, g: 0.65, b: 0.75, a: 1}
  m_AmbientEquatorColor: {r: 0.4, g: 0.42, b: 0.45, a: 1}
  m_AmbientGroundColor: {r: 0.2, g: 0.2, b: 0.2, a: 1}
  m_AmbientIntensity: 1
  m_AmbientMode: 0
  m_SubtractiveShadowColor: {r: 0.42, g: 0.48, b: 0.6, a: 1}
  m_SkyboxMaterial: {fileID: 0}
  m_HaloStrength: 0.5
  m_FlareStrength: 1
  m_FlareFadeSpeed: 3
  m_HaloTexture: {fileID: 0}
  m_SpotCookie: {fileID: 0}
  m_DefaultReflectionMode: 0
  m_DefaultReflectionResolution: 128
  m_ReflectionBounces: 1
  m_ReflectionIntensity: 1
  m_CustomReflection: {fileID: 0}
  m_Sun: {fileID: 0}
  m_IndirectSpecularColor: {r: 0, g: 0, b: 0, a: 1}
  m_UseRadianceAmbientProbe: 0
--- !u!157 &3
LightmapSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 11
  m_GIWorkflowMode: 1
  m_GISettings:
    serializedVersion: 2
    m_BounceScale: 1
    m_IndirectOutputScale: 1
    m_AlbedoBoost: 1
    m_EnvironmentLightingMode: 0
    m_EnableBakedLightmaps: 0
    m_EnableRealtimeLightmaps: 0
  m_LightmapEditorSettings:
    serializedVersion: 11
    m_Resolution: 2
    m_BakeResolution: 40
    m_TextureWidth: 1024
    m_TextureHeight: 1024
    m_AORadius: 1
    m_AOMax: 1
    m_BevelRadius: 0
    m_EdgeStitching: 1
    m_IsTransparent: 0
    m_AmbientOcclusion: 0
    m_AmbientOcclusionMax: 1
    m_CompAOExponent: 1
    m_CompAOExponentDirect: 0
    m_ExtractAmbientOcclusion: 0
    m_Padding: 2
    m_LightmapParameters: {fileID: 0}
    m_LightmapsBakeMode: 1
    m_TextureCompression: 1
    m_FinalGather: 0
    m_FinalGatherFiltering: 1
    m_FinalGatherRayCount: 256
    m_ReflectionCompression: 2
    m_MixedBakeMode: 2
    m_BakeBackend: 1
    m_PVRCulling: 1
    m_PVRDirectSampleCount: 32
    m_PVRSampleCount: 500
    m_PVRBounces: 2
    m_PVREnvironmentMIS: 1
    m_PVREnvironmentSampleCount: 256
    m_PVREnvironmentReferencePointCount: 2048
    m_PVRFilteringMode: 1
    m_PVRDenoiserTypeDirect: 1
    m_PVRDenoiserTypeIndirect: 1
    m_PVRDenoiserTypeAO: 1
    m_PVRFilterTypeDirect: 0
    m_PVRFilterTypeIndirect: 0
    m_PVRFilterTypeAO: 0
    m_PVRFilteringGaussRadiusDirect: 1
    m_PVRFilteringGaussRadiusIndirect: 5
    m_PVRFilteringGaussRadiusAO: 2
    m_PVRFilteringAtrousRadiusDirect: 2
    m_PVRFilteringAtrousRadiusIndirect: 2
    m_PVRFilteringAtrousRadiusAO: 2
  m_LightingDataAsset: {fileID: 0}
  m_LightingSettings: {fileID: 0}
--- !u!196 &4
NavMeshSettings:
  serializedVersion: 2
  m_ObjectHideFlags: 0
  m_BuildSettings:
    serializedVersion: 3
    agentTypeID: 0
    agentRadius: 0.5
    agentHeight: 2
    agentSlope: 45
    agentClimb: 0.4
    ledgeDropHeight: 0
    maxJumpAcrossDistance: 0
    minRegionArea: 2
    manualCellSize: 0
    cellSize: 0.16666667
    manualTileSize: 0
    tileSize: 256
    accuratePlacement: 0
    maxJobWorkers: 0
    preserveTilesOutsideBounds: 0
    debug: 0
  m_NavMeshData: {fileID: 0}
"""


class FidAllocator:
    def __init__(self):
        self.next = 100

    def take(self):
        fid = self.next
        self.next += 1
        return fid


def gameobject_block(fid, tfid, name, component_fids):
    comps = "\n".join("  - component: {fileID: %d}" % c for c in component_fids)
    return """--- !u!1 &%d
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_Component:
%s
  m_Layer: 0
  m_Name: %s
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &%d
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: %d}
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_Children: []
  m_Father: {fileID: 0}
  m_RootOrder: 0
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
""" % (fid, comps, name, tfid, fid)


def camera_block(fid, go_fid):
    return """--- !u!20 &%d
Camera:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: %d}
  m_Enabled: 1
  serializedVersion: 2
  m_ClearFlags: 1
  m_BackGroundColor: {r: 0.53, g: 0.75, b: 0.92, a: 1}
  m_projectionMatrixMode: 1
  m_GateFitMode: 2
  m_FOVAxisMode: 0
  m_SensorSize: {x: 36, y: 24}
  m_LensShift: {x: 0, y: 0}
  m_FocalLength: 50
  m_NormalizedViewPortRect:
    serializedVersion: 2
    x: 0
    y: 0
    width: 1
    height: 1
  near clip plane: 0.3
  far clip plane: 1000
  field of view: 62
  orthographic: 0
  orthographicSize: 5
  m_Depth: -1
  m_CullingMask:
    serializedVersion: 2
    m_Bits: 4294967295
  m_RenderingPath: -1
  m_TargetTexture: {fileID: 0}
  m_TargetDisplay: 0
  m_TargetEye: 3
  m_HDR: 1
  m_AllowMSAA: 1
  m_AllowDynamicResolution: 0
  m_ForceIntoRT: 0
  m_OcclusionCulling: 1
  m_StereoConvergence: 10
  m_StereoSeparation: 0.022
""" % (fid, go_fid)


def light_block(fid, go_fid):
    return """--- !u!108 &%d
Light:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: %d}
  m_Enabled: 1
  serializedVersion: 10
  m_Type: 1
  m_Shape: 0
  m_Color: {r: 1, g: 0.96, b: 0.84, a: 1}
  m_Intensity: 1.2
  m_Range: 10
  m_SpotAngle: 30
  m_InnerSpotAngle: 21.802635
  m_CookieSize: 10
  m_Shadows:
    m_Type: 2
    m_Resolution: -1
    m_CustomResolution: 1024
    m_Strength: 1
    m_Bias: 0.05
    m_NormalBias: 0.4
    m_NearPlane: 0.2
  m_Cookie: {fileID: 0}
  m_DrawHalo: 0
  m_Flare: {fileID: 0}
  m_RenderMode: 0
  m_CullingMask:
    serializedVersion: 2
    m_Bits: 4294967295
  m_Lightmapping: 4
  m_AreaSize: {x: 1, y: 1}
  m_BounceIntensity: 1
  m_ColorTemperature: 6570
  m_UseColorTemperature: 0
  m_BoundingSphereOverride: {x: 0, y: 0, z: 0, w: 0}
  m_UseBoundingSphereOverride: 0
  m_UseViewFrustumForShadowCasterCull: 1
  m_ShadowRadius: 0
  m_ShadowAngle: 0
""" % (fid, go_fid)


def monobehaviour_block(fid, go_fid, script_guid):
    return """--- !u!114 &%d
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: %d}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: %s, type: 3}
  m_Name: 
  m_EditorClassIdentifier: 
""" % (fid, go_fid, script_guid)


def build_scene(name, manager_scripts, camera_scripts, guids):
    """manager_scripts: [(GameObject name, [script rel paths])].
    camera_scripts: [script rel paths] attached to the Main Camera."""
    alloc = FidAllocator()
    parts = ["%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n", settings_block()]

    # Main Camera.
    cam_go = alloc.take()
    cam_tf = alloc.take()
    cam_comp = alloc.take()
    extra = []
    for rel in camera_scripts:
        extra.append(alloc.take())
    parts.append(gameobject_block(cam_go, cam_tf, "Main Camera", [cam_tf, cam_comp] + extra))
    # Camera transform position: behind/above origin.
    parts[-1] = parts[-1].replace(
        "  m_LocalPosition: {x: 0, y: 0, z: 0}\n  m_LocalScale: {x: 1, y: 1, z: 1}\n  m_Children: []\n  m_Father: {fileID: 0}\n  m_RootOrder: 0\n  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}\n",
        "  m_LocalPosition: {x: 0, y: 5.2, z: -9.5}\n  m_LocalScale: {x: 1, y: 1, z: 1}\n  m_Children: []\n  m_Father: {fileID: 0}\n  m_RootOrder: 0\n  m_LocalEulerAnglesHint: {x: 10, y: 0, z: 0}\n", 1)
    parts.append(camera_block(cam_comp, cam_go))
    for fid, rel in zip(extra, camera_scripts):
        parts.append(monobehaviour_block(fid, cam_go, guids[rel]))

    # Directional Light.
    light_go = alloc.take()
    light_tf = alloc.take()
    light_comp = alloc.take()
    parts.append(gameobject_block(light_go, light_tf, "Directional Light", [light_tf, light_comp]))
    parts.append(light_block(light_comp, light_go))

    # Manager GameObjects.
    for go_name, script_rels in manager_scripts:
        go = alloc.take()
        tf = alloc.take()
        comp_fids = [tf]
        mb_fids = []
        for _rel in script_rels:
            mb_fids.append(alloc.take())
        comp_fids.extend(mb_fids)
        parts.append(gameobject_block(go, tf, go_name, comp_fids))
        for fid, rel in zip(mb_fids, script_rels):
            parts.append(monobehaviour_block(fid, go, guids[rel]))

    return "".join(parts)


def script_rel(*parts):
    return os.path.join("Assets", "Scripts", *parts).replace(os.sep, "/")


def main():
    guids = script_guids()

    # .meta files for every script.
    for rel, guid in sorted(guids.items()):
        write_meta(os.path.join(PROJECT_ROOT, rel) + ".meta", guid, "MonoImporter")

    scenes = {
        "MainMenu": {
            "managers": [
                ("Managers", [
                    script_rel("Core", "GameManager.cs"),
                    script_rel("Core", "SaveManager.cs"),
                    script_rel("Core", "AdManager.cs"),
                    script_rel("Core", "FirebaseManager.cs"),
                    script_rel("Core", "UIManager.cs"),
                    script_rel("Core", "AudioManager.cs"),
                    script_rel("Core", "InputManager.cs"),
                    script_rel("Progression", "GarageManager.cs"),
                    script_rel("Progression", "MissionManager.cs"),
                    script_rel("Progression", "DailyRewardManager.cs"),
                    script_rel("Progression", "AchievementManager.cs"),
                ]),
            ],
            "camera_scripts": [],
        },
        "Race": {
            "managers": [
                ("Managers", [
                    script_rel("Gameplay", "RaceManager.cs"),
                    script_rel("Gameplay", "TrackGenerator.cs"),
                    script_rel("Gameplay", "TrafficManager.cs"),
                    script_rel("Gameplay", "CoinManager.cs"),
                    script_rel("Gameplay", "ObstacleManager.cs"),
                    script_rel("Gameplay", "EffectsManager.cs"),
                ]),
                ("Player", [
                    script_rel("Gameplay", "CarController.cs"),
                ]),
            ],
            "camera_scripts": [
                script_rel("Gameplay", "CameraController.cs"),
            ],
        },
    }

    # Sanity: every referenced script must exist in the registry.
    for scene_name, spec in scenes.items():
        for _go, rels in spec["managers"]:
            for rel in rels:
                assert rel in guids, "Missing script for scene %s: %s" % (scene_name, rel)
        for rel in spec["camera_scripts"]:
            assert rel in guids, "Missing script for scene %s: %s" % (scene_name, rel)

    scene_guids = {}
    for scene_name, spec in scenes.items():
        yaml_text = build_scene(scene_name, spec["managers"], spec["camera_scripts"], guids)
        scene_path = os.path.join(SCENES_DIR, scene_name + ".unity")
        with open(scene_path, "w", encoding="utf-8") as f:
            f.write(yaml_text)
        rel = "Assets/Scenes/%s.unity" % scene_name
        scene_guids[rel] = guid_for(rel)
        write_meta(scene_path + ".meta", scene_guids[rel], "DefaultImporter")

    # Update EditorBuildSettings.asset with the real scene GUIDs.
    ebs_path = os.path.join(PROJECT_ROOT, "ProjectSettings", "EditorBuildSettings.asset")
    with open(ebs_path, "r", encoding="utf-8") as f:
        ebs = f.read()
    ebs = ebs.replace("4d61696e4d656e755363656e653031", scene_guids["Assets/Scenes/MainMenu.unity"])
    ebs = ebs.replace("526163655363656e65303130303030", scene_guids["Assets/Scenes/Race.unity"])
    with open(ebs_path, "w", encoding="utf-8") as f:
        f.write(ebs)

    registry = {
        "scripts": guids,
        "scenes": scene_guids,
    }
    with open(REGISTRY_PATH, "w", encoding="utf-8") as f:
        json.dump(registry, f, indent=2, sort_keys=True)

    print("Wrote %d script .meta files." % len(guids))
    print("Wrote scenes: %s" % ", ".join(sorted(scene_guids)))
    print("Registry: %s" % REGISTRY_PATH)


if __name__ == "__main__":
    sys.exit(main())
