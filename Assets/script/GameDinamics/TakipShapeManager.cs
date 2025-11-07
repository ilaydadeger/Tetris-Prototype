using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakipShapeManager : MonoBehaviour
{
    private ShapeManager takipShape = null;
    private bool dibeDegdiMi = false;
    public Color color = new Color(1f, 1f, 1f, 0.2f);

    public void TakipShapeOlustur(ShapeManager gercekShape, BoardManager board)
    {
        if (!takipShape)
        {
            takipShape = Instantiate(gercekShape,gercekShape.transform.position, gercekShape.transform.rotation) as  ShapeManager;

            takipShape.name = "TakipShape";
            
            SpriteRenderer[] tumSprites = takipShape.GetComponentsInChildren<SpriteRenderer>();

            foreach (SpriteRenderer sprite in tumSprites)
            {
                sprite.color = color;
            }
        }
        else
        {
            takipShape.transform.position = gercekShape.transform.position;
            takipShape.transform.rotation = gercekShape.transform.rotation;
        }

        dibeDegdiMi = false;
        while (!dibeDegdiMi)
        {
            takipShape.AsagiHareket();
            if (!board.GecerliPozisyondami(takipShape))
            {
                takipShape.YukariHareket();
                dibeDegdiMi = true;
            }
        }
    }

    public void ResetFnk()
    {
        Destroy(takipShape.gameObject);
    }
}
