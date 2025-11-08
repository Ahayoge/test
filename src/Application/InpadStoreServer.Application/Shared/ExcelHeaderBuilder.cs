using System.Drawing;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace InpadStoreServer.Application.Shared;

public class ExcelHeaderBuilder
{
    private readonly ExcelWorksheet _ws;
    private readonly Color _backgroundColor = Color.FromArgb(1, 217, 217, 217);

    public ExcelHeaderBuilder(ExcelWorksheet ws)
    {
        _ws = ws;
    }

    public void Build(string subjectName)
    {
        SetColumnsWidth();
        SetRowHeight();
        SetTopHeader(subjectName);
        SetMainHeader();
    }

    private void SetMainHeader()
    {
        //TODO: вынести в файл Resources? должен уйти хардкод строк
        SetSharedStyle("A3:A5", "\u2116 п/п");
        SetSharedStyle("B3:B5", "Наименование потребителей");
        SetSharedStyle("C3", "Кол-во");
        SetSharedStyle("C4", string.Empty);
        SetSharedStyle("C5", "шт, м2, мест");
        SetSharedStyle("D3", "Установленная. мощность на единицу");
        SetSharedStyle("D4:D5", "Ру.ед., кВт");
        SetSharedStyle("E3", "Установ ленная мощность");
        SetSharedStyle("E4:E5", "Ру, кВт");
        SetSharedStyle("F3:H3", "Расчетные коэффиценты");
        SetSharedStyle("F4", "Поправочный (региональный) коэффициент");
        SetSharedStyle("F5", "Кп.к.");
        SetSharedStyle("G4", "Коэффициент спроса");
        SetSharedStyle("G5", "Кс");
        SetSharedStyle("H4", "Коэффициент несовпадения максимумов");
        SetSharedStyle("H5", "Кн.м.");
        SetSharedStyle("I3:J3", "Коэффиц. реактивной мощности");
        SetSharedStyle("I4:I5", "Cosj");
        SetSharedStyle("J4:J5", "tgj");
        SetSharedStyle("K3:K4", "Расчетная мощность");
        SetSharedStyle("K5", "Рр=Pу*Кс, кВт");
        SetSharedStyle("L3:L4", "Реактивная мощность");
        SetSharedStyle("L5", "Qр=Рр*tgφ, кВар");
        SetSharedStyle("M3:M4", "Полная мощность");
        SetSharedStyle("M5", "Sр=\u221aPp\u00b2+Qp\u00b2, кВА");
        SetSharedStyle("N3:N4", "Максимальный расчетный ток");
        SetSharedStyle("N5", "Iр=S/\u221a3*U, А");
        SetNumeration("A6:N6");
        _ws.View.FreezePanes(7, 15);

    }

    private void SetNumeration(string cells)
    {
        var values = Enumerable.Range(0, 14).Select(x => x + 1).ToList();
        const int row = 6;
        for (var col = 1; col <= values.Count; col++)
        {
            _ws.Cells[row, col].Value = values[col - 1];
        }
        _ws.Cells[cells].Style.Font.Size = 8f;
        _ws.Cells[cells].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        _ws.Cells[cells].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        _ws.Cells[cells].Style.Border.Top.Style = ExcelBorderStyle.Medium;
        _ws.Cells[cells].Style.Border.Left.Style = ExcelBorderStyle.Medium;
        _ws.Cells[cells].Style.Border.Right.Style = ExcelBorderStyle.Medium;
    }

    private void SetSharedStyle(string cells, string cellValue)
    {
        _ws.Cells[cells].Value = cellValue;
        _ws.Cells[cells].Style.WrapText = true;
        _ws.Cells[cells].Merge = true;
        _ws.Cells[cells].Style.Font.Size = 8f;
        _ws.Cells[cells].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        _ws.Cells[cells].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        _ws.Cells[cells].Style.Fill.PatternType = ExcelFillStyle.Solid;
        _ws.Cells[cells].Style.Fill.BackgroundColor.SetColor(_backgroundColor);
        _ws.Cells[cells].Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
        _ws.Cells[cells].Style.Border.Top.Style = ExcelBorderStyle.Medium;
        _ws.Cells[cells].Style.Border.Left.Style = ExcelBorderStyle.Medium;
        _ws.Cells[cells].Style.Border.Right.Style = ExcelBorderStyle.Medium;
    }

    private void SetTopHeader(string subjectName)
    {
        // Top header
        _ws.Cells["A1:N2"].Merge = true;
        _ws.Cells["A1:N2"].Style.Font.Size = 10f;
        _ws.Cells["A1"].Value = $"Объект: \"{subjectName}\"";
        _ws.Cells["A1:N2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        _ws.Cells["A1:N2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    }

    private void SetRowHeight()
    {
        _ws.Row(3).Height = 31.20;
        _ws.Row(4).Height = 63.60;
        _ws.Row(5).Height = 21;
    }

    private void SetColumnsWidth()
    {
        _ws.Column(1).Width = 8.15;
        _ws.Column(2).Width = 38.60;
        _ws.Column(3).Width = 7.90;
        _ws.Column(4).Width = 12;
        _ws.Column(5).Width = 14.40;
        _ws.Column(6).Width = 12;
        _ws.Column(7).Width = 15.7;
        _ws.Column(8).Width = 15.9;
        _ws.Column(9).Width = 6.40;
        _ws.Column(10).Width = 6.40;
        _ws.Column(11).Width = 11.4;
        _ws.Column(12).Width = 11.4;
        _ws.Column(13).Width = 11.4;
        _ws.Column(14).Width = 11.4;
    }
}