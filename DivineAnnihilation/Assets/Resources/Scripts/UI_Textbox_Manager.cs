//========== Neverway 2022 Project Script | Written by Unknown Dev ============

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Textbox_Manager : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Textbox_Data textboxData;
    public bool active;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private int currentLineIndex;
    private int currentPortraitIndex;
    private string displayMode;
    private string currentTextContent;
    private Textbox_Data.TextboxLine currentLineData;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Menu_Pausing menuPausing;
    [SerializeField] private TMP_Text monoTextField;
    [SerializeField] private TMP_Text diaTextField;
    [SerializeField] private TMP_Text nameField;
    [SerializeField] private Image portraitField;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private IEnumerator TypePrint(string _text, TMP_Text _output)
    {
        foreach (string letter in MarkupParsedText(_text))
        {
            currentTextContent += letter;
            _output.text = currentTextContent;
            yield return new WaitForSeconds(0.04f);
        }
    }

    // This function stops markups from being printed letter by letter, and instead prints them all at once so they are
    // immediately hidden from the textbox
    private static IEnumerable MarkupParsedText(string _text)
    {
        var markup = false;
        var markupTag = "";
        foreach (var letter in _text)
        {
            var currentLetter = letter.ToString();
            
            // '<' indicates the start of a markup
            if (currentLetter == "<") markup = true;

            if (markup)
            {
                markupTag += letter;
                if (currentLetter != ">") continue;
                markup = false;
                yield return markupTag;
                markupTag = "";
            }
            else
            {
                yield return currentLetter;
            }
        }
    }

    private void Start()
    {
        menuPausing = GetComponent<Menu_Pausing>();
    }

    private void Update()
    {
        menuPausing.active = active;
        
        if (!Input.GetButtonDown("Interact") || active == false) return;
        if (currentTextContent == currentLineData.textContent)
            NextLine();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    // Figure out which display mode the textbox should be in, based on the current line's data
    // (If no name is set in the current line, the textbox will display as a monologue)
    private void SetTextboxDisplayMode(Textbox_Data.TextboxLine _currentLine)
    {
        switch (_currentLine.name)
        {
            case "":
                displayMode = "Mono";
                break;
            default:
                displayMode = "Dia";
                break;
        }
    }

    // Update the values and enable the game objects for the current textbox
    private void DisplayTextbox()
    {
        // Update reference to the current line
        currentLineData = textboxData.textboxLines[currentLineIndex];
        // Clear the current text content
        currentTextContent = "";
        // Set starting portrait index
        currentPortraitIndex = 0;
        
        // Identify the textbox display mode
        SetTextboxDisplayMode(currentLineData);

        // Assign starting data and begin typing the current text content
        if (displayMode == "Dia")
        {
            // Hide the unused textbox (in case it was open, for some reason... I mean it shouldn't be, but this is in case it was)
            gameObject.transform.GetChild(0).gameObject.SetActive(false);
            
            // Show the used textbox
            gameObject.transform.GetChild(1).gameObject.SetActive(true);
            //active = true;
            
            // Assign name
            nameField.text = currentLineData.name;
            // Assign starting portrait
            portraitField.sprite = currentLineData.portraits[currentPortraitIndex];
            // Begin typing the current text content
            StartCoroutine(TypePrint(currentLineData.textContent, diaTextField));
        }
        else
        {
            // Hide the unused textbox (in case it was open, for some reason... I mean it shouldn't be, but this is in case it was)
            gameObject.transform.GetChild(1).gameObject.SetActive(false);
            
            // Show the used textbox
            gameObject.transform.GetChild(0).gameObject.SetActive(true);
            active = true;
            
            // Begin typing the current text content
            StartCoroutine(TypePrint(currentLineData.textContent, monoTextField));
        }
    }

    private void NextLine()
    {
        if ((currentLineIndex + 1) == textboxData.textboxLines.Length)
        {
            textboxData.OnTextboxFinish.Invoke();
            CloseTextbox();
        }
        else
        {
            // Increase the current index
            currentLineIndex++;
        
            DisplayTextbox();
        }
    }

    private void CloseTextbox()
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        gameObject.transform.GetChild(1).gameObject.SetActive(false);
        active = false;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void StartTextbox()
    {
        // Set starting index
        currentLineIndex = 0;
        
        DisplayTextbox();
    }
}

