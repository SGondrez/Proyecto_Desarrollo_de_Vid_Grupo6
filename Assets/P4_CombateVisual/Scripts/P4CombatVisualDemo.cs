using UnityEngine;

// Visual preview only. No damage, AI, energy consumption or gameplay changes.
public class P4CombatVisualDemo : MonoBehaviour
{
    public Animator clary;
    public Animator enemy;
    public GameObject[] runePrefabs;
    private string direction = "South";
    private GameObject activeRune;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) Face("North");
        if (Input.GetKeyDown(KeyCode.S)) Face("South");
        if (Input.GetKeyDown(KeyCode.A)) Face("West");
        if (Input.GetKeyDown(KeyCode.D)) Face("East");
        if (Input.GetKeyDown(KeyCode.Space)) clary.Play("Attack_"+direction,0,0);
        if (Input.GetKeyDown(KeyCode.E)) enemy.Play("Attack",0,0);
        if (Input.GetKeyDown(KeyCode.M)) enemy.Play("Walk",0,0);
        if (Input.GetKeyDown(KeyCode.K)) enemy.Play("Death",0,0);
        if (Input.GetKeyDown(KeyCode.I)) enemy.Play("Idle",0,0);
        if (Input.GetKeyDown(KeyCode.Alpha1)) Rune(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Rune(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Rune(2);
    }
    void Face(string value){direction=value;clary.Play("Idle_"+direction,0,0);}
    void Rune(int index)
    {
        if(activeRune!=null) Destroy(activeRune);
        activeRune=Instantiate(runePrefabs[index],clary.transform.position+Vector3.up*.65f,Quaternion.identity);
        Destroy(activeRune,.8f);
    }
    void OnGUI()
    {
        GUI.Box(new Rect(10,10,420,112),"Persona 4 - Prueba visual de combate");
        GUI.Label(new Rect(22,35,400,24),"W A S D: orientación | Espacio: ataque Clary");
        GUI.Label(new Rect(22,58,400,24),"E: ataque enemigo | M: caminar | K: muerte | I: reposo");
        GUI.Label(new Rect(22,81,400,24),"1: Fuerza | 2: Curación | 3: Velocidad");
    }
}
