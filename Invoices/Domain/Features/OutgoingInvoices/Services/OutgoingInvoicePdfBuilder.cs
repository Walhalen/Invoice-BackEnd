using Domain.Features.Company.DtoS;
using Domain.Features.OutgoingInvoices.DtoS;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Domain.Features.OutgoingInvoices.Services;

// Reproduces the layout of the sample supplier invoice (ВЛС-973.pdf), minus
// the payment/accounting QR code — that needs the payload format confirmed
// against real banking software before it can be added.
public static class OutgoingInvoicePdfBuilder
{
    public static byte[] Build(OutgoingInvoiceDto invoice, CompanyProfileDto company)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Content().Column(column =>
                {
                    column.Spacing(8);

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => PartyBox(c, "Получател:", invoice.Customer.Name, invoice.Customer.Eik, invoice.Customer.VatNumber, invoice.Customer.City, invoice.Customer.Address, invoice.Customer.Mol));
                        row.ConstantItem(12);
                        row.RelativeItem().Element(c => PartyBox(c, "Доставчик:", company.Name, company.Eik, company.VatNumber, company.City, company.Address, company.Mol));
                    });

                    column.Item().AlignCenter().Text("Фактура").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                    column.Item().AlignCenter().Text($"No: {invoice.Number}").FontSize(11);
                    column.Item().PaddingTop(4).Text("ОРИГИНАЛ").FontSize(10);

                    column.Item().PaddingTop(4).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Дата на издаване: ").SemiBold();
                            text.Span(invoice.IssueDate.ToString("dd.MM.yyyy") + " г.");
                        });
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Дата на дан. събитие: ").SemiBold();
                            text.Span(invoice.TaxEventDate.ToString("dd.MM.yyyy") + " г.");
                        });
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Място на сделката: ").SemiBold();
                            text.Span(invoice.PlaceOfTransaction);
                        });
                    });

                    column.Item().PaddingTop(6).Element(c => ItemsTable(c, invoice));

                    column.Item().Element(c => TaxSummary(c, invoice));

                    column.Item().PaddingTop(10).Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text(text =>
                            {
                                text.Span("Начин на плащане: ").SemiBold();
                                text.Span(invoice.PaymentMethod);
                            });
                            left.Item().PaddingTop(4).Text("Банкови реквизити:").SemiBold();
                            left.Item().Text($"{company.BankName}, BIC: {company.BankBic}");
                            if (!string.IsNullOrWhiteSpace(company.BankIbanEur))
                            {
                                left.Item().Text($"IBAN (EUR): {company.BankIbanEur}");
                                if (!string.IsNullOrWhiteSpace(company.BankIban))
                                {
                                    left.Item().Text($"IBAN (BGN): {company.BankIban}");
                                }
                            }
                            else
                            {
                                left.Item().Text($"IBAN: {company.BankIban}");
                            }
                        });
                        row.RelativeItem().Column(right =>
                        {
                            right.Item().Text(text =>
                            {
                                text.Span("Словом: ").SemiBold();
                                text.Span(BulgarianAmountInWordsConverter.Convert(invoice.GrossAmount));
                            });
                            right.Item().PaddingTop(4).Text(text =>
                            {
                                text.Span("Основание на сделка по ЗДДС: ").SemiBold();
                                text.Span(invoice.LegalBasis ?? string.Empty);
                            });
                        });
                    });

                    column.Item().PaddingTop(20).Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text("Получател:").SemiBold();
                            left.Item().Text(invoice.Customer.Mol ?? string.Empty).Bold();
                            left.Item().PaddingTop(10).Text("Подпис: ................................................");
                        });
                        row.RelativeItem().Column(right =>
                        {
                            right.Item().Text("Съставил:").SemiBold();
                            right.Item().Text(company.Mol ?? string.Empty).Bold();
                            right.Item().PaddingTop(10).Text("Подпис: ................................................");
                        });
                    });

                    column.Item().PaddingTop(16).Text(
                        "Съгласно чл.6, ал 1 от Закона за счетоводството, чл.114 от ЗДДС и чл.78 от ППЗДДС печатът и подписът не са задължителни реквизити на фактурата.")
                        .FontSize(7).FontColor(Colors.Grey.Darken1);
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void PartyBox(
        QuestPDF.Infrastructure.IContainer container,
        string label,
        string name,
        string eik,
        string? vatNumber,
        string city,
        string address,
        string? mol)
    {
        container.Column(column =>
        {
            column.Item().Text(label).SemiBold();
            column.Item().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(6).Column(inner =>
            {
                FieldRow(inner, "Име на фирма:", name, bold: true);
                FieldRow(inner, "ЕИК:", eik);
                FieldRow(inner, "ДДС No:", vatNumber ?? string.Empty);
                FieldRow(inner, "Град:", city);
                FieldRow(inner, "Адрес:", address);
                FieldRow(inner, "МОЛ:", mol ?? string.Empty);
            });
        });
    }

    private static void FieldRow(ColumnDescriptor column, string label, string value, bool bold = false)
    {
        column.Item().Row(row =>
        {
            row.ConstantItem(70).Text(label).FontSize(7).FontColor(Colors.Grey.Darken1);
            var text = row.RelativeItem().Text(value).FontSize(9);
            if (bold)
            {
                text.Bold();
            }
        });
    }

    private static void ItemsTable(QuestPDF.Infrastructure.IContainer container, OutgoingInvoiceDto invoice)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(25);
                columns.RelativeColumn(4);
                columns.RelativeColumn(1);
                columns.RelativeColumn(1);
                columns.RelativeColumn(1.2f);
                columns.RelativeColumn(1.2f);
            });

            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).Text("No");
                header.Cell().Element(HeaderCell).Text("Име на стоката/услугата");
                header.Cell().Element(HeaderCell).Text("Мярка");
                header.Cell().Element(HeaderCell).AlignRight().Text("К-во");
                header.Cell().Element(HeaderCell).AlignRight().Text("Ед. цена (€)");
                header.Cell().Element(HeaderCell).AlignRight().Text("Стойност (€)");
            });

            foreach (var item in invoice.Items)
            {
                var lineTotal = item.Quantity * item.UnitPrice;
                table.Cell().Element(BodyCell).Text((invoice.Items.IndexOf(item) + 1).ToString());
                table.Cell().Element(BodyCell).Text(item.Description);
                table.Cell().Element(BodyCell).Text(item.Unit);
                table.Cell().Element(BodyCell).AlignRight().Text(item.Quantity.ToString("0.##"));
                table.Cell().Element(BodyCell).AlignRight().Text(item.UnitPrice.ToString("0.00"));
                table.Cell().Element(BodyCell).AlignRight().Text(lineTotal.ToString("0.00"));
            }
        });

        static QuestPDF.Infrastructure.IContainer HeaderCell(QuestPDF.Infrastructure.IContainer c) =>
            c.Background(Colors.Grey.Lighten3).Padding(4).DefaultTextStyle(x => x.SemiBold().FontSize(8));

        static QuestPDF.Infrastructure.IContainer BodyCell(QuestPDF.Infrastructure.IContainer c) =>
            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
    }

    private static void TaxSummary(QuestPDF.Infrastructure.IContainer container, OutgoingInvoiceDto invoice)
    {
        container.Column(column =>
        {
            var groups = invoice.Items
                .GroupBy(item => item.VatRate)
                .Select(group => new
                {
                    Rate = group.Key,
                    Net = group.Sum(item => item.Quantity * item.UnitPrice),
                })
                .OrderBy(g => g.Rate);

            foreach (var group in groups)
            {
                var vat = group.Net * group.Rate / 100m;
                SummaryRow(column, $"Данъчна основа ({group.Rate:0.00} %):", group.Net);
                SummaryRow(column, $"Начислен ДДС ({group.Rate:0.00} %):", vat);
            }

            SummaryRow(column, "Сума за плащане:", invoice.GrossAmount, bold: true);
        });
    }

    // Invoice amounts are stored natively in EUR now — amountEur is the real
    // figure, amountBgn is purely an informational reverse-conversion at the
    // fixed accession peg for anyone still reconciling in leva.
    private static void SummaryRow(ColumnDescriptor column, string label, decimal amountEur, bool bold = false)
    {
        var amountBgn = CurrencyConversion.EurToBgn(amountEur);
        column.Item().Row(row =>
        {
            row.RelativeItem(3);
            var labelText = row.RelativeItem(2).AlignRight().Text(label);
            var eurText = row.ConstantItem(90).AlignRight().Text($"EUR {amountEur:0.00}");
            var bgnText = row.ConstantItem(90).AlignRight().Text($"{amountBgn:0.00} BGN");

            if (bold)
            {
                labelText.Bold();
                eurText.Bold();
            }
        });
    }
}
