using UnityEngine;

public class WeaponManaager : MonoBehaviour
{
    private enum ArmaAtiva
    {
        Arco,
        Mosquete
    }

    [SerializeField] private ArmaAtiva armaAtiva = ArmaAtiva.Arco;
    [SerializeField] private Arco arco;
    [SerializeField] private Mosquete mosquete;

    void Awake()
    {
        if (arco == null)
            arco = GetComponentInChildren<Arco>(true);

        if (mosquete == null)
            mosquete = GetComponentInChildren<Mosquete>(true);

        bool usarArco = armaAtiva == ArmaAtiva.Arco;

        if (arco != null)
            arco.enabled = usarArco;

        if (mosquete != null)
            mosquete.enabled = !usarArco;

        if (usarArco && arco == null)
            Debug.LogWarning("WeaponManaager: adicione ou atribua o componente Arco.", this);

        if (!usarArco && mosquete == null)
            Debug.LogWarning("WeaponManaager: adicione ou atribua o componente Mosquete.", this);
    }
}
