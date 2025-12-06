using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Assignment1.Models;

namespace Assignment1.Services
{
    public class PdfTicketService
    {
        public byte[] GenerateTicketPdf(Purchase purchase)
        {
            // Set license (free for community use)
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Element(header =>
                    {
                        header.Text("🎫 EventTix - E-Ticket")
                            .FontSize(24)
                            .Bold()
                            .AlignCenter();
                    });

                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Event: {purchase.Event?.Title ?? "N/A"}").Bold();
                        column.Item().Text($"Date: {purchase.Event?.DateTime.ToString("MMMM dd, yyyy - h:mm tt") ?? "N/A"}");
                        column.Item().Text($"Ticket Holder: {purchase.GuestName ?? "N/A"}");
                        column.Item().Text($"Email: {purchase.GuestEmail ?? "N/A"}");
                        column.Item().Text($"Quantity: {purchase.Quantity}");
                        column.Item().Text($"Total Paid: ${purchase.TotalCost:F2}");
                        column.Item().Text($"Ticket Code: {purchase.TicketCode ?? "N/A"}").Bold();
                        column.Item().Text($"Purchase Date: {purchase.PurchaseDate.ToString("MMMM dd, yyyy")}");

                        // QR Code
                        column.Item().AlignCenter().Element(qrContainer =>
                        {
                            try
                            {
                                var qrCodeBase64 = QRCodeService.GenerateQRCodeBase64(purchase.TicketCode ?? purchase.Id.ToString());
                                var qrCodeBytes = Convert.FromBase64String(qrCodeBase64);
                                qrContainer.Width(120).Image(qrCodeBytes);
                            }
                            catch
                            {
                                qrContainer.Text("QR Code: " + (purchase.TicketCode ?? "N/A"));
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text("Present this ticket at the event entrance. Thank you for choosing EventTix!");
                });
            });

            return document.GeneratePdf();
        }
    }
}