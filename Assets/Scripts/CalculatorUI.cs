using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class CalculatorUI : MonoBehaviour
{
    [FormerlySerializedAs("resultText")]
    [SerializeField] private TMP_Text displayText;

    private string firstNumber = "";
    private string secondNumber = "";
    private string currentOperator = "";
    private bool showingResult;

    private void Start()
    {
        RefreshDisplay();
    }

    public void Press0() => PressNumber("0");
    public void Press1() => PressNumber("1");
    public void Press2() => PressNumber("2");
    public void Press3() => PressNumber("3");
    public void Press4() => PressNumber("4");
    public void Press5() => PressNumber("5");
    public void Press6() => PressNumber("6");
    public void Press7() => PressNumber("7");
    public void Press8() => PressNumber("8");
    public void Press9() => PressNumber("9");

    public void PressAdd() => PressOperator("+");
    public void PressSubtract() => PressOperator("-");
    public void PressMultiply() => PressOperator("*");
    public void PressDivide() => PressOperator("/");

    public void PressNumber(string number)
    {
        if (number.Length != 1 || !char.IsDigit(number[0]))
        {
            return;
        }

        if (showingResult && string.IsNullOrEmpty(currentOperator))
        {
            Clear();
        }

        string activeValue = GetActiveValue();

        if (activeValue == "0")
        {
            activeValue = number;
        }
        else
        {
            activeValue += number;
        }

        SetActiveValue(activeValue);
        showingResult = false;
        RefreshDisplay();
    }

    public void PressDecimal()
    {
        if (showingResult && string.IsNullOrEmpty(currentOperator))
        {
            Clear();
        }

        string activeValue = GetActiveValue();

        if (activeValue.Contains("."))
        {
            return;
        }

        activeValue = string.IsNullOrEmpty(activeValue) ? "0." : activeValue + ".";
        SetActiveValue(activeValue);
        showingResult = false;
        RefreshDisplay();
    }

    public void PressOperator(string operatorSymbol)
    {
        if (!IsValidOperator(operatorSymbol))
        {
            return;
        }

        if (string.IsNullOrEmpty(firstNumber))
        {
            return;
        }

        if (!string.IsNullOrEmpty(secondNumber))
        {
            return;
        }

        currentOperator = operatorSymbol;
        showingResult = false;
        RefreshDisplay();
    }

    public void PressEquals()
    {
        if (string.IsNullOrEmpty(firstNumber) ||
            string.IsNullOrEmpty(currentOperator) ||
            string.IsNullOrEmpty(secondNumber))
        {
            return;
        }

        if (!double.TryParse(firstNumber, NumberStyles.Float, CultureInfo.InvariantCulture, out double leftValue) ||
            !double.TryParse(secondNumber, NumberStyles.Float, CultureInfo.InvariantCulture, out double rightValue))
        {
            ShowError("Error");
            return;
        }

        if (currentOperator == "/" && Mathf.Approximately((float)rightValue, 0f))
        {
            ShowError("Cannot divide by 0");
            return;
        }

        double result = currentOperator switch
        {
            "+" => leftValue + rightValue,
            "-" => leftValue - rightValue,
            "*" => leftValue * rightValue,
            "/" => leftValue / rightValue,
            _ => 0d
        };

        firstNumber = FormatNumber(result);
        secondNumber = "";
        currentOperator = "";
        showingResult = true;
        RefreshDisplay();
    }

    public void Clear()
    {
        firstNumber = "";
        secondNumber = "";
        currentOperator = "";
        showingResult = false;
        RefreshDisplay();
    }

    private string GetActiveValue()
    {
        return string.IsNullOrEmpty(currentOperator) ? firstNumber : secondNumber;
    }

    private void SetActiveValue(string value)
    {
        if (string.IsNullOrEmpty(currentOperator))
        {
            firstNumber = value;
        }
        else
        {
            secondNumber = value;
        }
    }

    private void RefreshDisplay()
    {
        if (displayText == null)
        {
            Debug.LogError("CalculatorUI is missing a display text reference.");
            return;
        }

        if (string.IsNullOrEmpty(firstNumber) &&
            string.IsNullOrEmpty(secondNumber) &&
            string.IsNullOrEmpty(currentOperator))
        {
            displayText.text = "0";
            return;
        }

        if (string.IsNullOrEmpty(currentOperator))
        {
            displayText.text = firstNumber;
            return;
        }

        if (string.IsNullOrEmpty(secondNumber))
        {
            displayText.text = firstNumber + " " + currentOperator;
            return;
        }

        displayText.text = firstNumber + " " + currentOperator + " " + secondNumber;
    }

    private void ShowError(string message)
    {
        firstNumber = "";
        secondNumber = "";
        currentOperator = "";
        showingResult = false;

        if (displayText == null)
        {
            Debug.LogError("CalculatorUI is missing a display text reference.");
            return;
        }

        displayText.text = message;
    }

    private string FormatNumber(double value)
    {
        return value.ToString("G15", CultureInfo.InvariantCulture);
    }

    private bool IsValidOperator(string operatorSymbol)
    {
        return operatorSymbol == "+" ||
               operatorSymbol == "-" ||
               operatorSymbol == "*" ||
               operatorSymbol == "/";
    }
}
