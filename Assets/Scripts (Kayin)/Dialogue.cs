using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI myText;
    public bool setup = false;

    public float curChar;
    public int page;

    public static Dialogue instance;

    [HideInInspector] public List<string> text = new List<String>();
    [HideInInspector] public bool locked;
    [HideInInspector] public List<CharacterProperties> chars = new List<CharacterProperties>();

    public bool finished_signal = false;
    public Sprite[] prompters;


    void Start()
    {
        instance = this;
        Text_refresh();
    }

    void Update()
    {
        var t = Dialogue.instance;
        if (t.setup)
        {
            page = 0;
            curChar = 0;
            setup = false;
            t.locked = false;
        }
        if (t.text.Count == 0){myText.text = ""; return;}

        var spd = 24f;
        char chr = t.text[page][Mathf.Clamp(Mathf.FloorToInt(curChar), 0, t.text[page].Length - 1)];
        switch (chr) //Makes the dialogue play slower when a grammatical character happens
        {
            case '.': spd = 6f; break;
            case ',': spd = 12f; break;
            case '!': spd = 6f; break;
            case ':': spd = 6f; break;
            default: spd = 24f; break;
        }
        curChar += spd * Time.deltaTime;
        curChar = Mathf.Clamp(curChar, 0, t.text[page].Length);
        myText.text = t.text[page];

        if (Input.GetKeyDown(KeyCode.Space)) //!!! CHANGE THIS!
        {
            nextPage();
        }
    }

    public static void scr_text(string dialogue)
    {
        var t = Dialogue.instance;
        t.text.Add(dialogue);
        int curPage = t.text.Count - 1;

        if (curPage != 0) { return; }
        Dialogue.TextSetup(dialogue, curPage);
    }

    public void nextPage()
    {
        var t = Dialogue.instance;
        if (t.text.Count == 0) { return; }
        if (curChar >= t.text[page].Length && !t.locked)
        {
            if (page + 1 >= t.text.Count)
            {
                page = 0;
                Text_refresh(false);
                finished_signal = true;
                return;
            }
            page += 1;
            curChar = 0;
            Dialogue.TextSetup(t.text[page], page);
        }
        else
        {
            curChar = t.text[page].Length;
        }
    }
    public static void TextSetup(string dialogue, int curPage)
    {
        var t = Dialogue.instance;

        int n = 0;
        t.Text_refresh(false);

        Color32 openCol = new Color32(255, 255, 255, 255);
        bool openShake = false;
        bool openWave = false;

        for (int i = 0; i < dialogue.Length; i++)
        {
            char c = dialogue[i];

            /*------------------------------------------------------------
            
            Sets up commands within the text
                "/C" sets up colors, the character to the right of the command setup
                    "w" sets the color to WHITE
                    "r" sets the color to RED
                    "g" sets the color to GREEN
                    "b" sets the color to BLUE
                    "y" sets the color to YELLOW
                    "G" sets the color to GREY
                "/S" sets character shake ON and OFF
                "/W" sets character wave ON and OFF
                "/X" turns off every effect and sets the current color to white
                "/L" locks the text meaning the user can't reach the next page by confirming
                       
            ------------------------------------------------------------ */

            if (c == '/')
            {
                char c2 = dialogue[i + 1];
                switch (c2)
                {
                    case 'C':
                        char c3 = dialogue[i + 2];
                        switch (c3)
                        {
                            case 'w': openCol = new Color32(255, 255, 255, 255); break; //white
                            case 'r': openCol = new Color32(255, 0, 0, 255); break; //red
                            case 'g': openCol = new Color32(0, 255, 0, 255); break; //green
                            case 'b': openCol = new Color32(0, 255, 255, 255); break; //blue (cyan)
                            case 'y': openCol = new Color32(255, 255, 0, 255); break; //yellow
                            case 'G': openCol = new Color32(169, 169, 169, 255); break; //yellow
                        }
                        t.text[curPage] = t.text[curPage].Remove(i - n, 3);
                        i += 3; n += 3;
                        break;
                    case 'S':
                        openShake = !openShake;
                        t.text[curPage] = t.text[curPage].Remove(i - n, 2);
                        i += 2; n += 2;
                        break;
                    case 'W':
                        openWave = !openWave;
                        t.text[curPage] = t.text[curPage].Remove(i - n, 2);
                        i += 2; n += 2;
                        break;
                    case 'X':
                        openShake = false;
                        openWave = false;
                        openCol = new Color32(255, 255, 255, 255);
                        t.text[curPage] = t.text[curPage].Remove(i - n, 2);
                        i += 2; n += 2;
                        break;
                    case 'L':
                        t.locked = !t.locked;
                        t.text[curPage] = t.text[curPage].Remove(i - n, 2);
                        i += 2; n += 2;
                        break;
                }
            }
            t.addCharacter(openCol, openShake, openWave);
        }
    }

    public void Text_refresh(bool refreshAll = true)
    {
        Dialogue.instance.text.Clear();
        Dialogue.instance.chars.Clear();

        if (refreshAll)
        {
            Dialogue.instance.setup = true;
            Dialogue.instance.locked = false;
            Dialogue.instance.finished_signal = false;
        }
    }

    void addCharacter(Color32 col, bool shake, bool wave)
    {
        CharacterProperties newChar = new CharacterProperties();
        newChar.color = col;
        newChar.shake = shake;
        newChar.wave = wave;

        Dialogue.instance.chars.Add(newChar);
    }

    [Serializable]
    public struct CharacterProperties
    {
        public Color32 color;
        public bool shake, wave;
    }
}