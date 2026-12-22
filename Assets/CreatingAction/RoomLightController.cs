using UnityEngine;

//部屋の電気のON/OFFを切り替える
public class RoomLightController : MonoBehaviour, IResetInterface
{
    public static RoomLightController roomLightInstance;
    [SerializeField] Light roomLight;

    //電気を消したときの周囲の明るさ（つけているときに対する割合。真っ暗にせず、物の輪郭が見える程度にする）
    [SerializeField, Range(0f, 1f)] float offBrightness = 0.5f;

    //電気を消したときの空の明るさ（部屋に天井がなく空が見えるため、空も暗くする）
    [SerializeField, Range(0f, 1f)] float offSkyBrightness = 0.12f;

    float onAmbientIntensity;
    float onReflectionIntensity;
    Material onSkybox;
    Material offSkybox;

    public bool IsOn { get; private set; } = true;

    private void Awake()
    {
        if (roomLightInstance is null)
        {
            roomLightInstance = this;
        }

        onAmbientIntensity = RenderSettings.ambientIntensity;
        onReflectionIntensity = RenderSettings.reflectionIntensity;

        //空のマテリアルは共有のため直接変えず、暗くした複製を作って切り替える
        onSkybox = RenderSettings.skybox;
        offSkybox = new Material(onSkybox);
        offSkybox.SetFloat("_Exposure", onSkybox.GetFloat("_Exposure") * offSkyBrightness);
    }

    public void Toggle()
    {
        SetLight(!IsOn);
    }

    private void SetLight(bool on)
    {
        IsOn = on;
        roomLight.enabled = on;
        RenderSettings.ambientIntensity = on ? onAmbientIntensity : onAmbientIntensity * offBrightness;
        RenderSettings.reflectionIntensity = on ? onReflectionIntensity : onReflectionIntensity * offBrightness;
        RenderSettings.skybox = on ? onSkybox : offSkybox;
    }

    public void InitialzedObject()
    {
        SetLight(true);
    }
}
