using UnityEngine;
using TMPro;

public class InteractionManager : MonoBehaviour
{
    [Header("UI Tekst")]
    public GameObject TeaText; // Tvoj Text (TMP) objekt

    [Header("Nastavitve Razdalje (v metrih)")]
    public float RazdaljaZaOdpiranje = 2f; // 40 cm radijus

    // Reference na objekte
    private GameObject _teapot;
    private GameObject _teaBox;
    private GameObject _teaCup;
    private GameObject _sugarBowl;
    private GameObject _plate;

    void Update()
    {
        if (!_teapot) _teapot = NajdiObjektSamoPoImenu("Teapot");
        if (!_teaBox) _teaBox = NajdiObjektSamoPoImenu("TeaBox");
        if (!_teaCup) _teaCup = NajdiObjektSamoPoImenu("TeaCup");
        if (!_sugarBowl) _sugarBowl = NajdiObjektSamoPoImenu("SugarBowl");
        if (!_plate) _plate = NajdiObjektSamoPoImenu("Plate");

        /*
        if (!JeViden(_teapot) || !JeViden(_teaBox) || !JeViden(_teaCup) ||
            !JeViden(_sugarBowl) || !JeViden(_plate))
        {
            if (TeaText != null) TeaText.SetActive(false);
        }*/

        // --- LOGIKA ---

        // SCENARIJ 1: Teapot + TeaBox -> Odpri pokrov
        if (JeViden(_teapot) && JeViden(_teaBox))
        {
            float dist = Vector3.Distance(_teapot.transform.position, _teaBox.transform.position);

            // Išči "SkatlaGore" (pokrov) v TeaBox
            Transform pokrov = NajdiOtrokaRekurzivno(_teaBox.transform, "SkatlaGore");

            if (pokrov != null)
            {
                if (dist < RazdaljaZaOdpiranje)
                {
                    // Odpri (rotiraj)
                    pokrov.localRotation = Quaternion.Slerp(
                        pokrov.localRotation,
                        Quaternion.Euler(180, 0, -90), // Prilagodi kot, če ne dela prav
                        Time.deltaTime * 2
                    );
                }
                else
                {
                    // Zapri
                    pokrov.localRotation = Quaternion.Slerp(
                        pokrov.localRotation,
                        Quaternion.Euler(180, 0, 0),
                        Time.deltaTime * 2
                    );
                }
            }
        }

        // SCENARIJ 2: Teapot + TeaBox + TeaCup -> Napolni čaj in para
        if (JeViden(_teapot) && JeViden(_teaBox) && JeViden(_teaCup))
        {
            float d1 = Vector3.Distance(_teapot.transform.position, _teaCup.transform.position);
            bool najBoCaj = (d1 < RazdaljaZaOdpiranje);

            // Išči "TeaFluid" in "Para" v TeaCup
            Transform tekocina = NajdiOtrokaRekurzivno(_teaCup.transform, "TeaFluid");
            Transform para = NajdiOtrokaRekurzivno(_teaCup.transform, "Para");

            if (tekocina != null)
            {
                tekocina.gameObject.SetActive(najBoCaj);
            }

            // SCENARIJ 3: SugarBowl ustavi paro
            if (para != null)
            {
                bool paraAktivna = najBoCaj;

                if (JeViden(_sugarBowl))
                {
                    float dSugar = Vector3.Distance(_teaCup.transform.position, _sugarBowl.transform.position);
                    if (dSugar < RazdaljaZaOdpiranje)
                    {
                        paraAktivna = false;
                        // TODO: Tukaj lahko dodaš logiko za odstranjevanje kock sladkorja
                    }
                }

                para.gameObject.SetActive(paraAktivna);
            }
        }

        // SCENARIJ 4: Vse skupaj + Plate -> Prikaži tekst
        if (JeViden(_teapot) && JeViden(_teaBox) && JeViden(_teaCup) &&
            JeViden(_sugarBowl) && JeViden(_plate))
        {
            float distPlate = Vector3.Distance(_plate.transform.position, _teaCup.transform.position);

            if (distPlate < RazdaljaZaOdpiranje && TeaText != null)
            {
                TeaText.SetActive(true);
            }
            else if (TeaText != null)
            {
                TeaText.SetActive(false);
            }
        }
    }

    // Preverimo, če objekt obstaja IN je viden
    bool JeViden(GameObject obj)
    {
        return obj != null && obj.activeSelf;
    }

    // Najdi objekt po delnem imenu
    GameObject NajdiObjektSamoPoImenu(string delImena)
    {
        GameObject[] vsi = FindObjectsOfType<GameObject>();
        foreach (GameObject go in vsi)
        {
            // PlaceTrackedImages ustvari objekte z točnim imenom (ne "(Clone)")
            if (go.name.Contains(delImena) && go.transform.parent != null)
            {
                return go;
            }
        }
        return null;
    }

    // Rekurzivno išči otroka (za globlje hijerarhije)
    Transform NajdiOtrokaRekurzivno(Transform parent, string ime)
    {
        // Najprej preveri direktne otroke
        Transform najdeno = parent.Find(ime);
        if (najdeno != null) return najdeno;

        // Potem preveri otroke otrok (rekurzivno)
        foreach (Transform otrok in parent)
        {
            najdeno = NajdiOtrokaRekurzivno(otrok, ime);
            if (najdeno != null) return najdeno;
        }

        return null;
    }
}