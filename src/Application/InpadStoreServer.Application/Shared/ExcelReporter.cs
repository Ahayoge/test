using System.Drawing;
using InpadStoreServer.Domain.Enums;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace InpadStoreServer.Application.Shared;

public class ExcelReporter
{
    private readonly ExcelWorksheet _ws;
    private readonly CalculationInfo _model;
    private const string Cells = "A{0}:N{0}";
    private const string ResultNameCells = "B{0}:H{0}";
    private const string NumberFormat = "#,##0.00";
    private readonly Color _sectionBackgroundColor = Color.FromArgb(1, 255, 255, 0);
    private readonly Color _inputBackgroundColor = Color.FromArgb(1, 255, 159, 220);
    private readonly List<string> _powers = new(); 

    #region formulas
    private const string Tgj = "=TAN(ACOS(I{0}))";
    private const string RatedConsumerPower = "=C{0}*G{0}*H{0}*F{0}";
    private const string RatedPower = "=D{0}*C{0}*F{0}*G{0}*H{0}";
    private const string ReactivePower = "=J{0}*K{0}";
    private const string FullPower = "=K{0}/I{0}";
    private const string MaxCurrent = "=M{0} * 100 / 66";

    private const string PowerCell = "K{0}";

    private const string ResultCosj = "=K{0}/M{0}";
    private const string ResultRatedPower = "=SUM(K{0}:K{1})";
    private const string ResultReactivePower = "=SUM(L{0}:L{1})";
    private const string ResultFillPower = "SQRT((K{0}^2+L{0}^2))";
    #endregion
    

    public ExcelReporter(ExcelWorksheet ws, CalculationInfo model)
    {
        _ws = ws;
        _model = model;
    }

    private void InitializeHeader()
    {
        new ExcelHeaderBuilder(_ws).Build(_model.SubjectName);
    }

    public void BuildReport()
    {
        InitializeHeader();
        var row = 7;
        foreach (var section in _model.Section)
        {
            SetCellStyle(string.Format(Cells, row), section.Name);
            row++;
            SetInputs(section.Inputs, ref row);
            row++;
            SetInputs(section.EmergencyInputs, ref row);
        }

        SetResultSum(ref row);
        
        _ws.Calculate();
    }

    private void SetResultSum(ref int row)
    {
        SetResultCell("Рассчётная мощность по вводам", row + 2, 2);
        SetResultCell(string.Join("+", _powers), row + 2, 3, isFormula: true);
        SetResultCell("кВт", row + 2, 4, isEnd: true);
        SetBorderedRow(string.Format("B{0}:C{0}", row + 2), ExcelBorderStyle.Medium);
    }

    private void SetResultCell(object value, int row, int col, bool isEnd = false, bool isFormula = false)
    {
        var cell = _ws.Cells[row, col];
        if (isFormula)
        {
            cell.Formula = (string)value;
            cell.Style.Numberformat.Format = NumberFormat;
        }
        else
            cell.Value = value;
        cell.Style.WrapText = true;
        cell.Style.Font.Size = 10f;
        if (isEnd) return;
        cell.Style.Font.Bold = true;
        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        cell.Style.Fill.BackgroundColor.SetColor(_sectionBackgroundColor);
    }

    private void SetInputs(List<InputInfo> inputs, ref int row)
    {
        foreach (var input in inputs)
        {
            SetCellStyle(string.Format(Cells, row), input.Name, false);
            row++;
            SetConsumers(input.Consumers, ref row);
            var count = input.Consumers.Count;
            SetInputResult(count + 1, count, ref row, input.Result);
        }
    }

    private void SetInputResult(int number, int count, ref int row, ResultInfo result)
    {
        SetConsumerCell(number, row, 1, isNumberCell: true);
        SetInputResultCell(result.Name, string.Format(ResultNameCells, row));
        SetConsumerCell(string.Format(ResultCosj, row), row, 9, true, true, isBold: true);
        SetConsumerCell(string.Format(Tgj, row), row, 10, true, true, isBold: true);
        SetConsumerCell(string.Format(ResultRatedPower, row - count, row - 1), row, 11, true, true, isBold: true);
        SetConsumerCell(string.Format(ResultReactivePower, row - count, row - 1), row, 12, true, true, isBold: true);
        SetConsumerCell(string.Format(ResultFillPower, row), row, 13, true, true, isBold: true);
        SetConsumerCell(string.Format(MaxCurrent, row), row, 14, true, true, isBold: true);
        
        SetBorderedRow(string.Format(Cells, row), ExcelBorderStyle.Medium);
        if (result.Name.Contains("Аварийный режим") is false)
            _powers.Add(string.Format(PowerCell, row));
        row++;
    }

