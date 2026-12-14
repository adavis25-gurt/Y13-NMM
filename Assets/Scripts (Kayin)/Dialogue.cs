using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
using static UnityEngine.Audio.GeneratorInstance;
using static UnityEngine.EventSystems.EventTrigger;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI myText;
    public bool setup = false;

    public float curChar;
    public int page;

    public static Dialogue instance;

    [HideInInspector] public List<string> text = new List<String>();
    [HideInInspector] public List<Color32> t_color = new List<Color32>();
    [HideInInspector] public List<bool> t_shake = new List<bool>();
    [HideInInspector] public List<bool> t_wave = new List<bool>();
    [HideInInspector] public bool locked;

    public bool finished_signal = false;
    public Sprite[] prompters;


    void Start()
    {
        instance = this;
        Text_refresh();
    }

    // Update is called once per frame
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

        if (t.text.Count == 0)
        {
            var cursor = transform.GetChild(1).gameObject;
            transform.GetChild(1).gameObject.SetActive(false);
            cursor.GetComponent<RectTransform>().localPosition = new Vector3(cursor.GetComponent<RectTransform>().localPosition.x, -52, 0);
            myText.text = ""; return;
        }

        var spd = 24f;
        char chr = t.text[page][Mathf.Clamp(Mathf.FloorToInt(curChar), 0, t.text[page].Length - 1)];

        switch (chr)
        {
            case '.':
                spd = 6f;
                break;
            case ',':
                spd = 12f;
                break;
            case '!':
                spd = 6f;
                break;
            case ':':
                spd = 6f;
                break;
            default:
                spd = 24f;
                break;
        }
        curChar += spd * Time.deltaTime;
        curChar = Mathf.Clamp(curChar, 0, t.text[page].Length);

        myText.text = t.text[page];

        if (Input.GetKeyDown(KeyCode.Space)) //!!! CHANGE THIS!
        {
            nextPage();
        }

        if (curChar >= t.text[page].Length && !t.locked)
        {
            transform.GetChild(1).gameObject.SetActive(true);
            var cursor = transform.GetChild(1).gameObject;
            cursor.transform.position = new Vector3(cursor.transform.position.x, cursor.transform.position.y + Function.Sine(0.02f, 10), 0);
            cursor.GetComponent<UnityEngine.UI.Image>().sprite = prompters[page + 1 >= t.text.Count ? 1 : 0];
            cursor.GetComponent<UnityEngine.UI.Image>().color = new Color32(169, 169, 169, 255);
        }
        else
        {
            var cursor = transform.GetChild(1).gameObject;
            transform.GetChild(1).gameObject.SetActive(false);
            cursor.GetComponent<RectTransform>().localPosition = new Vector3(cursor.GetComponent<RectTransform>().localPosition.x, -52, 0);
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
        t.t_color.Clear();
        t.t_shake.Clear();
        t.t_wave.Clear();

        Color32 openCol = new Color32(255, 255, 255, 255);
        bool openShake = false;
        bool openWave = false;

        for (int i = 0; i < dialogue.Length; i++)
        {
            char c = dialogue[i];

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
            t.t_color.Add(openCol);
            t.t_shake.Add(openShake);
            t.t_wave.Add(openWave);
        }
    }

    public void Text_refresh(bool refreshAll = true)
    {
        Dialogue.instance.text.Clear();
        Dialogue.instance.t_color.Clear();
        Dialogue.instance.t_shake.Clear();
        Dialogue.instance.t_wave.Clear();

        if (refreshAll)
        {
            Dialogue.instance.setup = true;
            Dialogue.instance.locked = false;
            Dialogue.instance.finished_signal = false;
        }
    }
}