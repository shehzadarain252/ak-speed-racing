using System.Collections.Generic;
using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>Handles to the animated parts of a procedurally built car.</summary>
    public class CarModelRefs
    {
        public List<Transform> wheels = new List<Transform>();
        public List<Transform> frontWheels = new List<Transform>();
        public List<GameObject> nitroFlames = new List<GameObject>();
        public Material brakeLightMaterial;
        public Material bodyMaterial;

        public void SpinWheels(float forwardSpeedMs, float steerInput)
        {
            float spin = forwardSpeedMs * 360f / (Mathf.PI * 0.7f) * Time.deltaTime;
            for (int i = 0; i < wheels.Count; i++)
            {
                wheels[i].Rotate(spin, 0f, 0f, Space.Self);
            }
            for (int i = 0; i < frontWheels.Count; i++)
            {
                Vector3 euler = frontWheels[i].localEulerAngles;
                euler.y = steerInput * 25f;
                frontWheels[i].localEulerAngles = euler;
            }
        }

        public void SetNitroFlames(bool active)
        {
            for (int i = 0; i < nitroFlames.Count; i++)
            {
                if (nitroFlames[i] != null) nitroFlames[i].SetActive(active);
            }
        }

        public void SetBrakeLights(bool braking)
        {
            if (brakeLightMaterial != null)
            {
                brakeLightMaterial.SetColor("_EmissionColor", braking ? Color.red * 3f : Color.red * 0.4f);
            }
        }
    }

    /// <summary>
    /// Builds a complete 3D car from Unity primitives (no FBX models in
    /// the first build, by design). Body, cabin, spoiler, 4 spinning +
    /// steering wheels, headlights, brake lights and nitro flame cones.
    /// Colour and proportions come from CarData.
    /// </summary>
    public static class CarModelBuilder
    {
        public static CarModelRefs BuildCar(CarData carData, Transform parent)
        {
            CarModelRefs refs = new CarModelRefs();

            GameObject root = new GameObject("CarModel_" + carData.id);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = Vector3.zero;
            root.transform.localRotation = Quaternion.identity;

            refs.bodyMaterial = new Material(Shader.Find("Standard"));
            refs.bodyMaterial.color = carData.BodyColor;
            // Body reflections: metallic + smooth.
            refs.bodyMaterial.SetFloat("_Metallic", 0.7f);
            refs.bodyMaterial.SetFloat("_Glossiness", 0.8f);

            // Main body (low, wide, aerodynamic wedge).
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            body.transform.localScale = new Vector3(1.9f, 0.55f, 4.2f);
            body.GetComponent<Renderer>().material = refs.bodyMaterial;

            // Nose.
            GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nose.name = "Nose";
            nose.transform.SetParent(root.transform);
            nose.transform.localPosition = new Vector3(0f, 0.42f, 2.15f);
            nose.transform.localScale = new Vector3(1.7f, 0.35f, 0.6f);
            nose.GetComponent<Renderer>().material = refs.bodyMaterial;

            // Cabin (dark glass).
            Material glass = new Material(Shader.Find("Standard"));
            glass.color = new Color(0.08f, 0.1f, 0.14f, 1f);
            glass.SetFloat("_Metallic", 0.9f);
            glass.SetFloat("_Glossiness", 0.9f);
            GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name = "Cabin";
            cabin.transform.SetParent(root.transform);
            cabin.transform.localPosition = new Vector3(0f, 1.0f, -0.3f);
            cabin.transform.localScale = new Vector3(1.5f, 0.5f, 1.9f);
            cabin.GetComponent<Renderer>().material = glass;

            // Spoiler.
            GameObject spoiler = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spoiler.name = "Spoiler";
            spoiler.transform.SetParent(root.transform);
            spoiler.transform.localPosition = new Vector3(0f, 1.05f, -2.0f);
            spoiler.transform.localScale = new Vector3(1.9f, 0.08f, 0.5f);
            spoiler.GetComponent<Renderer>().material = refs.bodyMaterial;
            GameObject spoilerLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spoilerLeft.name = "SpoilerStrutL";
            spoilerLeft.transform.SetParent(root.transform);
            spoilerLeft.transform.localPosition = new Vector3(-0.7f, 0.85f, -2.0f);
            spoilerLeft.transform.localScale = new Vector3(0.1f, 0.4f, 0.3f);
            spoilerLeft.GetComponent<Renderer>().material = refs.bodyMaterial;
            GameObject spoilerRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spoilerRight.name = "SpoilerStrutR";
            spoilerRight.transform.SetParent(root.transform);
            spoilerRight.transform.localPosition = new Vector3(0.7f, 0.85f, -2.0f);
            spoilerRight.transform.localScale = new Vector3(0.1f, 0.4f, 0.3f);
            spoilerRight.GetComponent<Renderer>().material = refs.bodyMaterial;

            // Wheels: cylinders rotated so the axle is along X.
            Material tyre = new Material(Shader.Find("Standard"));
            tyre.color = new Color(0.05f, 0.05f, 0.05f, 1f);
            Material hub = new Material(Shader.Find("Standard"));
            hub.color = new Color(0.75f, 0.75f, 0.8f, 1f);
            hub.SetFloat("_Metallic", 0.9f);
            Vector3[] wheelPositions = new Vector3[]
            {
                new Vector3(-0.95f, 0.35f, 1.35f),
                new Vector3(0.95f, 0.35f, 1.35f),
                new Vector3(-0.95f, 0.35f, -1.35f),
                new Vector3(0.95f, 0.35f, -1.35f)
            };
            for (int i = 0; i < wheelPositions.Length; i++)
            {
                GameObject wheelPivot = new GameObject("WheelPivot_" + i);
                wheelPivot.transform.SetParent(root.transform);
                wheelPivot.transform.localPosition = wheelPositions[i];
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Wheel";
                wheel.transform.SetParent(wheelPivot.transform);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.7f, 0.3f, 0.7f);
                wheel.GetComponent<Renderer>().material = tyre;
                GameObject hubcap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hubcap.name = "Hubcap";
                hubcap.transform.SetParent(wheelPivot.transform);
                hubcap.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                hubcap.transform.localScale = new Vector3(0.4f, 0.32f, 0.4f);
                hubcap.GetComponent<Renderer>().material = hub;
                refs.wheels.Add(wheelPivot.transform);
                if (i < 2) refs.frontWheels.Add(wheelPivot.transform);
            }

            // Headlights (emissive white) and brake lights (emissive red).
            Material headlightMat = new Material(Shader.Find("Standard"));
            headlightMat.SetColor("_EmissionColor", Color.white * 2f);
            headlightMat.color = Color.white;
            for (int i = -1; i <= 1; i += 2)
            {
                GameObject light = GameObject.CreatePrimitive(PrimitiveType.Cube);
                light.name = "Headlight";
                light.transform.SetParent(root.transform);
                light.transform.localPosition = new Vector3(i * 0.6f, 0.5f, 2.42f);
                light.transform.localScale = new Vector3(0.45f, 0.12f, 0.05f);
                light.GetComponent<Renderer>().material = headlightMat;
            }
            refs.brakeLightMaterial = new Material(Shader.Find("Standard"));
            refs.brakeLightMaterial.color = Color.red;
            refs.brakeLightMaterial.SetColor("_EmissionColor", Color.red * 0.4f);
            GameObject brake = GameObject.CreatePrimitive(PrimitiveType.Cube);
            brake.name = "BrakeLight";
            brake.transform.SetParent(root.transform);
            brake.transform.localPosition = new Vector3(0f, 0.62f, -2.12f);
            brake.transform.localScale = new Vector3(1.6f, 0.12f, 0.05f);
            brake.GetComponent<Renderer>().material = refs.brakeLightMaterial;

            // Nitro flame cones at the exhausts (hidden until nitro).
            Material flameMat = new Material(Shader.Find("Standard"));
            flameMat.SetColor("_EmissionColor", new Color(1f, 0.5f, 0f, 1f) * 3f);
            flameMat.color = new Color(1f, 0.6f, 0f, 1f);
            for (int i = -1; i <= 1; i += 2)
            {
                GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                flame.name = "NitroFlame";
                flame.transform.SetParent(root.transform);
                flame.transform.localPosition = new Vector3(i * 0.5f, 0.45f, -2.6f);
                flame.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                flame.transform.localScale = new Vector3(0.35f, 1.2f, 0.35f);
                flame.GetComponent<Renderer>().material = flameMat;
                flame.SetActive(false);
                refs.nitroFlames.Add(flame);
            }

            return refs;
        }
    }
}
