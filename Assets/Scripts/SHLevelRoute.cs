using UnityEngine;
using UnityEngine.SceneManagement;

public class SHLevelRoute : MonoBehaviour
{
    public Transform player;
    public string nextScene;
    public string objective;
    public bool completed;
    bool ready;
    void Update()
    {
        if (player == null || completed) return;
        float d = Vector2.Distance(player.position, transform.position);
        if (d > 1.2f) ready = true;
        if (!ready || d > .8f) return;
        completed = true;
        if (!string.IsNullOrEmpty(nextScene)) SceneManager.LoadScene(nextScene);
    }
    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box);
        style.fontSize = Mathf.Clamp(Screen.height / 40, 12, 20);
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(1f,.9f,.7f);
        float w = Mathf.Min(500, Screen.width - 16);
        GUI.Box(new Rect((Screen.width-w)/2,Screen.height-48,w,38), completed ? "Cripta explorada - nivel completado" : objective,style);
        if (completed) return;
        var cam = Camera.main;
        if (cam == null) return;
        var p = cam.WorldToScreenPoint(transform.position);
        if (p.z > 0 && p.x > 65 && p.x < Screen.width-65 && p.y > 40 && p.y < Screen.height-40)
            GUI.Box(new Rect(p.x-65, Screen.height-p.y-44,130,28),string.IsNullOrEmpty(nextScene)?"Salida":"Entrada a cripta",style);
    }
}