    private void SetConsumers(List<ConsumerInfo> consumers, ref int row)
    {
        for (var i = 0; i < consumers.Count; i++)
        {
            SetConsumerCell(i + 1, row, consumers[i]);
            row++;
        }
    }

    private void SetConsumerCell(int number, int row, ConsumerInfo consumer)
    {
        SetConsumerCell(number, row, 1, true);
        SetConsumerCell(consumer.Name, row, 2);
        SetConsumerCell(consumer.Quantity, row, 3, true);
        SetConsumerCell(consumer.InstalledCapacityPerUnit, row, 4, true);
        if (IsSpecialConsumer(consumer))
            SetConsumerCell("-", row, 5, true);
        else
            SetConsumerCell(consumer.InstalledCapacity, row, 5, true);
        SetConsumerCell(consumer.CorrectionFactor, row, 6, true);
        SetConsumerCell(consumer.DemandFactor, row, 7, true);
        SetConsumerCell(consumer.MaxMismatchFactor, row, 8, true);
        SetConsumerCell(consumer.Cosj, row, 9, true);
        
        SetConsumerCell(string.Format(Tgj, row), row, 10, true, true);
        if (IsSpecialConsumer(consumer))
            SetConsumerCell(string.Format(RatedConsumerPower, row), row, 11, true, true);
        else
            SetConsumerCell(string.Format(RatedPower, row), row, 11, true, true);
        SetConsumerCell(string.Format(ReactivePower, row), row, 12, true, true);
        SetConsumerCell(string.Format(FullPower, row), row, 13, true, true);
        SetConsumerCell(string.Format(MaxCurrent, row), row, 14, true, true);

        bool IsSpecialConsumer(ConsumerInfo consumerInfo) => consumerInfo.ConsumerType == ConsumerType.Apartment &&
                                                         (int)consumerInfo.InstalledCapacityPerUnit == 10;
    }

    private void SetInputResultCell(object value, string cells)
    {
        _ws.Cells[cells].Value = value;
        _ws.Cells[cells].Style.WrapText = true;
        _ws.Cells[cells].Style.Font.Size = 10f;
        _ws.Cells[cells].Merge = true;
        _ws.Cells[cells].Style.Font.Bold = true;
    }

    private void SetConsumerCell(object value, int row, int col, bool isNumberCell = false, bool isFormula = false,
        bool isBold = false)
    {
        if (isFormula)
        {
            _ws.Cells[row, col].Formula = (string)value;
            _ws.Cells[row, col].Style.Numberformat.Format = NumberFormat;
        }
        else
            _ws.Cells[row, col].Value = value;
        _ws.Cells[row, col].Style.WrapText = true;
        _ws.Cells[row, col].Style.Font.Size = 10f;
        
        if (isBold)
            _ws.Cells[row, col].Style.Font.Bold = true;

        if (isNumberCell)
        {
            _ws.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            _ws.Cells[row, col].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        }
        SetBorderedRow(string.Format(Cells, row), ExcelBorderStyle.Thin);
    }

    private void SetCellStyle(string cells, string cellValue, bool isSection = true)
    {
        _ws.Cells[cells].Value = cellValue;
        _ws.Cells[cells].Style.WrapText = true;
        _ws.Cells[cells].Merge = true;
        _ws.Cells[cells].Style.Font.Size = 10f;
        _ws.Cells[cells].Style.Font.Bold = true;
        _ws.Cells[cells].Style.Font.UnderLine = true;
        _ws.Cells[cells].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        _ws.Cells[cells].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        _ws.Cells[cells].Style.Fill.PatternType = ExcelFillStyle.Solid;
        var backgroundColor = isSection ? _sectionBackgroundColor : _inputBackgroundColor;
        _ws.Cells[cells].Style.Fill.BackgroundColor.SetColor(backgroundColor);
        SetBorderedRow(cells, ExcelBorderStyle.Medium);
    }
    
    private void SetBorderedRow(string cells, ExcelBorderStyle borderStyle)
    {
        _ws.Cells[cells].Style.Border.Bottom.Style = borderStyle;
        _ws.Cells[cells].Style.Border.Top.Style = borderStyle;
        _ws.Cells[cells].Style.Border.Left.Style = borderStyle;
        _ws.Cells[cells].Style.Border.Right.Style = borderStyle;
    }
}