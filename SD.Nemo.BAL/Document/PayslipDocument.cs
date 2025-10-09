using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;

public class PayslipDocument : IDocument
{
    private readonly EmployeeBasicDetail _employee;
    private readonly Dictionary<string, string> _primaryTranslations;
    private readonly Dictionary<string, string>? _secondaryTranslations;
    private readonly int _month;
    private readonly int _year;

    public PayslipDocument(EmployeeBasicDetail employee,
        Dictionary<string, string> primaryTranslations,
        Dictionary<string, string>? secondaryTranslations,
        int month,
        int year)
    {
        _employee = employee;
        _primaryTranslations = primaryTranslations;
        _secondaryTranslations = secondaryTranslations;
        _month = month;
        _year = year;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontSize(11));
            QuestPDF.Settings.License = LicenseType.Community;

            page.Header().Text($"{GetLabel("Payslip for the month of")} {_month}-{_year}")
                .SemiBold()
                .FontSize(14)
                .AlignCenter();

            page.Content().Column(col =>
            {
                col.Item().PaddingVertical(10);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(1);
                        c.RelativeColumn(2);
                    });

                    AddRow(table, "Employee Code", _employee.EmployeeCode);
                    AddRow(table, "Employee Name", $"{_employee.EmployeeFirstName} {_employee.EmployeeMiddleName ?? ""} {_employee.EmployeeLastName ?? ""}");
                    AddRow(table, "Status", _employee.Status == 1 ? GetLabel("Active") : GetLabel("Inactive"));
                    AddRow(table, "Designation", _employee.Designation?.DesignationName ?? "");
                    AddRow(table, "Department", _employee.Department?.DepartmentName ?? "");
                    AddRow(table, "Company", _employee.Company?.CompanyName ?? "");
                    AddRow(table, "Branch", _employee.CompanyBranch?.CompanyBranchName ?? "");
                    AddRow(table, "Manager", _employee.Manager?.EmployeeFirstName ?? "");
                    AddRow(table, "Date Of Joining", _employee.DateOfJoining?.ToString("dd-MMM-yyyy"));
                    AddRow(table, "Date Of Exit", _employee.DateOfExit?.ToString("dd-MMM-yyyy"));
                    AddRow(table, "Pay Code", _employee.PayCode);
                    AddRow(table, "Group Leader", _employee.GroupLeader);
                    AddRow(table, "Posted City", _employee.PostedInCity);
                    AddRow(table, "Minimum Wages Category", _employee.MinimumWagesCategoryId?.ToString());
                    AddRow(table, "Created Date", _employee.CreatedDate.ToString("dd-MMM-yyyy"));
                    AddRow(table, "Modified Date", _employee.ModifiedDate.ToString("dd-MMM-yyyy"));
                });

                col.Item().PaddingVertical(15);

                col.Item().Text(GetLabel("This is a system generated payslip"))
                    .Italic()
                    .FontSize(10)
                    .AlignCenter();
            });
        });
    }

    //private void AddRow(TableDescriptor table, string key, string? value)
    //{
    //    table.Cell().Text(GetLabel(key)).SemiBold();
    //    table.Cell().Text(value ?? "");
    //}

    private void AddRow(TableDescriptor table, string key, string? value)
    {
        // Label translation
        string label = GetLabel(key);

        // Data value as-is (no translation)
        table.Cell().Text(label).SemiBold();
        table.Cell().Text(value ?? "");
    }


    private string GetLabel(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return "";

        string primary = _primaryTranslations.ContainsKey(key) ? _primaryTranslations[key] : key;
        string secondary = _secondaryTranslations != null && _secondaryTranslations.ContainsKey(key)
            ? _secondaryTranslations[key]
            : "";

        return _secondaryTranslations != null && !string.IsNullOrWhiteSpace(secondary)
            ? $"{primary} / {secondary}"
            : primary;
    }

  


    public byte[] GeneratePdf()
    {
        return Document.Create(Compose).GeneratePdf();
    }
}
