using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class ArboticaUIStyler
{
    private const string UndoName = "Styl UI Arbotica";
    private static readonly Color LabelColor = new Color32(232, 228, 236, 255);
    private static readonly Color CloseLabelColor = new Color32(255, 90, 106, 255);

    // Krawedzie 9-slice w pikselach grafiki (lewa, dol, prawa, gora): rogi okna i pasek przycisku sie nie rozciagaja.
    private static readonly (string name, Vector4 border)[] Sprites =
    {
        ("UI_Okno", new Vector4(34, 34, 34, 34)),
        ("UI_Okno_Blad", new Vector4(34, 34, 34, 34)),
        ("UI_Przycisk_Zwykly", new Vector4(12, 4, 4, 4)),
        ("UI_Przycisk_Najechany", new Vector4(12, 4, 4, 4)),
        ("UI_Przycisk_Wcisniety", new Vector4(12, 4, 4, 4)),
        ("UI_Przycisk_Nieaktywny", new Vector4(12, 4, 4, 4)),
        ("UI_Zamknij", new Vector4(4, 4, 4, 4)),
        ("UI_Linia", Vector4.zero),
        ("UI_Znak_wodny", Vector4.zero),
        ("UI_Zdrowie_Ramka", new Vector4(4, 4, 4, 4)),
        ("UI_Zdrowie_Ramka_Boss", new Vector4(12, 6, 12, 6)),
        ("UI_Zdrowie_Gracz", Vector4.zero),
        ("UI_Zdrowie_Wrog", Vector4.zero),
        ("Dysk_Miasto", Vector4.zero),
    };

    [MenuItem("Narzedzia/Styl UI Arbotica/Przygotuj grafiki")]
    private static void PrepareOnly()
    {
        PrepareSprites();
        Debug.Log("Grafiki UI maja ustawiony import i krawedzie 9-slice.");
    }

    [MenuItem("Narzedzia/Styl UI Arbotica/Zastosuj w otwartej scenie")]
    private static void ApplyToScene()
    {
        PrepareSprites();
        Sprite normal = LoadSprite("UI_Przycisk_Zwykly");
        Sprite hover = LoadSprite("UI_Przycisk_Najechany");
        Sprite pressed = LoadSprite("UI_Przycisk_Wcisniety");
        Sprite disabled = LoadSprite("UI_Przycisk_Nieaktywny");
        Sprite close = LoadSprite("UI_Zamknij");
        if(normal == null || hover == null || pressed == null || disabled == null || close == null)
        {
            Debug.LogError("Brakuje grafik UI_Przycisk_... albo UI_Zamknij. Wrzuc caly folder UI_Arbotica do projektu.");
            return;
        }

        foreach(Button button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            StyleButton(button, normal, hover, pressed, disabled, close);
        }

        TMP_FontAsset tmpFont = LoadFirst<TMP_FontAsset>("Unifont");
        if(tmpFont != null)
        {
            foreach(TMP_Text label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Undo.RecordObject(label, UndoName);
                label.font = tmpFont;
                PrefabUtility.RecordPrefabInstancePropertyModifications(label);
            }
        }
        else
        {
            Debug.LogWarning("Nie ma Font Asset z Unifont, wiec napisy TextMeshPro zostaly w starej czcionce.");
        }

        Font legacyFont = LoadFirst<Font>("Unifont");
        if(legacyFont != null)
        {
            foreach(Text label in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Undo.RecordObject(label, UndoName);
                label.font = legacyFont;
                PrefabUtility.RecordPrefabInstancePropertyModifications(label);
            }
        }
        Debug.Log("Styl UI Arbotica zastosowany. Zapisz scene (Ctrl+S).");
    }

    [MenuItem("Narzedzia/Styl UI Arbotica/Ramka okna dla zaznaczonych")]
    private static void WindowFrame()
    {
        ApplyFrame("UI_Okno");
    }

    [MenuItem("Narzedzia/Styl UI Arbotica/Ramka bledu dla zaznaczonych")]
    private static void ErrorFrame()
    {
        ApplyFrame("UI_Okno_Blad");
    }

    private static void ApplyFrame(string name)
    {
        PrepareSprites();
        Sprite frame = LoadSprite(name);
        if(frame == null)
        {
            Debug.LogError("Brakuje grafiki " + name + ".");
            return;
        }
        foreach(GameObject selected in Selection.gameObjects)
        {
            if(selected.TryGetComponent(out Image image))
            {
                SetImage(image, frame);
            }
        }
    }

    private static void StyleButton(Button button, Sprite normal, Sprite hover, Sprite pressed, Sprite disabled, Sprite close)
    {
        Image image = button.targetGraphic as Image;
        if(image == null)
        {
            return;
        }
        TMP_Text tmpLabel = button.GetComponentInChildren<TMP_Text>(true);
        Text legacyLabel = button.GetComponentInChildren<Text>(true);
        string caption = "";
        if(tmpLabel != null)
        {
            caption = tmpLabel.text;
        }
        else if(legacyLabel != null)
        {
            caption = legacyLabel.text;
        }
        // Przycisk zamykania dostaje sama ramke, bo znak X daje juz jego napis.
        bool isClose = caption.Trim() == "X";

        SetImage(image, isClose ? close : normal);
        Undo.RecordObject(button, UndoName);
        if(isClose)
        {
            button.transition = Selectable.Transition.ColorTint;
        }
        else
        {
            button.transition = Selectable.Transition.SpriteSwap;
            // Po kliknieciu przycisk zostaje "zaznaczony"; zwykla grafika w tym stanie nie wyglada na wcisniety na stale.
            button.spriteState = new SpriteState { highlightedSprite = hover, pressedSprite = pressed, selectedSprite = normal, disabledSprite = disabled };
        }
        PrefabUtility.RecordPrefabInstancePropertyModifications(button);

        Color color = isClose ? CloseLabelColor : LabelColor;
        if(tmpLabel != null)
        {
            Undo.RecordObject(tmpLabel, UndoName);
            tmpLabel.color = color;
            PrefabUtility.RecordPrefabInstancePropertyModifications(tmpLabel);
        }
        if(legacyLabel != null)
        {
            Undo.RecordObject(legacyLabel, UndoName);
            legacyLabel.color = color;
            PrefabUtility.RecordPrefabInstancePropertyModifications(legacyLabel);
        }
    }

    private static void SetImage(Image image, Sprite sprite)
    {
        Undo.RecordObject(image, UndoName);
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        // Bez tego zmiany w obiektach z prefabow (np. PauseCanvas) znikaja po ponownym otwarciu sceny.
        PrefabUtility.RecordPrefabInstancePropertyModifications(image);
    }

    private static void PrepareSprites()
    {
        foreach((string name, Vector4 border) in Sprites)
        {
            string path = FindPath(name);
            if(path == null)
            {
                continue;
            }
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
        }
    }

    private static string FindPath(string name)
    {
        // Wyszukiwarka Unity znajduje tez nazwy zawierajace szukana (UI_Okno pasuje do UI_Okno_Blad), wiec liczy sie dokladna nazwa pliku.
        foreach(string guid in AssetDatabase.FindAssets(name + " t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if(Path.GetFileNameWithoutExtension(path) == name)
            {
                return path;
            }
        }
        return null;
    }

    private static Sprite LoadSprite(string name)
    {
        string path = FindPath(name);
        if(path == null)
        {
            return null;
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static T LoadFirst<T>(string name) where T : Object
    {
        foreach(string guid in AssetDatabase.FindAssets(name + " t:" + typeof(T).Name))
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if(asset != null)
            {
                return asset;
            }
        }
        return null;
    }
}
